using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Combat;
using LastArk.Systems.Expedition;
using LastArk.Systems.Heroes;
using LastArk.Systems.Survival;
using NUnit.Framework;

namespace LastArk.Tests
{
    /// <summary>출정: 단계 목록·해금·위험 판단(C7)·파티 검사·전투 생성·결과 반영.</summary>
    public sealed class ExpeditionServiceTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;
        private SaveData save;
        private FakeClock clock;
        private ExpeditionService expedition;
        private StageDef firstStage;
        private StageDef secondStage;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
            save = SaveData.CreateNew(Now);
            clock = new FakeClock(Now + 100);
            var survival = new SurvivalService(data.Balance, clock, save);
            expedition = new ExpeditionService(data.Database, data.Balance, new SeededRandom(1), save, survival);
            firstStage = data.Database.Get<StageDef>("stage_01");
            secondStage = data.Database.Get<StageDef>("stage_02");
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private List<PartySlot> AddHeroes(int count)
        {
            var factory = new HeroFactory(data.Database, data.Balance, new SeededRandom(7));
            var party = new List<PartySlot>();
            for (var i = 0; i < count; i++)
            {
                var hero = factory.Create(1, Now);
                save.heroes.Add(hero);
                party.Add(new PartySlot(hero.id, BattleRow.Front));
            }

            return party;
        }

        /// <summary>적을 모두 쓰러뜨린 상태로 만들어 한 틱 진행 → 승리.</summary>
        private static void ForceVictory(BattleSimulator battle)
        {
            foreach (var enemy in battle.Enemies)
            {
                enemy.Hp = 0;
                enemy.State = UnitState.Dead;
            }

            battle.Step();
        }

        [Test]
        public void Stages_AreSortedByNumber_AndAllAreDangerous()
        {
            var stages = expedition.GetStages();
            Assert.GreaterOrEqual(stages.Count, 2);
            Assert.AreSame(firstStage, stages[0]);
            Assert.AreSame(secondStage, stages[1]);
            foreach (var stage in stages)
            {
                Assert.IsTrue(stage.Dangerous, $"{stage.Id}: 2026-12-16 결정 — 1~10단계 모두 위험 단계");
                Assert.AreEqual(5, stage.PartySize);
                foreach (var id in stage.MonsterIds)
                {
                    Assert.IsTrue(data.Database.TryGet<MonsterDef>(id, out _), id);
                }
            }
        }

        [Test]
        public void IsLethal_OnlyUntilCleared()
        {
            Assert.IsTrue(expedition.IsLethal(firstStage));
            Assert.IsTrue(expedition.IsLethal(secondStage));

            save.clearedStageIds.Add(firstStage.Id);
            Assert.IsFalse(expedition.IsLethal(firstStage), "C7: 클리어한 위험 단계는 안전");
            Assert.IsTrue(expedition.IsLethal(secondStage));
        }

        [Test]
        public void Unlock_FirstStageOpen_NextOpensAfterClear()
        {
            Assert.IsTrue(expedition.IsUnlocked(firstStage));
            Assert.IsFalse(expedition.IsUnlocked(secondStage));
            Assert.AreSame(firstStage, expedition.PreviousStage(secondStage));
            Assert.AreSame(secondStage, expedition.NextStage(firstStage));

            var party = AddHeroes(1);
            Assert.AreEqual(PartyStatus.StageLocked, expedition.CheckParty(secondStage, party));
            Assert.AreEqual(PartyStatus.StageLocked, expedition.Start(secondStage, party, out var none));
            Assert.IsNull(none);

            save.clearedStageIds.Add(firstStage.Id);
            Assert.IsTrue(expedition.IsUnlocked(secondStage));
            Assert.AreEqual(PartyStatus.Ok, expedition.CheckParty(secondStage, party));
        }

        [Test]
        public void CheckParty_RejectsInvalidParties()
        {
            var party = AddHeroes(6);

            Assert.AreEqual(PartyStatus.Empty, expedition.CheckParty(firstStage, new List<PartySlot>()));
            Assert.AreEqual(PartyStatus.TooMany, expedition.CheckParty(firstStage, party));
            Assert.AreEqual(PartyStatus.StageInvalid, expedition.CheckParty(null, party));
            Assert.AreEqual(PartyStatus.Duplicate,
                expedition.CheckParty(firstStage, new List<PartySlot> { party[0], party[0] }));
            Assert.AreEqual(PartyStatus.HeroNotFound,
                expedition.CheckParty(firstStage, new List<PartySlot> { new PartySlot("없는 영웅", BattleRow.Front) }));

            var injured = save.heroes.Find(h => h.id == party[1].HeroId);
            injured.injury.severity = InjurySeverity.Heavy;
            injured.injury.recoverAtUtc = clock.UtcNowSeconds + 3600;
            Assert.AreEqual(PartyStatus.HeroUnavailable,
                expedition.CheckParty(firstStage, new List<PartySlot> { party[0], party[1] }));

            Assert.AreEqual(PartyStatus.Ok, expedition.CheckParty(firstStage, new List<PartySlot> { party[0], party[2] }));
        }

        [Test]
        public void Start_BuildsBattleWithChosenRowsAndStageRules()
        {
            var party = AddHeroes(3);
            party[1].Row = BattleRow.Back;

            Assert.AreEqual(PartyStatus.Ok, expedition.Start(firstStage, party, out var session));
            Assert.AreSame(firstStage, session.Stage);
            Assert.IsTrue(session.Battle.Rules.Lethal);
            Assert.AreEqual(3, session.Battle.Allies.Count);
            Assert.AreEqual(firstStage.MonsterIds.Count, session.Battle.Enemies.Count);
            Assert.AreEqual(BattleRow.Back, session.Battle.Allies[1].Row);
            Assert.AreEqual(party[1].HeroId, session.Battle.Allies[1].SourceId);

            save.clearedStageIds.Add(firstStage.Id);
            Assert.AreEqual(PartyStatus.Ok, expedition.Start(firstStage, party, out var clearedSession));
            Assert.IsFalse(clearedSession.Battle.Rules.Lethal, "클리어한 단계는 안전 규칙으로 시작");
        }

        [Test]
        public void Start_InvalidParty_GivesNoSession()
        {
            Assert.AreEqual(PartyStatus.Empty, expedition.Start(firstStage, new List<PartySlot>(), out var session));
            Assert.IsNull(session);
        }

        [Test]
        public void Victory_RecordsFirstClearOnce_AndUnlocksNext()
        {
            var party = AddHeroes(2);
            expedition.Start(firstStage, party, out var session);
            ForceVictory(session.Battle);
            Assert.AreEqual(BattleOutcome.Victory, session.Battle.Outcome);

            var finishedCount = 0;
            expedition.ExpeditionFinished += _ => finishedCount++;
            var result = expedition.Finish(session);

            Assert.IsTrue(result.FirstClear);
            Assert.AreSame(secondStage, result.UnlockedStage);
            Assert.IsTrue(expedition.IsCleared(firstStage));
            Assert.IsFalse(expedition.IsLethal(firstStage));
            Assert.IsTrue(expedition.IsUnlocked(secondStage));
            Assert.AreEqual(2, result.Survival.Count(HeroFate.Unharmed));

            // 같은 세션을 다시 넘겨도 두 번 반영되지 않는다
            Assert.AreSame(result, expedition.Finish(session));
            Assert.AreEqual(1, finishedCount);
            Assert.AreEqual(1, save.clearedStageIds.Count);

            // 두 번째 승리는 최초 클리어가 아니다
            expedition.Start(firstStage, party, out var again);
            ForceVictory(again.Battle);
            var second = expedition.Finish(again);
            Assert.IsFalse(second.FirstClear);
            Assert.IsNull(second.UnlockedStage);
            Assert.AreEqual(1, save.clearedStageIds.Count);
        }

        [Test]
        public void LethalVictory_DownedHeroIsHeavilyInjured_NotKilled()
        {
            var party = AddHeroes(2);
            expedition.Start(firstStage, party, out var session);
            var downed = session.Battle.Allies[0];
            downed.Hp = 0;
            downed.State = UnitState.Downed;
            ForceVictory(session.Battle);

            var result = expedition.Finish(session);

            Assert.AreEqual(1, result.Survival.Count(HeroFate.HeavyInjury));
            Assert.AreEqual(0, save.memorial.Count);
            Assert.AreEqual(2, save.heroes.Count);
        }

        [Test]
        public void LethalRetreat_LeftBehindHeroDies_StageStaysUncleared()
        {
            var party = AddHeroes(3);
            expedition.Start(firstStage, party, out var session);
            var downed = session.Battle.Allies[2];
            downed.Hp = 0;
            downed.State = UnitState.Downed;
            session.Battle.Retreat();

            var result = expedition.Finish(session);

            Assert.IsFalse(result.FirstClear);
            Assert.IsFalse(expedition.IsCleared(firstStage));
            Assert.IsFalse(expedition.IsUnlocked(secondStage));
            Assert.AreEqual(1, result.Survival.Count(HeroFate.Died));
            Assert.AreEqual(1, save.memorial.Count);
            Assert.AreEqual(firstStage.Id, save.memorial[0].stageId);
            Assert.IsNull(save.heroes.Find(h => h.id == downed.SourceId), "전사한 영웅은 목록에서 사라진다");
        }

        [Test]
        public void ClearedStage_Defeat_NobodyDies()
        {
            save.clearedStageIds.Add(firstStage.Id);
            var party = AddHeroes(2);
            expedition.Start(firstStage, party, out var session);
            foreach (var ally in session.Battle.Allies)
            {
                ally.Hp = 0;
                ally.State = UnitState.Downed;
            }

            session.Battle.Step();
            Assert.AreEqual(BattleOutcome.Defeat, session.Battle.Outcome);

            var result = expedition.Finish(session);
            Assert.AreEqual(0, result.Survival.Count(HeroFate.Died));
            Assert.AreEqual(2, result.Survival.Count(HeroFate.LightInjury));
            Assert.AreEqual(0, save.memorial.Count);
        }

        [Test]
        public void RealBattle_StageOne_RunsToEnd()
        {
            var party = AddHeroes(5);
            expedition.Start(firstStage, party, out var session);

            var outcome = session.Battle.RunToEnd();
            var result = expedition.Finish(session);

            TestContext.WriteLine($"무직 1성 Lv1 5명 vs 1단계: {outcome}, {session.Battle.Time:0.0}초, " +
                                  $"전사 {result.Survival.Count(HeroFate.Died)}명");
            Assert.AreNotEqual(BattleOutcome.Ongoing, outcome);
            Assert.AreEqual(5, result.Survival.Fates.Count);
        }
    }
}
