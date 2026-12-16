using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Systems.Combat;
using NUnit.Framework;

namespace LastArk.Tests
{
    /// <summary>Phase 4 2단계: 단계 10개 데이터, 보스 분노 페이즈, 보스 토벌전, 단계 배율.</summary>
    public sealed class BossAndStageDataTests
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

        private BattleUnit Hero(int attack, int hp = 100_000)
        {
            return new BattleUnit
            {
                Name = "영웅", IsHero = true, Role = CombatRole.Melee, Row = BattleRow.Front,
                MaxHp = hp, Hp = hp, PhysicalAttack = attack, AttackType = DamageType.Physical,
                PhysicalDefense = 5, MagicDefense = 5, AttackInterval = 1f, AttackRange = 1.2f, MoveSpeed = 3f,
                Accuracy = 100, Evasion = 0
            };
        }

        private BattleUnit MonsterUnit(string id, float hpMultiplier = 1f, float attackMultiplier = 1f)
        {
            return BattleUnitFactory.FromMonster(data.Database.Get<MonsterDef>(id), data.Database, hpMultiplier,
                attackMultiplier);
        }

        [Test]
        public void MvpData_HasTenStages_WithBossesAtFiveAndTen()
        {
            var stages = new List<StageDef>(data.Database.GetAll<StageDef>());
            stages.Sort((a, b) => a.StageNumber.CompareTo(b.StageNumber));
            Assert.AreEqual(10, stages.Count);

            for (var i = 0; i < stages.Count; i++)
            {
                var stage = stages[i];
                Assert.AreEqual(i + 1, stage.StageNumber, stage.Id);
                Assert.IsTrue(stage.Dangerous, stage.Id);
                Assert.AreEqual(5, stage.PartySize, stage.Id);
                Assert.Greater(stage.ExpReward, 0, stage.Id);

                var bosses = 0;
                foreach (var id in stage.MonsterIds)
                {
                    Assert.IsTrue(data.Database.TryGet<MonsterDef>(id, out var monster), $"{stage.Id}: {id}");
                    if (monster.IsBoss)
                    {
                        bosses++;
                    }
                }

                var bossStage = stage.StageNumber == 5 || stage.StageNumber == 10;
                Assert.AreEqual(bossStage ? 1 : 0, bosses, stage.Id);
                Assert.AreEqual(bossStage ? MissionType.BossHunt : MissionType.Annihilation, stage.MissionType, stage.Id);
                if (i > 0)
                {
                    Assert.Greater(stage.ExpReward, stages[i - 1].ExpReward, "뒤 단계일수록 경험치가 많다");
                }
            }
        }

        [Test]
        public void MvpData_AllMonsterSkillsExist()
        {
            var normal = 0;
            foreach (var monster in data.Database.GetAll<MonsterDef>())
            {
                if (!monster.IsBoss)
                {
                    normal++;
                }

                if (!string.IsNullOrEmpty(monster.SkillId))
                {
                    Assert.IsTrue(data.Database.TryGet<SkillDef>(monster.SkillId, out _), monster.SkillId);
                }

                if (!string.IsNullOrEmpty(monster.EnrageSkillId))
                {
                    Assert.IsTrue(data.Database.TryGet<SkillDef>(monster.EnrageSkillId, out _), monster.EnrageSkillId);
                }
            }

            Assert.That(normal, Is.InRange(4, 6), "ROADMAP: 일반 몬스터 4~6종");
        }

        [Test]
        public void StageMultiplier_AppliesToNormalMonsters_NotBosses()
        {
            var ghoul = data.Database.Get<MonsterDef>("mon_ash_ghoul");
            var unit = MonsterUnit("mon_ash_ghoul", 2f, 1.5f);
            Assert.AreEqual(ghoul.MaxHp * 2, unit.MaxHp);
            Assert.AreEqual((int)System.Math.Round(ghoul.Attack * 1.5f), unit.PhysicalAttack);

            var king = data.Database.Get<MonsterDef>("mon_boss_fallen_king");
            var boss = MonsterUnit("mon_boss_fallen_king", 2f, 1.5f);
            Assert.IsTrue(boss.IsBoss);
            Assert.AreEqual(king.MaxHp, boss.MaxHp);
            Assert.AreEqual(king.Attack, boss.PhysicalAttack);
        }

        [Test]
        public void Boss_EnragesOnceBelowHalfHp_AndSwitchesSkill()
        {
            var boss = MonsterUnit("mon_boss_fallen_king");
            var baseAttack = boss.PhysicalAttack;
            var baseInterval = boss.AttackInterval;
            Assert.AreEqual("skill_cleave", boss.Skill.Id);

            var battle = new BattleSimulator(new List<BattleUnit> { Hero(200) }, new List<BattleUnit> { boss },
                data.Balance, new SeededRandom(5));

            var enrageEvents = 0;
            var hpAtEnrage = 0f;
            battle.RunToEnd(b =>
            {
                foreach (var e in b.StepEvents)
                {
                    if (e.Type == BattleEventType.Enraged)
                    {
                        enrageEvents++;
                        hpAtEnrage = boss.HpRatio;
                    }
                }
            });

            Assert.AreEqual(BattleOutcome.Victory, battle.Outcome);
            Assert.AreEqual(1, enrageEvents, "분노는 한 번만");
            Assert.LessOrEqual(hpAtEnrage, 0.5f);
            Assert.IsTrue(boss.Enraged);
            Assert.AreEqual((int)System.Math.Round(baseAttack * 1.4f), boss.PhysicalAttack);
            Assert.AreEqual(baseInterval * 0.75f, boss.AttackInterval, 0.0001f);
            Assert.AreEqual("skill_kings_wrath", boss.Skill.Id);
        }

        [Test]
        public void BossHunt_WinsWhenBossFalls_EvenWithMinionsAlive()
        {
            var boss = MonsterUnit("mon_boss_captain");
            var minion = MonsterUnit("mon_ash_ghoul");
            var rules = new BattleRules { Lethal = false, WinOnBossDefeat = true };
            var battle = new BattleSimulator(new List<BattleUnit> { Hero(10) }, new List<BattleUnit> { boss, minion },
                data.Balance, new SeededRandom(1), rules);

            boss.Hp = 0;
            boss.State = UnitState.Dead;
            battle.Step();

            Assert.AreEqual(BattleOutcome.Victory, battle.Outcome);
            Assert.IsTrue(minion.IsActive, "졸개는 살아 있어도 승리");
        }

        [Test]
        public void Annihilation_BossDownIsNotEnough()
        {
            var boss = MonsterUnit("mon_boss_captain");
            var minion = MonsterUnit("mon_ash_ghoul");
            var battle = new BattleSimulator(new List<BattleUnit> { Hero(10) }, new List<BattleUnit> { boss, minion },
                data.Balance, new SeededRandom(1));

            boss.Hp = 0;
            boss.State = UnitState.Dead;
            battle.Step();

            Assert.AreEqual(BattleOutcome.Ongoing, battle.Outcome);
        }
    }
}
