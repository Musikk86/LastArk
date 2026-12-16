using System;
using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Combat;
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

        public bool CanDeploy(HeroData hero)
        {
            return survival.CanDeploy(hero);
        }

        /// <summary>영웅의 기본 진형 (직업 역할 기준). 편성 화면의 처음 값.</summary>
        public BattleRow DefaultRowFor(HeroData hero)
        {
            database.TryGet<JobDef>(hero.jobId, out var job);
            return BattleUnitFactory.DefaultRow(job != null ? job.Role : CombatRole.None);
        }

        public PartyStatus CheckParty(StageDef stage, IReadOnlyList<PartySlot> party)
        {
            if (stage == null || stage.MonsterIds.Count == 0)
            {
                return PartyStatus.StageInvalid;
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
                enemies.Add(BattleUnitFactory.FromMonster(database.Get<MonsterDef>(id), database));
            }

            var rules = new BattleRules { Lethal = IsLethal(stage) };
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
            session.Result = result;
            ExpeditionFinished?.Invoke(result);
            return result;
        }
    }
}
