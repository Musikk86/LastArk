using System;
using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Combat;
using LastArk.Systems.Heroes;
using LastArk.Systems.Survival;

namespace LastArk.Systems.Expedition
{
    /// <summary>
    /// 출정: 단계 선택 → 파티 검사 → 전투 생성 → 결과 반영(최초 클리어 기록, 부상·영구 사망).
    /// 저장 파일 기록은 호출하는 쪽(GameContext.SaveGame)이 한다 — 전투 화면은 결과 반영 직후 바로 저장한다.
    /// </summary>
    public sealed class ExpeditionService
    {
        private readonly GameDatabase database;
        private readonly BalanceConfig balance;
        private readonly IRandom random;
        private readonly SaveData save;
        private readonly SurvivalService survival;

        /// <summary>출정 결과가 반영되면 알린다.</summary>
        public event Action<ExpeditionResult> ExpeditionFinished;

        public ExpeditionService(GameDatabase database, BalanceConfig balance, IRandom random, SaveData save,
            SurvivalService survival)
        {
            this.database = database;
            this.balance = balance;
            this.random = random;
            this.save = save;
            this.survival = survival;
        }

        /// <summary>단계 목록 (단계 번호 순).</summary>
        public List<StageDef> GetStages()
        {
            var stages = new List<StageDef>(database.GetAll<StageDef>());
            stages.Sort((a, b) => a.StageNumber.CompareTo(b.StageNumber));
            return stages;
        }

        public bool IsCleared(StageDef stage)
        {
            return save.clearedStageIds.Contains(stage.Id);
        }

        /// <summary>이 단계에 지금 도전하면 영구 사망이 있는가 (C7).</summary>
        public bool IsLethal(StageDef stage)
        {
            return SurvivalRules.IsLethal(stage.Dangerous, IsCleared(stage));
        }

        /// <summary>도전할 수 있는가: 가장 앞 번호 단계는 처음부터, 그 뒤는 바로 앞 번호 단계를 클리어해야 열린다.</summary>
        public bool IsUnlocked(StageDef stage)
        {
            var previous = PreviousStage(stage);
            return previous == null || IsCleared(previous);
        }

        /// <summary>번호가 바로 앞인 단계 (없으면 null).</summary>
        public StageDef PreviousStage(StageDef stage)
        {
            StageDef best = null;
            foreach (var other in database.GetAll<StageDef>())
            {
                if (other.StageNumber < stage.StageNumber && (best == null || other.StageNumber > best.StageNumber))
                {
                    best = other;
                }
            }

            return best;
        }

        /// <summary>번호가 바로 다음인 단계 (없으면 null).</summary>
        public StageDef NextStage(StageDef stage)
        {
            StageDef best = null;
            foreach (var other in database.GetAll<StageDef>())
            {
                if (other.StageNumber > stage.StageNumber && (best == null || other.StageNumber < best.StageNumber))
                {
                    best = other;
                }
            }

            return best;
        }

        public bool CanDeploy(HeroData hero)
        {
            return survival.CanDeploy(hero);
        }

        /// <summary>영웅의 기본 진형 (직업 역할 기준). 편성 화면의 처음 값.</summary>
        public BattleRow DefaultRowFor(HeroData hero)
        {
            database.TryGet<JobDef>(hero.jobId, out var job);
            var role = BattleUnitFactory.IsNovice(job) ? BattleUnitFactory.NoviceRole(hero.fightStyle) : job.Role;
            return BattleUnitFactory.DefaultRow(role);
        }

        public PartyStatus CheckParty(StageDef stage, IReadOnlyList<PartySlot> party)
        {
            if (stage == null || stage.MonsterIds.Count == 0)
            {
                return PartyStatus.StageInvalid;
            }

            if (!IsUnlocked(stage))
            {
                return PartyStatus.StageLocked;
            }

            if (party == null || party.Count == 0)
            {
                return PartyStatus.Empty;
            }

            if (party.Count > stage.PartySize)
            {
                return PartyStatus.TooMany;
            }

            var seen = new HashSet<string>();
            foreach (var slot in party)
            {
                if (!seen.Add(slot.HeroId))
                {
                    return PartyStatus.Duplicate;
                }

                var hero = save.heroes.Find(h => h.id == slot.HeroId);
                if (hero == null)
                {
                    return PartyStatus.HeroNotFound;
                }

                if (!survival.CanDeploy(hero))
                {
                    return PartyStatus.HeroUnavailable;
                }
            }

            foreach (var id in stage.MonsterIds)
            {
                if (!database.TryGet<MonsterDef>(id, out _))
                {
                    return PartyStatus.StageInvalid;
                }
            }

            return PartyStatus.Ok;
        }

        /// <summary>편성이 올바르면 전투를 만든다. 실패하면 session은 null.</summary>
        public PartyStatus Start(StageDef stage, IReadOnlyList<PartySlot> party, out BattleSession session)
        {
            session = null;
            var status = CheckParty(stage, party);
            if (status != PartyStatus.Ok)
            {
                return status;
            }

            var allies = new List<BattleUnit>(party.Count);
            foreach (var slot in party)
            {
                var hero = save.heroes.Find(h => h.id == slot.HeroId);
                var unit = BattleUnitFactory.FromHero(hero, database, balance);
                unit.Row = slot.Row;
                allies.Add(unit);
            }

            var enemies = new List<BattleUnit>(stage.MonsterIds.Count);
            foreach (var id in stage.MonsterIds)
            {
                enemies.Add(BattleUnitFactory.FromMonster(database.Get<MonsterDef>(id), database,
                    stage.MonsterHpMultiplier, stage.MonsterAttackMultiplier));
            }

            var rules = new BattleRules
            {
                Lethal = IsLethal(stage),
                WinOnBossDefeat = stage.MissionType == MissionType.BossHunt
            };
            session = new BattleSession(stage, new BattleSimulator(allies, enemies, balance, random, rules));
            return PartyStatus.Ok;
        }

        /// <summary>
        /// 끝난 전투의 결과를 반영한다. 같은 세션을 두 번 넘기면 처음 결과를 그대로 돌려준다.
        /// </summary>
        public ExpeditionResult Finish(BattleSession session)
        {
            if (session.IsResolved)
            {
                return session.Result;
            }

            var battle = session.Battle;
            var result = new ExpeditionResult { Stage = session.Stage };
            if (battle.Outcome == BattleOutcome.Victory && !IsCleared(session.Stage))
            {
                save.clearedStageIds.Add(session.Stage.Id);
                result.FirstClear = true;
            }

            // 영구 사망 여부는 출발할 때 정해진 규칙(battle.Rules)을 따른다 — 이번 승리로 클리어돼도 이번 전투의 사망은 그대로
            result.Survival = survival.Apply(battle, session.Stage.Id);

            // 보상은 생존 처리 뒤: 전사한 영웅은 이미 목록에서 빠져 경험치를 받지 않는다
            result.Rewards = GiveRewards(session, result.FirstClear);
            if (result.FirstClear)
            {
                result.UnlockedStage = NextStage(session.Stage);
            }

            session.Result = result;
            ExpeditionFinished?.Invoke(result);
            return result;
        }

        /// <summary>
        /// 보상 규칙 (Docs/BALANCE.md "보상"):
        /// 승리 = 골드 + 영웅당 경험치, 최초 클리어면 추가 골드·소환석, 반복 클리어면 확률로 소환석 1개.
        /// 전멸·시간 초과 = 살아남은 영웅에게 경험치 일부만. 후퇴 = 보상 없음 (무료 후퇴를 경험치 벌이에 쓰지 못하게).
        /// 나중에 지급 방식을 바꿀 때는 이 함수만 고치면 된다.
        /// </summary>
        private RewardReport GiveRewards(BattleSession session, bool firstClear)
        {
            var stage = session.Stage;
            var outcome = session.Battle.Outcome;
            var report = new RewardReport();

            long exp = 0;
            var aptitudeRatio = 0f; // 직업 적성도 경험치와 같은 비율 (후퇴 = 0)
            if (outcome == BattleOutcome.Victory)
            {
                exp = stage.ExpReward;
                aptitudeRatio = 1f;
                report.Gold = stage.GoldReward + (firstClear ? stage.FirstClearGold : 0);
                if (firstClear)
                {
                    report.SummonStones = stage.FirstClearSummonStones;
                }
                else if (random.Value01() < balance.RepeatClearSummonStoneChance)
                {
                    report.SummonStones = 1;
                    report.LuckySummonStone = true;
                }

                // 승급석: 보스 단계 최초 클리어에 여러 개, 반복 클리어는 확률로 1개 (확률 0인 단계는 난수를 쓰지 않는다)
                if (firstClear)
                {
                    report.AscensionStones = stage.FirstClearAscensionStones;
                }
                else if (stage.RepeatAscensionStoneChance > 0f && random.Value01() < stage.RepeatAscensionStoneChance)
                {
                    report.AscensionStones = 1;
                    report.LuckyAscensionStone = true;
                }
            }
            else if (outcome == BattleOutcome.Defeat || outcome == BattleOutcome.Timeout)
            {
                exp = (long)Math.Round(stage.ExpReward * balance.NonVictoryExpRatio);
                aptitudeRatio = balance.NonVictoryExpRatio;
            }

            save.player.AddResource(ResourceIds.Gold, report.Gold);
            save.player.AddResource(ResourceIds.SummonStone, report.SummonStones);
            save.player.AddResource(ResourceIds.AscensionStone, report.AscensionStones);

            var partyRescues = 0;
            foreach (var ally in session.Battle.Allies)
            {
                if (ally.State == UnitState.Rescued)
                {
                    partyRescues++;
                }
            }

            foreach (var unit in session.Battle.Allies)
            {
                var hero = save.heroes.Find(h => h.id == unit.SourceId);
                if (hero == null)
                {
                    continue; // 전사
                }

                var gain = new HeroExpGain
                {
                    HeroId = hero.id, Name = hero.name, LevelBefore = hero.level,
                    AtMaxLevel = HeroLeveling.IsMaxLevel(hero, balance)
                };
                if (!gain.AtMaxLevel)
                {
                    gain.Exp = exp;
                    HeroLeveling.AddExp(hero, exp, balance);
                }

                gain.LevelAfter = hero.level;
                gain.AtMaxLevel = HeroLeveling.IsMaxLevel(hero, balance);
                if (unit.IsNovice)
                {
                    gain.Aptitude = JobAptitude.Award(hero, unit.Style, unit.HitsLanded, unit.HitsReceived,
                        unit.HealsDone, aptitudeRatio, database, balance);
                }

                // 재능 발견: 후퇴해도 전투에서 겪은 일은 그대로 (레벨 조건은 경험치 반영 뒤라 이번 레벨업도 포함)
                gain.DiscoveredTalentIds = TalentDiscovery.Check(hero, RecordOf(unit, partyRescues), database, random,
                    survival.NowUtc);

                report.Heroes.Add(gain);
            }

            return report;
        }

        /// <summary>전투 유닛의 기록을 재능 발견용 기록으로 옮긴다.</summary>
        private BattleRecord RecordOf(BattleUnit unit, int partyRescues)
        {
            var melee = unit.AttackRange <= balance.DefaultMeleeRange + 0.5f && unit.AttackType == DamageType.Physical;
            return new BattleRecord
            {
                MeleeHits = melee ? unit.HitsLanded : 0,
                MagicActions = (unit.AttackType == DamageType.Magic ? unit.HitsLanded : 0) + unit.HealsDone,
                Evasions = unit.Evasions,
                Misses = unit.Misses,
                LowestHpRatio = unit.LowestHpRatio,
                WasDowned = unit.WasDowned,
                WasRescued = unit.State == UnitState.Rescued,
                PartyRescues = partyRescues
            };
        }
    }
}
