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
    /// <summary>출정 보상: 골드·소환석·경험치 (ExpeditionService.GiveRewards).</summary>
    public sealed class ExpeditionRewardTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;
        private SaveData save;
        private ExpeditionService expedition;
        private StageDef stage;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
            save = SaveData.CreateNew(Now);
            var survival = new SurvivalService(data.Balance, new FakeClock(Now + 100), save);
            expedition = new ExpeditionService(data.Database, data.Balance, new SeededRandom(1), save, survival);
            stage = data.Database.Get<StageDef>("stage_01");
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

        private HeroData HeroOf(PartySlot slot)
        {
            return save.heroes.Find(h => h.id == slot.HeroId);
        }

        private ExpeditionResult Win(List<PartySlot> party)
        {
            expedition.Start(stage, party, out var session);
            foreach (var enemy in session.Battle.Enemies)
            {
                enemy.Hp = 0;
                enemy.State = UnitState.Dead;
            }

            session.Battle.Step();
            return expedition.Finish(session);
        }

        [Test]
        public void FirstClear_GivesGoldStonesAndExp()
        {
            var party = AddHeroes(2);
            var result = Win(party);

            Assert.AreEqual(stage.GoldReward + stage.FirstClearGold, result.Rewards.Gold);
            Assert.AreEqual(stage.FirstClearSummonStones, result.Rewards.SummonStones);
            Assert.AreEqual(stage.GoldReward + stage.FirstClearGold, save.player.GetResource(ResourceIds.Gold));
            Assert.AreEqual(stage.FirstClearSummonStones, save.player.GetResource(ResourceIds.SummonStone));

            Assert.AreEqual(2, result.Rewards.Heroes.Count);
            foreach (var gain in result.Rewards.Heroes)
            {
                Assert.AreEqual(stage.ExpReward, gain.Exp);
            }

            // 1단계 경험치 60 → Lv2 (필요 50), 남은 10
            Assert.AreEqual(2, HeroOf(party[0]).level);
            Assert.AreEqual(stage.ExpReward - 50, HeroOf(party[0]).exp);
            Assert.IsTrue(result.Rewards.Heroes[0].LeveledUp);
        }

        [Test]
        public void RepeatClear_GivesGoldAndExp_StoneOnlySometimes()
        {
            var party = AddHeroes(1);
            Win(party);
            var goldAfterFirst = save.player.GetResource(ResourceIds.Gold);
            var stonesAfterFirst = save.player.GetResource(ResourceIds.SummonStone);

            const int repeats = 200;
            var lucky = 0;
            for (var i = 0; i < repeats; i++)
            {
                var result = Win(party);
                Assert.IsFalse(result.FirstClear);
                Assert.AreEqual(stage.GoldReward, result.Rewards.Gold);
                Assert.LessOrEqual(result.Rewards.SummonStones, 1);
                if (result.Rewards.LuckySummonStone)
                {
                    lucky++;
                }
            }

            Assert.AreEqual(goldAfterFirst + repeats * stage.GoldReward, save.player.GetResource(ResourceIds.Gold));
            Assert.AreEqual(stonesAfterFirst + lucky, save.player.GetResource(ResourceIds.SummonStone));

            // 확률 10% → 200번 중 대략 20번 (넉넉한 범위)
            Assert.That(lucky, Is.InRange(5, 45), $"반복 클리어 소환석 {lucky}회");
            Assert.AreEqual(10, HeroOf(party[0]).level, "반복 사냥으로 1성 최대 레벨까지");
        }

        [Test]
        public void Defeat_SurvivorsGetPartialExp_NoGoldOrStones()
        {
            save.clearedStageIds.Add(stage.Id); // 안전 규칙 (경상만)
            var party = AddHeroes(2);
            expedition.Start(stage, party, out var session);
            foreach (var ally in session.Battle.Allies)
            {
                ally.Hp = 0;
                ally.State = UnitState.Downed;
            }

            session.Battle.Step();
            var result = expedition.Finish(session);

            Assert.AreEqual(BattleOutcome.Defeat, result.Survival.Outcome);
            Assert.AreEqual(0, result.Rewards.Gold);
            Assert.AreEqual(0, result.Rewards.SummonStones);
            var expected = (long)System.Math.Round(stage.ExpReward * data.Balance.NonVictoryExpRatio);
            Assert.AreEqual(expected, result.Rewards.Heroes[0].Exp);
            Assert.AreEqual(expected, HeroOf(party[0]).exp);
        }

        [Test]
        public void Retreat_GivesNothing()
        {
            var party = AddHeroes(2);
            expedition.Start(stage, party, out var session);
            session.Battle.Retreat();
            var result = expedition.Finish(session);

            Assert.AreEqual(0, result.Rewards.Gold);
            Assert.AreEqual(0, result.Rewards.SummonStones);
            Assert.AreEqual(0, result.Rewards.Heroes[0].Exp, "무료 후퇴로 경험치를 벌 수 없다");
            Assert.AreEqual(0, HeroOf(party[0]).exp);
        }

        [Test]
        public void DeadHero_GetsNoExp_SurvivorsDo()
        {
            var party = AddHeroes(2);
            expedition.Start(stage, party, out var session);
            var fallen = session.Battle.Allies[0];
            fallen.Hp = 0;
            fallen.State = UnitState.Dead; // 구조 시간 초과로 전사한 상태
            foreach (var enemy in session.Battle.Enemies)
            {
                enemy.Hp = 0;
                enemy.State = UnitState.Dead;
            }

            session.Battle.Step();
            var result = expedition.Finish(session);

            Assert.AreEqual(1, result.Survival.Count(HeroFate.Died));
            Assert.AreEqual(1, result.Rewards.Heroes.Count);
            Assert.AreEqual(party[1].HeroId, result.Rewards.Heroes[0].HeroId);
        }

        [Test]
        public void MaxLevelHero_GetsNoExp()
        {
            var party = AddHeroes(1);
            HeroOf(party[0]).level = 10;
            var result = Win(party);

            Assert.IsTrue(result.Rewards.Heroes[0].AtMaxLevel);
            Assert.AreEqual(0, result.Rewards.Heroes[0].Exp);
            Assert.AreEqual(10, HeroOf(party[0]).level);
        }
    }
}
