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
    /// <summary>Phase 5 3단계: 재능 효과(발견 전에도 적용)와 발견(조건 + 확률).</summary>
    public sealed class TalentTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;
        private HeroFactory factory;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
            factory = new HeroFactory(data.Database, data.Balance, new SeededRandom(11));
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private HeroData HeroWith(params string[] talentIds)
        {
            var hero = factory.Create(1, Now);
            hero.talents.Clear();
            foreach (var id in talentIds)
            {
                hero.talents.Add(new TalentState { talentId = id });
            }

            return hero;
        }

        [Test]
        public void StatTalents_ApplyEvenWhenHidden()
        {
            var plain = HeroWith();
            var frail = HeroWith("talent_frail");
            frail.baseStats = plain.baseStats;
            frail.growthRates = plain.growthRates;

            var plainHp = StatCalculator.Calculate(plain, data.Balance, data.Database).MaxHp;
            var frailHp = StatCalculator.Calculate(frail, data.Balance, data.Database).MaxHp;
            Assert.Less(frailHp, plainHp, "허약 체질은 숨겨진 상태에서도 HP를 줄인다");
            Assert.AreEqual(System.Math.Round(plainHp * 0.9), frailHp, 1);

            var genius = HeroWith("talent_sword_genius");
            genius.baseStats = plain.baseStats;
            Assert.Greater(StatCalculator.Calculate(genius, data.Balance, data.Database).PhysicalAttack,
                StatCalculator.Calculate(plain, data.Balance, data.Database).PhysicalAttack);
        }

        [Test]
        public void WithoutDatabase_NoTalentEffects()
        {
            var frail = HeroWith("talent_frail");
            var noDb = StatCalculator.Calculate(frail, data.Balance).MaxHp;
            frail.talents.Clear();
            Assert.AreEqual(StatCalculator.Calculate(frail, data.Balance, data.Database).MaxHp, noDb);
        }

        [Test]
        public void BattleTalents_SetOnBattleUnit()
        {
            var hero = HeroWith("talent_survival_instinct", "talent_born_commander", "talent_indomitable",
                "talent_absolute_sense");
            var plain = HeroWith();
            plain.baseStats = hero.baseStats;
            plain.growthRates = hero.growthRates;
            var unit = BattleUnitFactory.FromHero(hero, data.Database, data.Balance);
            var baseUnit = BattleUnitFactory.FromHero(plain, data.Database, data.Balance);

            Assert.AreEqual(5f, unit.RescueTimeBonus);
            Assert.AreEqual(1, unit.CommandPointsBonus);
            Assert.AreEqual(0.3f, unit.LowHpAttackRatio, 0.001f);
            Assert.AreEqual(baseUnit.Evasion + 10, unit.Evasion);

            var battle = new BattleSimulator(new List<BattleUnit> { unit },
                new List<BattleUnit> { BattleUnitFactory.FromMonster(data.Database.Get<MonsterDef>("mon_ash_ghoul"), data.Database) },
                data.Balance, new SeededRandom(1));
            Assert.AreEqual(data.Balance.CommandPointsStart + 1, battle.CommandPoints, 0.001f, "타고난 지휘관: 시작 지휘 포인트 +1");
            Assert.AreEqual(data.Balance.RescueTimeSeconds + 5f, battle.RescueTimeOf(unit), 0.001f);
        }

        [Test]
        public void LateBloomer_GrowsFasterFromLevel15()
        {
            var plain = HeroWith();
            var late = HeroWith("talent_late_bloomer");
            late.baseStats = plain.baseStats;
            late.growthRates = plain.growthRates;

            plain.level = late.level = 15;
            Assert.AreEqual(StatCalculator.GetCurrentStats(plain, data.Database).GetTotal(),
                StatCalculator.GetCurrentStats(late, data.Database).GetTotal(), "Lv15까지는 같다");

            plain.level = late.level = 25;
            Assert.Greater(StatCalculator.GetCurrentStats(late, data.Database).GetTotal(),
                StatCalculator.GetCurrentStats(plain, data.Database).GetTotal());
        }

        [Test]
        public void AptitudeTalent_BoostsMatchingJobOnly()
        {
            var hero = HeroWith("talent_sword_genius");
            JobAptitude.Award(hero, FightStyle.Melee, 5, 10, 0, 1f, data.Database, data.Balance);

            var sword = data.Database.Get<JobDef>("job_swordsman");
            Assert.AreEqual((int)System.Math.Round(5 * sword.AptitudePerAction * 1.5f), JobAptitude.Get(hero, "job_swordsman"));
            Assert.AreEqual(10, JobAptitude.Get(hero, "job_shield_knight"), "방패기사 적성에는 보너스 없음");
        }

        [Test]
        public void Discovery_OnlyWhenConditionMet_ThenChance()
        {
            var hero = HeroWith("talent_frail");
            var notDowned = new BattleRecord { LowestHpRatio = 1f };
            for (var i = 0; i < 50; i++)
            {
                Assert.AreEqual(0, TalentDiscovery.Check(hero, notDowned, data.Database, new SeededRandom(i), Now).Count);
            }

            var downed = new BattleRecord { WasDowned = true, LowestHpRatio = 0f };
            var tries = 0;
            while (!hero.talents[0].discovered && tries < 200)
            {
                TalentDiscovery.Check(hero, downed, data.Database, new SeededRandom(1000 + tries), Now);
                tries++;
            }

            Assert.IsTrue(hero.talents[0].discovered);
            Assert.AreEqual(Now, hero.talents[0].discoveredAtUtc);
            Assert.Greater(tries, 0);
        }

        [Test]
        public void Discovery_ChanceRoughlyThirtyPercent()
        {
            var def = data.Database.Get<TalentDef>("talent_absolute_sense");
            var record = new BattleRecord { Evasions = 10, LowestHpRatio = 1f };
            var random = new SeededRandom(5);
            var found = 0;
            for (var i = 0; i < 1000; i++)
            {
                var hero = HeroWith("talent_absolute_sense");
                found += TalentDiscovery.Check(hero, record, data.Database, random, Now).Count;
            }

            Assert.That(found / 1000f, Is.InRange(def.DiscoveryChance - 0.05f, def.DiscoveryChance + 0.05f));
        }

        [Test]
        public void Discovery_RandomChance_RevealsEvenWithoutCondition()
        {
            var random = new SeededRandom(9);
            var found = 0;
            for (var i = 0; i < 2000; i++)
            {
                var hero = HeroWith("talent_smith_hands"); // 발견 조건 없음
                found += TalentDiscovery.Check(hero, new BattleRecord { LowestHpRatio = 1f }, data.Database, random, Now,
                    data.Balance.TalentRandomDiscoveryChance).Count;
            }

            Assert.That(found / 2000f, Is.InRange(data.Balance.TalentRandomDiscoveryChance - 0.01f,
                data.Balance.TalentRandomDiscoveryChance + 0.01f), "우연한 발견");
        }

        [Test]
        public void Discovery_TriggerConditions()
        {
            var hero = HeroWith();
            Assert.IsTrue(TalentDiscovery.Meets(data.Database.Get<TalentDef>("talent_indomitable"), hero,
                new BattleRecord { LowestHpRatio = 0.2f }));
            Assert.IsFalse(TalentDiscovery.Meets(data.Database.Get<TalentDef>("talent_indomitable"), hero,
                new BattleRecord { LowestHpRatio = 0.2f, WasDowned = true }), "쓰러지면 '버텼다'가 아니다");
            Assert.IsTrue(TalentDiscovery.Meets(data.Database.Get<TalentDef>("talent_born_commander"), hero,
                new BattleRecord { PartyRescues = 1, LowestHpRatio = 1f }));
            Assert.IsFalse(TalentDiscovery.Meets(data.Database.Get<TalentDef>("talent_smith_hands"), hero,
                new BattleRecord { MeleeHits = 100, WasDowned = true }), "대장장이의 손은 아직 발견 수단 없음");

            hero.level = 15;
            Assert.IsTrue(TalentDiscovery.Meets(data.Database.Get<TalentDef>("talent_late_bloomer"), hero,
                new BattleRecord { LowestHpRatio = 1f }));
        }

        [Test]
        public void Expedition_ReportsDiscoveredTalents()
        {
            var save = SaveData.CreateNew(Now);
            var survival = new SurvivalService(data.Balance, new FakeClock(Now + 100), save);
            var expedition = new ExpeditionService(data.Database, data.Balance, new SeededRandom(2), save, survival);
            var hero = HeroWith("talent_unlucky");
            save.heroes.Add(hero);
            save.clearedStageIds.Add("stage_01");
            var stage = data.Database.Get<StageDef>("stage_01");
            var party = new List<PartySlot> { new PartySlot(hero.id, BattleRow.Front) };

            var discovered = false;
            for (var i = 0; i < 50 && !discovered; i++)
            {
                expedition.Start(stage, party, out var session);
                session.Battle.Allies[0].Misses = 10;
                session.Battle.Retreat();
                var result = expedition.Finish(session);
                discovered = result.Rewards.Heroes[0].DiscoveredTalentIds.Contains("talent_unlucky");
            }

            Assert.IsTrue(discovered, "후퇴한 전투에서도 겪은 일로 재능이 드러날 수 있다");
            Assert.IsTrue(hero.talents[0].discovered);
            Assert.AreEqual(Now + 100, hero.talents[0].discoveredAtUtc);
        }
    }
}
