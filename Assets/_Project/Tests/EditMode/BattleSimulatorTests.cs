using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Combat;
using LastArk.Systems.Heroes;
using NUnit.Framework;

namespace LastArk.Tests
{
    public sealed class BattleSimulatorTests
    {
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

        private static BattleUnit Unit(string name, bool hero, int hp, int attack, int defense = 0,
            float range = 1.2f, CombatRole role = CombatRole.Melee, SkillDef skill = null)
        {
            return new BattleUnit
            {
                Name = name,
                IsHero = hero,
                Role = role,
                Row = BattleUnitFactory.DefaultRow(role),
                MaxHp = hp,
                Hp = hp,
                PhysicalAttack = attack,
                MagicAttack = attack,
                PhysicalDefense = defense,
                MagicDefense = defense,
                AttackType = DamageType.Physical,
                AttackInterval = 1f,
                AttackRange = range,
                MoveSpeed = 3f,
                Accuracy = 10,
                Evasion = 0,
                Skill = skill
            };
        }

        private static List<BattleUnit> Team(bool hero, int count, int hp, int attack)
        {
            var list = new List<BattleUnit>();
            for (var i = 0; i < count; i++)
            {
                list.Add(Unit((hero ? "영웅" : "몬스터") + i, hero, hp, attack));
            }

            return list;
        }

        private BattleSimulator Simulator(List<BattleUnit> allies, List<BattleUnit> enemies, int seed = 1)
        {
            return new BattleSimulator(allies, enemies, data.Balance, new SeededRandom(seed));
        }

        [Test]
        public void StrongAllies_Win()
        {
            var sim = Simulator(Team(true, 3, 1000, 100), Team(false, 3, 50, 1));

            Assert.AreEqual(BattleOutcome.Victory, sim.RunToEnd());
            foreach (var enemy in sim.Enemies)
            {
                Assert.AreEqual(UnitState.Dead, enemy.State);
            }

            foreach (var ally in sim.Allies)
            {
                Assert.AreEqual(UnitState.Active, ally.State);
            }

            Assert.Less(sim.Time, 60f);
        }

        [Test]
        public void WeakAllies_AreAllDowned_AndDownedHeroesAreNotAttacked()
        {
            var sim = Simulator(Team(true, 3, 50, 1), Team(false, 3, 1000, 100));
            var downed = new HashSet<int>();

            var outcome = sim.RunToEnd(s =>
            {
                foreach (var e in s.StepEvents)
                {
                    if ((e.Type == BattleEventType.Hit || e.Type == BattleEventType.Miss) && downed.Contains(e.Target))
                    {
                        Assert.Fail($"전투 불능 유닛 {e.Target}이(가) 공격받음");
                    }

                    if (e.Type == BattleEventType.Downed)
                    {
                        downed.Add(e.Target);
                    }
                }
            });

            Assert.AreEqual(BattleOutcome.Defeat, outcome);
            Assert.AreEqual(3, downed.Count);
            foreach (var ally in sim.Allies)
            {
                Assert.AreEqual(UnitState.Downed, ally.State, "영웅은 사망이 아니라 전투 불능");
                Assert.AreEqual(0, ally.Hp);
            }
        }

        [Test]
        public void EndlessFight_TimesOut()
        {
            var sim = Simulator(Team(true, 2, 1_000_000, 1), Team(false, 2, 1_000_000, 1));

            Assert.AreEqual(BattleOutcome.Timeout, sim.RunToEnd());
            Assert.AreEqual(data.Balance.BattleTimeLimitSeconds, sim.Time, 0.2f);
        }

        [Test]
        public void SameSeed_GivesSameBattle()
        {
            var first = RunMvpBattle(7);
            var second = RunMvpBattle(7);

            Assert.AreEqual(first.Outcome, second.Outcome);
            Assert.AreEqual(first.Time, second.Time, 0.0001f);
            for (var i = 0; i < first.Units.Count; i++)
            {
                Assert.AreEqual(first.Units[i].Hp, second.Units[i].Hp, first.Units[i].Name);
                Assert.AreEqual(first.Units[i].Position, second.Units[i].Position);
            }
        }

        [Test]
        public void MvpParty_VersusStageOneMonsters_FinishesWithinTimeLimit([Values(1, 2, 3, 4, 5)] int seed)
        {
            var sim = RunMvpBattle(seed);
            TestContext.WriteLine($"시드 {seed}: {sim.Outcome}, {sim.Time:0.0}초");
            Assert.AreNotEqual(BattleOutcome.Timeout, sim.Outcome, "1단계 전투가 제한 시간 안에 끝나야 한다");
        }

        [Test]
        public void Healer_HealsWoundedAlly()
        {
            var heal = data.Database.Get<SkillDef>("skill_heal");
            var tank = Unit("탱커", true, 400, 5);
            var healer = Unit("성직자", true, 200, 5, range: 5f, role: CombatRole.Healer, skill: heal);
            var sim = Simulator(new List<BattleUnit> { tank, healer }, new List<BattleUnit> { Unit("적", false, 100_000, 25) });

            for (var i = 0; i < 400 && !sim.IsFinished; i++)
            {
                sim.Step();
            }

            Assert.Greater(healer.HealingDone, 0);
        }

        [Test]
        public void Tank_TauntsNearbyEnemies()
        {
            var taunt = data.Database.Get<SkillDef>("skill_taunt");
            var tank = Unit("방패기사", true, 5000, 5, defense: 50, role: CombatRole.Tank, skill: taunt);
            var archer = Unit("궁수", true, 300, 5, range: 6f, role: CombatRole.Ranged);
            var enemies = Team(false, 3, 100_000, 10);
            var sim = Simulator(new List<BattleUnit> { tank, archer }, enemies);

            var taunted = 0;
            for (var i = 0; i < 300 && !sim.IsFinished; i++)
            {
                sim.Step();
                foreach (var e in sim.StepEvents)
                {
                    if (e.Type != BattleEventType.Taunt)
                    {
                        continue;
                    }

                    taunted++;
                    var enemy = sim.Units[e.Target];
                    Assert.AreSame(tank, enemy.TauntedBy);
                    Assert.AreSame(tank, UnitBrain.ChooseAttackTarget(enemy, sim.Allies), "도발당한 적은 방패기사를 노린다");
                }
            }

            Assert.Greater(taunted, 0);
        }

        [Test]
        public void HeroUnit_UsesJobCombatSettings()
        {
            var hero = new HeroFactory(data.Database, data.Balance, new SeededRandom(9)).Create(2, 0);
            hero.jobId = "job_archer";

            var unit = BattleUnitFactory.FromHero(hero, data.Database, data.Balance);
            var derived = StatCalculator.Calculate(hero, data.Balance);

            Assert.IsTrue(unit.IsHero);
            Assert.AreEqual(hero.id, unit.SourceId);
            Assert.AreEqual(derived.MaxHp, unit.MaxHp);
            Assert.AreEqual(derived.PhysicalAttack, unit.PhysicalAttack);
            Assert.AreEqual(6f, unit.AttackRange);
            Assert.AreEqual("skill_aimed_shot", unit.Skill.Id);
            Assert.AreEqual(BattleRow.Back, unit.Row);

            hero.jobId = JobDef.NoneId;
            var jobless = BattleUnitFactory.FromHero(hero, data.Database, data.Balance);
            Assert.AreEqual(data.Balance.DefaultMeleeRange, jobless.AttackRange);
            Assert.IsNull(jobless.Skill);
            Assert.AreEqual(BattleRow.Front, jobless.Row);
        }

        /// <summary>1차 직업 5종 영웅(레벨 1) vs 1단계 몬스터 5마리.</summary>
        private BattleSimulator RunMvpBattle(int seed)
        {
            var factory = new HeroFactory(data.Database, data.Balance, new SeededRandom(seed));
            var jobs = new[] { "job_shield_knight", "job_swordsman", "job_archer", "job_mage", "job_cleric" };
            var allies = new List<BattleUnit>();
            for (var i = 0; i < jobs.Length; i++)
            {
                HeroData hero = factory.Create(1 + i % 2, 0);
                hero.jobId = jobs[i];
                allies.Add(BattleUnitFactory.FromHero(hero, data.Database, data.Balance));
            }

            var monsterIds = new[] { "mon_ash_ghoul", "mon_ash_ghoul", "mon_ash_wolf", "mon_ash_wolf", "mon_ash_archer" };
            var enemies = new List<BattleUnit>();
            foreach (var id in monsterIds)
            {
                enemies.Add(BattleUnitFactory.FromMonster(data.Database.Get<MonsterDef>(id), data.Database));
            }

            var sim = Simulator(allies, enemies, seed);
            sim.RunToEnd();
            return sim;
        }
    }
}
