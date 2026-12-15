using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Runtime;
using LastArk.Systems.Combat;
using LastArk.Systems.Heroes;
using LastArk.Systems.Save;
using LastArk.Systems.Survival;
using NUnit.Framework;

namespace LastArk.Tests
{
    /// <summary>C6·C7 규칙과 전투 후 부상·영구 사망·추모관 반영.</summary>
    public sealed class SurvivalServiceTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;
        private SaveData save;
        private FakeClock clock;
        private SurvivalService survival;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
            save = SaveData.CreateNew(Now);
            clock = new FakeClock(Now + 100);
            survival = new SurvivalService(data.Balance, clock, save);
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        [Test]
        public void IsLethal_OnlyDangerousStageBeforeFirstClear()
        {
            Assert.IsTrue(SurvivalRules.IsLethal(true, false), "위험 단계, 아직 못 깸 → 영구 사망 있음");
            Assert.IsFalse(SurvivalRules.IsLethal(true, true), "위험 단계지만 이미 깸 → 안전");
            Assert.IsFalse(SurvivalRules.IsLethal(false, false));
            Assert.IsFalse(SurvivalRules.IsLethal(false, true));
        }

        [TestCase(UnitState.Active, BattleOutcome.Defeat, true, HeroFate.Unharmed)]
        [TestCase(UnitState.Rescued, BattleOutcome.Defeat, true, HeroFate.HeavyInjury)]
        [TestCase(UnitState.Rescued, BattleOutcome.Victory, false, HeroFate.LightInjury)]
        [TestCase(UnitState.Downed, BattleOutcome.Victory, true, HeroFate.HeavyInjury)]
        [TestCase(UnitState.Downed, BattleOutcome.Defeat, true, HeroFate.Died)]
        [TestCase(UnitState.Downed, BattleOutcome.Timeout, true, HeroFate.Died)]
        [TestCase(UnitState.Downed, BattleOutcome.Retreat, true, HeroFate.Died)]
        [TestCase(UnitState.Downed, BattleOutcome.Defeat, false, HeroFate.LightInjury)]
        [TestCase(UnitState.Dead, BattleOutcome.Victory, true, HeroFate.Died)]
        public void DecideFate_FollowsRules(UnitState state, BattleOutcome outcome, bool lethal, HeroFate expected)
        {
            var unit = new BattleUnit { IsHero = true, State = state };
            Assert.AreEqual(expected, SurvivalRules.DecideFate(unit, outcome, lethal));
        }

        /// <summary>저장 데이터의 영웅 3명으로 전투를 만들고, 후퇴로 끝낸 뒤 상태를 직접 정한다.</summary>
        private BattleSimulator FinishedBattle(bool lethal, out HeroData standing, out HeroData downed,
            out HeroData rescued)
        {
            var factory = new HeroFactory(data.Database, data.Balance, new SeededRandom(5));
            standing = factory.Create(1, Now);
            downed = factory.Create(1, Now);
            rescued = factory.Create(1, Now);
            save.heroes.AddRange(new[] { standing, downed, rescued });

            var units = new List<BattleUnit>();
            foreach (var hero in save.heroes)
            {
                units.Add(BattleUnitFactory.FromHero(hero, data.Database, data.Balance));
            }

            var monster = BattleUnitFactory.FromMonster(
                data.Database.Get<LastArk.Data.Definitions.MonsterDef>("mon_ash_ghoul"), data.Database);
            var sim = new BattleSimulator(units, new List<BattleUnit> { monster }, data.Balance, new SeededRandom(1),
                lethal ? BattleRules.Dangerous : BattleRules.Safe);
            sim.Retreat();

            units[1].State = UnitState.Downed;
            units[2].State = UnitState.Rescued;
            return sim;
        }

        [Test]
        public void Lethal_Retreat_LeftBehindHeroDies_RescuedHeroIsHeavilyInjured()
        {
            var sim = FinishedBattle(true, out var standing, out var downed, out var rescued);
            var deaths = 0;
            survival.HeroesDied += list => deaths += list.Count;

            var report = survival.Apply(sim, "stage_test");

            Assert.AreEqual(BattleOutcome.Retreat, report.Outcome);
            Assert.IsTrue(report.Lethal);
            Assert.AreEqual(1, report.Count(HeroFate.Unharmed));
            Assert.AreEqual(1, report.Count(HeroFate.Died));
            Assert.AreEqual(1, report.Count(HeroFate.HeavyInjury));
            Assert.AreEqual(1, deaths);

            // 사망: 보유 목록에서 빠지고 추모관에 오른다
            Assert.IsFalse(save.heroes.Contains(downed));
            Assert.AreEqual(1, save.memorial.Count);
            var entry = save.memorial[0];
            Assert.AreSame(downed, entry.hero);
            Assert.IsFalse(entry.hero.isAlive);
            Assert.AreEqual(clock.UtcNowSeconds, entry.diedAtUtc);
            Assert.AreEqual(clock.UtcNowSeconds, entry.hero.deathAtUtc);
            Assert.AreEqual("stage_test", entry.stageId);
            CollectionAssert.AreEquivalent(new[] { standing.id, rescued.id }, entry.partyMemberIds);

            // 중상: 6시간 동안 출전 불가
            Assert.AreEqual(InjurySeverity.Heavy, rescued.injury.severity);
            Assert.AreEqual(clock.UtcNowSeconds + (long)(data.Balance.HeavyInjuryHours * 3600), rescued.injury.recoverAtUtc);
            Assert.IsFalse(survival.CanDeploy(rescued));
            Assert.IsTrue(survival.CanDeploy(standing));

            clock.UtcNowSeconds = rescued.injury.recoverAtUtc;
            Assert.IsTrue(survival.CanDeploy(rescued), "회복 시각이 되면 다시 출전할 수 있다");
        }

        [Test]
        public void Safe_NobodyDies_DownedHeroIsLightlyInjured()
        {
            var sim = FinishedBattle(false, out _, out var downed, out var rescued);

            var report = survival.Apply(sim, "stage_test");

            Assert.AreEqual(0, report.Count(HeroFate.Died));
            Assert.AreEqual(3, save.heroes.Count);
            Assert.AreEqual(0, save.memorial.Count);
            Assert.AreEqual(InjurySeverity.Light, downed.injury.severity);
            Assert.AreEqual(InjurySeverity.Light, rescued.injury.severity);
            Assert.AreEqual(clock.UtcNowSeconds + (long)(data.Balance.LightInjuryHours * 3600), downed.injury.recoverAtUtc);
        }

        [Test]
        public void LightInjury_DoesNotShortenExistingHeavyInjury()
        {
            var sim = FinishedBattle(false, out _, out var downed, out _);
            downed.injury.severity = InjurySeverity.Heavy;
            downed.injury.recoverAtUtc = clock.UtcNowSeconds + 10 * 3600;

            survival.Apply(sim, "stage_test");

            Assert.AreEqual(InjurySeverity.Heavy, downed.injury.severity);
            Assert.AreEqual(clock.UtcNowSeconds + 10 * 3600, downed.injury.recoverAtUtc);
        }

        [Test]
        public void Apply_RejectsUnfinishedBattle()
        {
            var sim = new BattleSimulator(new List<BattleUnit> { new BattleUnit { IsHero = true, MaxHp = 10, Hp = 10 } },
                new List<BattleUnit> { new BattleUnit { MaxHp = 10, Hp = 10 } }, data.Balance, new SeededRandom(1));

            Assert.Throws<System.InvalidOperationException>(() => survival.Apply(sim, "stage_test"));
        }

        [Test]
        public void MemorialAndInjury_SurviveSaveAndLoad()
        {
            var sim = FinishedBattle(true, out _, out var downed, out var rescued);
            survival.Apply(sim, "stage_test");

            var storage = new MemorySaveStorage();
            new SaveService(storage, clock).Save(save);
            new SaveService(storage, clock).Load(out var loaded);

            Assert.AreEqual(2, loaded.heroes.Count);
            Assert.AreEqual(1, loaded.memorial.Count);
            Assert.AreEqual(downed.id, loaded.memorial[0].hero.id);
            Assert.IsFalse(loaded.memorial[0].hero.isAlive);
            var loadedRescued = loaded.heroes.Find(h => h.id == rescued.id);
            Assert.AreEqual(InjurySeverity.Heavy, loadedRescued.injury.severity);
            Assert.AreEqual(rescued.injury.recoverAtUtc, loadedRescued.injury.recoverAtUtc);
        }

        [Test]
        public void OldSaveWithoutNewFields_LoadsWithDefaults()
        {
            // Phase 2 저장 파일에는 injury·memorial이 없다 → 기본값(부상 없음, 빈 추모관)으로 불러와야 한다
            var hero = new HeroFactory(data.Database, data.Balance, new SeededRandom(1)).Create(1, Now);
            var obj = Newtonsoft.Json.Linq.JObject.FromObject(hero);
            Assert.IsTrue(obj.Remove("injury"));
            var json = obj.ToString();
            StringAssert.DoesNotContain("injury", json);

            var loaded = Newtonsoft.Json.JsonConvert.DeserializeObject<HeroData>(json);
            Assert.IsNotNull(loaded.injury);
            Assert.IsFalse(loaded.injury.IsInjured(Now));
            Assert.IsNotNull(Newtonsoft.Json.JsonConvert.DeserializeObject<SaveData>("{}").memorial);
        }
    }
}
