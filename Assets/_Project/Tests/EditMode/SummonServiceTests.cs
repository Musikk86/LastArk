using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Save;
using LastArk.Systems.Summon;
using Newtonsoft.Json;
using NUnit.Framework;

namespace LastArk.Tests
{
    public sealed class SummonServiceTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;
        private SaveData save;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
            save = SaveData.CreateNew(Now);
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private SummonService Service(int seed = 1)
        {
            return new SummonService(data.Database, data.Balance, new SeededRandom(seed), new FakeClock(Now), save);
        }

        [Test]
        public void NewGame_StartsWithSummonStones()
        {
            NewGameSetup.Apply(save, data.Balance);
            Assert.AreEqual(data.Balance.StartingSummonStones, save.player.GetResource(ResourceIds.SummonStone));
        }

        [Test]
        public void Summon_SpendsStonesAndAddsHeroes()
        {
            save.player.AddResource(ResourceIds.SummonStone, 10);
            var service = Service();
            var eventCount = 0;
            service.HeroesSummoned += heroes => eventCount += heroes.Count;

            var result = service.Summon(1);

            Assert.AreEqual(SummonStatus.Success, result.Status);
            Assert.AreEqual(1, result.Heroes.Count);
            Assert.AreEqual(1, save.heroes.Count);
            Assert.AreSame(result.Heroes[0], save.heroes[0]);
            Assert.AreEqual(Now, save.heroes[0].summonedAtUtc);
            Assert.AreEqual(9, save.player.GetResource(ResourceIds.SummonStone));
            Assert.AreEqual(1, save.player.totalSummons);
            Assert.AreEqual(1, eventCount);
        }

        [Test]
        public void MultiSummon_AddsTenHeroes()
        {
            save.player.AddResource(ResourceIds.SummonStone, 10);
            var result = Service().Summon(10);

            Assert.AreEqual(SummonStatus.Success, result.Status);
            Assert.AreEqual(10, save.heroes.Count);
            Assert.AreEqual(0, save.player.GetResource(ResourceIds.SummonStone));
        }

        [Test]
        public void NotEnoughStones_ChangesNothing()
        {
            save.player.AddResource(ResourceIds.SummonStone, 9);
            var result = Service().Summon(10);

            Assert.AreEqual(SummonStatus.NotEnoughStones, result.Status);
            Assert.AreEqual(10, result.Required);
            Assert.AreEqual(9, result.Available);
            Assert.AreEqual(0, result.Heroes.Count);
            Assert.AreEqual(0, save.heroes.Count);
            Assert.AreEqual(9, save.player.GetResource(ResourceIds.SummonStone));
        }

        [Test]
        public void HeroCapReached_BlocksWithoutSpendingStones()
        {
            // 거점 Lv1 보유 한도 = 10명
            save.player.AddResource(ResourceIds.SummonStone, 100);
            var service = Service();
            Assert.AreEqual(10, service.HeroCap);
            Assert.IsTrue(service.Summon(8).IsSuccess);

            var result = service.Summon(10);

            Assert.AreEqual(SummonStatus.HeroCapReached, result.Status);
            Assert.AreEqual(2, result.Available, "빈자리");
            Assert.AreEqual(8, save.heroes.Count);
            Assert.AreEqual(92, save.player.GetResource(ResourceIds.SummonStone), "막힌 소환은 소환석을 쓰지 않는다");

            Assert.IsTrue(service.Summon(2).IsSuccess, "빈자리만큼은 소환 가능");
            Assert.AreEqual(SummonStatus.HeroCapReached, service.Check(1));
        }

        [Test]
        public void HeroCap_GrowsWithBaseLevel()
        {
            save.baseData.baseLevel = 2;
            Assert.AreEqual(20, Service().HeroCap);
        }

        [Test]
        public void InvalidCount_IsRejected()
        {
            save.player.AddResource(ResourceIds.SummonStone, 10);
            Assert.AreEqual(SummonStatus.InvalidCount, Service().Summon(0).Status);
            Assert.AreEqual(10, save.player.GetResource(ResourceIds.SummonStone));
        }

        [Test]
        public void StarDistribution_MatchesMvpRatesWithinTwoPercent()
        {
            // ROADMAP Phase 2 완료 조건: 등급 비율이 설정 확률 ±2% 이내
            const int samples = 10000;
            data.Balance.SetHeroCapOverrideForTests(samples);
            save.player.AddResource(ResourceIds.SummonStone, samples);

            var result = Service(41).Summon(samples);
            Assert.AreEqual(SummonStatus.Success, result.Status);

            var counts = new int[4];
            foreach (var hero in save.heroes)
            {
                counts[hero.birthStar]++;
            }

            Assert.AreEqual(55f, counts[1] * 100f / samples, 2f, "1성");
            Assert.AreEqual(33f, counts[2] * 100f / samples, 2f, "2성");
            Assert.AreEqual(12f, counts[3] * 100f / samples, 2f, "3성");
        }

        [Test]
        public void SummonedHeroes_AreIdenticalAfterSaveAndLoad()
        {
            save.player.AddResource(ResourceIds.SummonStone, 10);
            Service().Summon(10);

            var storage = new MemorySaveStorage();
            var clock = new FakeClock(Now);
            new SaveService(storage, clock).Save(save);
            new SaveService(storage, clock).Load(out var loaded);

            Assert.AreEqual(JsonConvert.SerializeObject(save.heroes), JsonConvert.SerializeObject(loaded.heroes));
            Assert.AreEqual(10, loaded.player.totalSummons);
        }

        [Test]
        public void MissingRateTable_IsReported()
        {
            save.player.AddResource(ResourceIds.SummonStone, 10);
            data.Database.EditorSetDefinitions(data.Database.GetAll<OriginDef>());

            Assert.AreEqual(SummonStatus.MissingRateTable, Service().Summon(1).Status);
            Assert.AreEqual(10, save.player.GetResource(ResourceIds.SummonStone));
        }
    }
}
