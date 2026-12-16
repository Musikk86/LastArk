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
    /// <summary>Phase 5 2단계: 승급(1→4성)과 보스 단계 승급석.</summary>
    public sealed class AscensionTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;
        private SaveData save;
        private AscensionService ascension;
        private HeroFactory factory;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
            save = SaveData.CreateNew(Now);
            ascension = new AscensionService(data.Database, data.Balance, save);
            factory = new HeroFactory(data.Database, data.Balance, new SeededRandom(3));
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private HeroData MaxLevelHero(int star, string jobId = JobDef.NoneId)
        {
            var hero = factory.Create(1, Now);
            hero.currentStar = star;
            hero.jobId = jobId;
            hero.level = HeroLeveling.MaxLevel(hero, data.Balance);
            save.heroes.Add(hero);
            return hero;
        }

        private void Give(long stones, long gold)
        {
            save.player.AddResource(ResourceIds.AscensionStone, stones);
            save.player.AddResource(ResourceIds.Gold, gold);
        }

        [Test]
        public void Ascend_SpendsCost_RaisesStarAndMaxLevel()
        {
            var hero = MaxLevelHero(1);
            hero.exp = 0;
            var stones = data.Balance.AscensionStoneCost(1);
            var gold = data.Balance.AscensionGoldCost(1);
            Give(stones + 1, gold + 10);

            Assert.AreEqual(AscensionStatus.Ok, ascension.Ascend(hero.id));
            Assert.AreEqual(2, hero.currentStar);
            Assert.AreEqual(10, hero.level, "레벨은 그대로");
            Assert.AreEqual(data.Balance.MaxLevelByStar[1], HeroLeveling.MaxLevel(hero, data.Balance));
            Assert.IsFalse(HeroLeveling.IsMaxLevel(hero, data.Balance), "다시 경험치를 쌓을 수 있다");
            Assert.AreEqual(1, save.player.GetResource(ResourceIds.AscensionStone));
            Assert.AreEqual(10, save.player.GetResource(ResourceIds.Gold));
        }

        [Test]
        public void Ascend_NotMaxLevel_Fails_NothingSpent()
        {
            var hero = MaxLevelHero(1);
            hero.level = 9;
            Give(100, 100000);

            Assert.AreEqual(AscensionStatus.NotMaxLevel, ascension.Ascend(hero.id));
            Assert.AreEqual(1, hero.currentStar);
            Assert.AreEqual(100, save.player.GetResource(ResourceIds.AscensionStone));
        }

        [Test]
        public void Ascend_NotEnoughStonesOrGold_Fails_NothingSpent()
        {
            var hero = MaxLevelHero(1);
            Give(data.Balance.AscensionStoneCost(1) - 1, 100000);
            Assert.AreEqual(AscensionStatus.NotEnoughStones, ascension.Ascend(hero.id));
            Assert.AreEqual(100000, save.player.GetResource(ResourceIds.Gold));

            save.player.resources.Clear();
            Give(100, data.Balance.AscensionGoldCost(1) - 1);
            Assert.AreEqual(AscensionStatus.NotEnoughGold, ascension.Ascend(hero.id));
            Assert.AreEqual(100, save.player.GetResource(ResourceIds.AscensionStone));
            Assert.AreEqual(1, hero.currentStar);
        }

        [Test]
        public void Ascend_NoviceStopsAtTwoStars_JobAllowsMore()
        {
            Give(1000, 1000000);
            var novice = MaxLevelHero(2);
            Assert.AreEqual(AscensionStatus.NeedsJob, ascension.Check(novice), "무직은 2성까지");

            var swordsman = MaxLevelHero(2, "job_swordsman");
            Assert.AreEqual(AscensionStatus.Ok, ascension.Ascend(swordsman.id));
            Assert.AreEqual(3, swordsman.currentStar);
        }

        [Test]
        public void Ascend_StopsAtMaxStar()
        {
            Give(1000, 1000000);
            var hero = MaxLevelHero(data.Balance.AscensionMaxStar, "job_swordsman");
            Assert.AreEqual(AscensionStatus.MaxStarReached, ascension.Check(hero));
        }

        [Test]
        public void Ascend_CostSameRegardlessOfBirthStar()
        {
            var low = factory.Create(1, Now);
            var high = factory.Create(3, Now);
            low.currentStar = 3;
            high.currentStar = 3;
            Assert.AreEqual(ascension.StoneCost(low), ascension.StoneCost(high), "C4: 태생 할인 없음");
            Assert.AreEqual(ascension.GoldCost(low), ascension.GoldCost(high));
        }

        [Test]
        public void BossStage_GivesAscensionStones_FirstClearAndSometimesOnRepeat()
        {
            var survival = new SurvivalService(data.Balance, new FakeClock(Now + 100), save);
            var expedition = new ExpeditionService(data.Database, data.Balance, new SeededRandom(5), save, survival);
            var boss = data.Database.Get<StageDef>("stage_05");
            save.clearedStageIds.AddRange(new[] { "stage_01", "stage_02", "stage_03", "stage_04" });
            var hero = factory.Create(1, Now);
            save.heroes.Add(hero);
            var party = new List<PartySlot> { new PartySlot(hero.id, BattleRow.Front) };

            ExpeditionResult Win()
            {
                expedition.Start(boss, party, out var session);
                foreach (var enemy in session.Battle.Enemies)
                {
                    enemy.Hp = 0;
                    enemy.State = UnitState.Dead;
                }

                session.Battle.Step();
                return expedition.Finish(session);
            }

            var first = Win();
            Assert.AreEqual(boss.FirstClearAscensionStones, first.Rewards.AscensionStones);
            Assert.AreEqual(boss.FirstClearAscensionStones, save.player.GetResource(ResourceIds.AscensionStone));

            var lucky = 0;
            for (var i = 0; i < 200; i++)
            {
                var result = Win();
                Assert.LessOrEqual(result.Rewards.AscensionStones, 1);
                if (result.Rewards.LuckyAscensionStone)
                {
                    lucky++;
                }
            }

            Assert.AreEqual(boss.FirstClearAscensionStones + lucky, save.player.GetResource(ResourceIds.AscensionStone));
            Assert.That(lucky, Is.InRange(40, 100), $"35% → 200번 중 약 70번 (실제 {lucky})");
        }

        [Test]
        public void NormalStage_GivesNoAscensionStones()
        {
            var stage = data.Database.Get<StageDef>("stage_01");
            Assert.AreEqual(0, stage.FirstClearAscensionStones);
            Assert.AreEqual(0f, stage.RepeatAscensionStoneChance);
        }
    }
}
