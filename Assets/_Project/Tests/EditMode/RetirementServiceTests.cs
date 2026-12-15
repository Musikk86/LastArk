using LastArk.Core;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using LastArk.Systems.Save;
using LastArk.Systems.Summon;
using NUnit.Framework;

namespace LastArk.Tests
{
    public sealed class RetirementServiceTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;
        private SaveData save;
        private FakeClock clock;
        private RetirementService retirement;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
            save = SaveData.CreateNew(Now);
            clock = new FakeClock(Now + 500);
            retirement = new RetirementService(data.Balance, clock, save);
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private HeroData AddHero(int star)
        {
            var hero = new HeroFactory(data.Database, data.Balance, new SeededRandom(star)).Create(star, Now);
            save.heroes.Add(hero);
            return hero;
        }

        [Test]
        public void Retire_MovesHeroToHallOfFameAndGivesReward([Values(1, 2, 3)] int star)
        {
            var hero = AddHero(star);
            HallOfFameEntry notified = null;
            retirement.HeroRetired += e => notified = e;

            var status = retirement.Retire(hero.id, out var entry);

            Assert.AreEqual(RetireStatus.Success, status);
            Assert.AreEqual(0, save.heroes.Count, "보유 목록에서 빠진다");
            Assert.AreEqual(1, save.hallOfFame.Count);
            Assert.AreSame(entry, save.hallOfFame[0]);
            Assert.AreSame(entry, notified);
            Assert.AreEqual(hero.id, entry.hero.id);
            Assert.AreEqual(Now + 500, entry.retiredAtUtc);
            Assert.IsTrue(string.IsNullOrEmpty(entry.successorHeroId), "단순 은퇴는 계승자 없음");
            Assert.AreEqual(star, save.player.GetResource(ResourceIds.AscensionStone), "승급석 = 태생 × 1");
        }

        [Test]
        public void Retire_UnknownHero_ChangesNothing()
        {
            AddHero(1);
            Assert.AreEqual(RetireStatus.HeroNotFound, retirement.Retire("no_such_id", out var entry));
            Assert.IsNull(entry);
            Assert.AreEqual(1, save.heroes.Count);
            Assert.AreEqual(0, save.hallOfFame.Count);
            Assert.AreEqual(0, save.player.GetResource(ResourceIds.AscensionStone));
        }

        [Test]
        public void Retire_DeadHero_IsRejected()
        {
            var hero = AddHero(2);
            hero.isAlive = false;
            Assert.AreEqual(RetireStatus.HeroDead, retirement.Retire(hero.id, out _));
            Assert.AreEqual(1, save.heroes.Count);
        }

        [Test]
        public void Retire_FreesSlotForSummon()
        {
            save.player.AddResource(ResourceIds.SummonStone, 20);
            var summon = new SummonService(data.Database, data.Balance, new SeededRandom(3), clock, save);
            summon.Summon(10);
            Assert.AreEqual(SummonStatus.HeroCapReached, summon.Check(1));

            retirement.Retire(save.heroes[0].id, out _);

            Assert.AreEqual(SummonStatus.Success, summon.Check(1));
        }

        [Test]
        public void HallOfFame_SurvivesSaveAndLoad()
        {
            var hero = AddHero(3);
            retirement.Retire(hero.id, out _);

            var storage = new MemorySaveStorage();
            new SaveService(storage, clock).Save(save);
            new SaveService(storage, clock).Load(out var loaded);

            Assert.AreEqual(0, loaded.heroes.Count);
            Assert.AreEqual(1, loaded.hallOfFame.Count);
            Assert.AreEqual(hero.id, loaded.hallOfFame[0].hero.id);
            Assert.AreEqual(hero.name, loaded.hallOfFame[0].hero.name);
            Assert.AreEqual(3, loaded.player.GetResource(ResourceIds.AscensionStone));
        }
    }
}
