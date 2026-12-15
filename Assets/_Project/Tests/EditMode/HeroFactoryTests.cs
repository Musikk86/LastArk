using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using LastArk.Systems.Save;
using Newtonsoft.Json;
using NUnit.Framework;

namespace LastArk.Tests
{
    public sealed class HeroFactoryTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private HeroFactory Factory(int seed)
        {
            return new HeroFactory(data.Database, data.Balance, new SeededRandom(seed));
        }

        [Test]
        public void SameSeed_CreatesIdenticalHero()
        {
            var a = Factory(77).Create(2, Now);
            var b = Factory(77).Create(2, Now);

            Assert.AreEqual(JsonConvert.SerializeObject(a), JsonConvert.SerializeObject(b));
        }

        [Test]
        public void Hero_MatchesBirthStarAndStatRange([Values(1, 2, 3)] int star)
        {
            var factory = Factory(star * 100);
            data.Balance.GetBaseStatTotalRange(star, out var min, out var max);

            for (var i = 0; i < 300; i++)
            {
                var hero = factory.Create(star, Now);

                Assert.AreEqual(star, hero.birthStar);
                Assert.AreEqual(star, hero.currentStar);
                Assert.AreEqual(1, hero.level);
                Assert.IsTrue(hero.isAlive);
                Assert.AreEqual(star, data.Database.Get<OriginDef>(hero.originId).BirthStar);
                Assert.IsTrue(data.Database.TryGet<JobDef>(hero.jobId, out _), $"없는 직업: {hero.jobId}");
                Assert.That(hero.baseStats.GetTotal(), Is.InRange(min, max));
                Assert.That(hero.age, Is.InRange(data.Balance.HeroAgeMin, data.Balance.HeroAgeMax));
                Assert.AreEqual(data.Balance.InitialLoyalty, hero.condition.loyalty);
                Assert.IsFalse(string.IsNullOrEmpty(hero.name));
                Assert.IsFalse(string.IsNullOrEmpty(hero.originCountry));

                foreach (var type in StatTypes.All)
                {
                    Assert.GreaterOrEqual(hero.baseStats[type], 1, $"{type}이(가) 1 미만");
                    Assert.Greater(hero.growthRates[type], 0f, $"{type} 성장률이 0 이하");
                }
            }
        }

        [Test]
        public void ThreeStarOrigins_StartWithTheirJob_OthersAreJobless()
        {
            var factory = Factory(5);
            for (var i = 0; i < 300; i++)
            {
                var hero = factory.Create(1 + i % 3, Now);
                var origin = data.Database.Get<OriginDef>(hero.originId);
                var expected = string.IsNullOrEmpty(origin.StartingJobId) ? JobDef.NoneId : origin.StartingJobId;
                Assert.AreEqual(expected, hero.jobId, origin.Id);
            }
        }

        [Test]
        public void Personalities_AreUniqueAndNeverConflict()
        {
            var factory = Factory(11);
            for (var i = 0; i < 1000; i++)
            {
                var hero = factory.Create(1, Now);
                Assert.That(hero.personalityIds.Count, Is.InRange(1, 3));
                CollectionAssert.AllItemsAreUnique(hero.personalityIds);

                foreach (var id in hero.personalityIds)
                {
                    var personality = data.Database.Get<PersonalityDef>(id);
                    foreach (var other in hero.personalityIds)
                    {
                        CollectionAssert.DoesNotContain(personality.ExclusiveWithIds, other,
                            $"함께 가질 수 없는 성격: {id} + {other}");
                    }
                }
            }
        }

        [Test]
        public void Talents_AreHiddenAndUnique()
        {
            var factory = Factory(13);
            for (var i = 0; i < 1000; i++)
            {
                var hero = factory.Create(2, Now);
                Assert.That(hero.talents.Count, Is.InRange(0, 2));

                var ids = new List<string>();
                foreach (var talent in hero.talents)
                {
                    Assert.IsFalse(talent.discovered, "소환 직후 재능은 숨겨져 있어야 한다");
                    Assert.IsTrue(data.Database.TryGet<TalentDef>(talent.talentId, out _));
                    ids.Add(talent.talentId);
                }

                CollectionAssert.AllItemsAreUnique(ids);
            }
        }

        [Test]
        public void DesiredJobs_AreOneOrTwoFirstTierJobs()
        {
            var factory = Factory(17);
            for (var i = 0; i < 1000; i++)
            {
                var hero = factory.Create(1 + i % 3, Now);
                Assert.That(hero.desiredJobIds.Count, Is.InRange(1, 2));
                CollectionAssert.AllItemsAreUnique(hero.desiredJobIds);
                foreach (var jobId in hero.desiredJobIds)
                {
                    Assert.AreEqual(1, data.Database.Get<JobDef>(jobId).Tier);
                }
            }
        }

        [Test]
        public void HeroIds_AreUnique()
        {
            var factory = Factory(19);
            var ids = new HashSet<string>();
            for (var i = 0; i < 2000; i++)
            {
                Assert.IsTrue(ids.Add(factory.Create(1, Now).id), "id 중복");
            }
        }

        [Test]
        public void Potential_FollowsConfiguredRates()
        {
            const int samples = 20000;
            var factory = Factory(23);
            var counts = new int[9];
            for (var i = 0; i < samples; i++)
            {
                counts[(int)factory.Create(1, Now).potential]++;
            }

            var rates = data.Balance.PotentialRates;
            var total = 0f;
            foreach (var rate in rates)
            {
                total += rate;
            }

            for (var i = 0; i < counts.Length; i++)
            {
                var expected = rates[i] / total * 100f;
                var actual = counts[i] * 100f / samples;
                Assert.AreEqual(expected, actual, 1f, $"잠재력 {(Potential)i}: 기대 {expected:F1}%, 실제 {actual:F1}%");
            }
        }

        [Test]
        public void MvpSummonRates_ProduceExpectedStarDistribution()
        {
            const int samples = 20000;
            var rates = data.Database.Get<SummonRateTable>("summon_mvp").StarRates;
            var random = new SeededRandom(29);
            var counts = new int[rates.Length];
            for (var i = 0; i < samples; i++)
            {
                counts[WeightedRandom.PickIndex(random, rates)]++;
            }

            Assert.AreEqual(55f, counts[0] * 100f / samples, 1.5f, "1성");
            Assert.AreEqual(33f, counts[1] * 100f / samples, 1.5f, "2성");
            Assert.AreEqual(12f, counts[2] * 100f / samples, 1.5f, "3성");
        }

        [Test]
        public void HeroSurvivesSaveAndLoad_WithEnumsAsText()
        {
            var hero = Factory(31).Create(3, Now);
            var storage = new MemorySaveStorage();
            var clock = new FakeClock(Now);
            var service = new SaveService(storage, clock);
            service.Load(out var save);
            save.heroes.Add(hero);
            service.Save(save);

            var json = storage.Main[SaveService.MainKey];
            StringAssert.Contains($"\"potential\": \"{hero.potential}\"", json, "잠재력은 글자로 저장되어야 한다");

            new SaveService(storage, clock).Load(out var loaded);
            Assert.AreEqual(1, loaded.heroes.Count);
            Assert.AreEqual(JsonConvert.SerializeObject(hero), JsonConvert.SerializeObject(loaded.heroes[0]));
        }
    }
}
