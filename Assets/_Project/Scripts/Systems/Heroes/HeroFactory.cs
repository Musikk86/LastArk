using System;
using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 무작위 영웅 생성기.
    /// 태생 등급 → 출신 → 이름·나이 → 잠재력 → 능력치·성장률 → 성격 → 재능 → 희망 직업 순서로 만든다.
    /// 같은 시드의 IRandom을 넣으면 항상 같은 영웅이 나온다 (테스트용).
    /// </summary>
    public sealed class HeroFactory
    {
        private readonly GameDatabase database;
        private readonly BalanceConfig balance;
        private readonly IRandom random;

        public HeroFactory(GameDatabase database, BalanceConfig balance, IRandom random)
        {
            this.database = database;
            this.balance = balance;
            this.random = random;
        }

        public HeroData Create(int birthStar, long nowUtc)
        {
            var origin = PickOrigin(birthStar);
            var hero = new HeroData
            {
                id = NewId(),
                birthStar = birthStar,
                currentStar = birthStar,
                level = 1,
                originId = origin.Id,
                jobId = string.IsNullOrEmpty(origin.StartingJobId) ? JobDef.NoneId : origin.StartingJobId,
                age = random.Range(balance.HeroAgeMin, balance.HeroAgeMax + 1),
                summonedAtUtc = nowUtc
            };

            AssignNameAndOrigin(hero);
            AssignPotential(hero);
            AssignStats(hero, origin);
            AssignPersonalities(hero);
            AssignTalents(hero);
            AssignDesiredJobs(hero, origin);
            hero.condition.loyalty = balance.InitialLoyalty;
            return hero;
        }

        private OriginDef PickOrigin(int birthStar)
        {
            var candidates = database.GetAll<OriginDef>().FindAll(origin => origin.BirthStar == birthStar);
            if (candidates.Count == 0)
            {
                throw new InvalidOperationException($"{birthStar}성 출신(OriginDef) 데이터가 없습니다.");
            }

            return WeightedRandom.PickUniform(random, candidates);
        }

        private void AssignNameAndOrigin(HeroData hero)
        {
            hero.gender = random.Value01() < 0.5f ? Gender.Male : Gender.Female;

            var table = WeightedRandom.PickUniform(random, database.GetAll<NameTableDef>());
            if (table == null)
            {
                hero.name = "이름 없는 생존자";
                return;
            }

            var givenName = WeightedRandom.PickUniform(random, table.GetGivenNames(hero.gender)) ?? "무명";
            var familyName = WeightedRandom.PickUniform(random, table.FamilyNames);
            hero.name = table.FormatName(givenName, familyName);
            hero.originWorldId = table.Id;
            hero.originCountry = WeightedRandom.PickUniform(random, table.Countries);
        }

        private void AssignPotential(HeroData hero)
        {
            var index = WeightedRandom.PickIndex(random, balance.PotentialRates);
            hero.potential = (Potential)Math.Max(0, index);
        }

        private void AssignStats(HeroData hero, OriginDef origin)
        {
            balance.GetBaseStatTotalRange(hero.birthStar, out var min, out var max);
            var total = random.Range(min, max + 1);

            // 1) 출신별 비중에 무작위 폭을 섞는다.
            var weights = new float[StatBlock.Count];
            var weightSum = 0f;
            var originWeightSum = 0f;
            for (var i = 0; i < StatBlock.Count; i++)
            {
                var baseWeight = origin.StatWeights.Get(StatTypes.All[i]);
                originWeightSum += baseWeight;
                weights[i] = Math.Max(0.05f, baseWeight * Jitter());
                weightSum += weights[i];
            }

            // 2) 합계를 비중대로 나눈다 (각 능력치 최소 1).
            var assigned = 0;
            for (var i = 0; i < StatBlock.Count; i++)
            {
                var value = Math.Max(1, (int)Math.Floor(total * weights[i] / weightSum));
                hero.baseStats[StatTypes.All[i]] = value;
                assigned += value;
            }

            // 3) 반올림으로 생긴 차이를 비중에 따라 채우거나 뺀다.
            while (assigned < total)
            {
                var index = WeightedRandom.PickIndex(random, weights);
                hero.baseStats[StatTypes.All[index]]++;
                assigned++;
            }

            while (assigned > total)
            {
                var largest = LargestStatAboveOne(hero.baseStats);
                if (largest < 0)
                {
                    break;
                }

                hero.baseStats[StatTypes.All[largest]]--;
                assigned--;
            }

            // 4) 성장률: 잠재력 배율 × 출신 비중 × 무작위 폭 (소수 둘째 자리까지)
            var potentialMultiplier = balance.GetPotentialGrowthMultiplier((int)hero.potential);
            var averageOriginWeight = originWeightSum / StatBlock.Count;
            for (var i = 0; i < StatBlock.Count; i++)
            {
                var type = StatTypes.All[i];
                var relativeWeight = averageOriginWeight > 0f
                    ? origin.StatWeights.Get(type) / averageOriginWeight
                    : 1f;
                var growth = balance.BaseGrowthPerLevel * potentialMultiplier * relativeWeight * Jitter();
                hero.growthRates[type] = (float)Math.Round(growth, 2);
            }
        }

        private void AssignPersonalities(HeroData hero)
        {
            var count = WeightedRandom.PickIndex(random, balance.PersonalityCountRates) + 1;
            var candidates = database.GetAll<PersonalityDef>();

            for (var n = 0; n < count; n++)
            {
                candidates.RemoveAll(p => !CanAddPersonality(hero, p));
                var picked = WeightedRandom.Pick(random, candidates, p => p.Weight);
                if (picked == null)
                {
                    break;
                }

                hero.personalityIds.Add(picked.Id);
            }
        }

        private bool CanAddPersonality(HeroData hero, PersonalityDef candidate)
        {
            foreach (var ownedId in hero.personalityIds)
            {
                if (ownedId == candidate.Id || Contains(candidate.ExclusiveWithIds, ownedId))
                {
                    return false;
                }

                if (database.TryGet<PersonalityDef>(ownedId, out var owned) &&
                    Contains(owned.ExclusiveWithIds, candidate.Id))
                {
                    return false;
                }
            }

            return true;
        }

        private void AssignTalents(HeroData hero)
        {
            var count = Math.Max(0, WeightedRandom.PickIndex(random, balance.TalentCountRates));
            var candidates = database.GetAll<TalentDef>();

            for (var n = 0; n < count; n++)
            {
                var picked = WeightedRandom.Pick(random, candidates, t => t.Weight);
                if (picked == null)
                {
                    break;
                }

                candidates.Remove(picked);
                // 소환 시 재능은 모두 숨겨져 있다 (훈련·전투 등으로 발견)
                hero.talents.Add(new TalentState { talentId = picked.Id, discovered = false });
            }
        }

        private void AssignDesiredJobs(HeroData hero, OriginDef origin)
        {
            var pool = new List<string>();
            foreach (var jobId in origin.PreferredJobIds)
            {
                if (database.TryGet<JobDef>(jobId, out _))
                {
                    pool.Add(jobId);
                }
            }

            if (pool.Count == 0)
            {
                foreach (var job in database.GetAll<JobDef>())
                {
                    if (job.Tier == 1)
                    {
                        pool.Add(job.Id);
                    }
                }
            }

            if (pool.Count == 0)
            {
                return;
            }

            var count = random.Range(1, Math.Min(2, pool.Count) + 1);
            for (var n = 0; n < count; n++)
            {
                var index = random.Range(0, pool.Count);
                hero.desiredJobIds.Add(pool[index]);
                pool.RemoveAt(index);
            }
        }

        private float Jitter()
        {
            var spread = balance.StatRandomSpread;
            return 1f + spread * (random.Value01() * 2f - 1f);
        }

        /// <summary>IRandom으로 만든 GUID. 시드가 같으면 id도 같다.</summary>
        private string NewId()
        {
            var bytes = new byte[16];
            for (var i = 0; i < bytes.Length; i++)
            {
                bytes[i] = (byte)random.Range(0, 256);
            }

            return new Guid(bytes).ToString("N");
        }

        private static int LargestStatAboveOne(StatBlock stats)
        {
            var bestIndex = -1;
            var bestValue = 1;
            for (var i = 0; i < StatBlock.Count; i++)
            {
                var value = stats[StatTypes.All[i]];
                if (value > bestValue)
                {
                    bestValue = value;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }

        private static bool Contains(IReadOnlyList<string> list, string value)
        {
            for (var i = 0; i < list.Count; i++)
            {
                if (list[i] == value)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
