using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Systems.Combat;
using NUnit.Framework;

namespace LastArk.Tests
{
    /// <summary>전투 중 구조 타이머·구조 명령·지휘 포인트·후퇴.</summary>
    public sealed class RescueTests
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

        private static BattleUnit Hero(string name, int hp, int attack = 1)
        {
            return new BattleUnit
            {
                Name = name, IsHero = true, Role = CombatRole.Melee, Row = BattleRow.Front,
                MaxHp = hp, Hp = hp, PhysicalAttack = attack, MagicAttack = attack,
                AttackType = DamageType.Physical, AttackInterval = 1f, AttackRange = 1.2f,
                MoveSpeed = 3f, Accuracy = 10
            };
        }

        private static BattleUnit Monster(int hp, int attack)
        {
            return new BattleUnit
            {
                Name = "몬스터", IsHero = false, Role = CombatRole.Melee, Row = BattleRow.Front,
                MaxHp = hp, Hp = hp, PhysicalAttack = attack, MagicAttack = attack,
                AttackType = DamageType.Physical, AttackInterval = 1f, AttackRange = 1.2f,
                MoveSpeed = 3f, Accuracy = 10
            };
        }

        /// <summary>약한 영웅 1명 + 아주 튼튼한 영웅 1명 vs 공격 거의 없는 몬스터. 약한 영웅만 바로 쓰러뜨린다.</summary>
        private BattleSimulator SetupWithDowned(bool lethal, out BattleUnit downed, out BattleUnit tank)
        {
            downed = Hero("약한 영웅", 1);
            tank = Hero("튼튼한 영웅", 1_000_000);
            var sim = new BattleSimulator(new List<BattleUnit> { downed, tank },
                new List<BattleUnit> { Monster(1_000_000, 1) }, data.Balance, new SeededRandom(1),
                lethal ? BattleRules.Dangerous : BattleRules.Safe);

            // 테스트를 위해 직접 쓰러뜨린다 (실제 전투에서는 Strike가 이렇게 만든다)
            downed.Hp = 0;
            downed.State = UnitState.Downed;
            downed.DownedAtTime = sim.Time;
            return sim;
        }

        private static void StepSeconds(BattleSimulator sim, float seconds, BalanceConfig balance)
        {
            var steps = (int)System.Math.Round(seconds / balance.BattleTickSeconds);
            for (var i = 0; i < steps && !sim.IsFinished; i++)
            {
                sim.Step();
            }
        }

        [Test]
        public void Lethal_UnrescuedHero_DiesAfterRescueTime()
        {
            var sim = SetupWithDowned(true, out var downed, out _);

            StepSeconds(sim, data.Balance.RescueTimeSeconds - 1f, data.Balance);
            Assert.AreEqual(UnitState.Downed, downed.State, "구조 시간 안에는 아직 살아 있다");
            Assert.Greater(sim.RescueTimeLeft(downed), 0f);

            StepSeconds(sim, 1.5f, data.Balance);
            Assert.AreEqual(UnitState.Dead, downed.State);
            Assert.AreEqual(0f, sim.RescueTimeLeft(downed));
        }

        [Test]
        public void Safe_UnrescuedHero_NeverDies()
        {
            var sim = SetupWithDowned(false, out var downed, out _);

            StepSeconds(sim, data.Balance.RescueTimeSeconds * 3f, data.Balance);
            Assert.AreEqual(UnitState.Downed, downed.State);
        }

        [Test]
        public void RescueCommand_SendsNearestHero_AndRescues()
        {
            var sim = SetupWithDowned(true, out var downed, out var tank);
            var before = sim.CommandPoints;

            Assert.AreEqual(CommandResult.Success, sim.TryRescue(downed));
            Assert.AreEqual(before - data.Balance.RescueCommandCost, sim.CommandPoints, 0.0001f);
            Assert.AreSame(downed, tank.RescueTarget);
            Assert.AreEqual(CommandResult.AlreadyOrdered, sim.TryRescue(downed), "같은 영웅에게 두 번 명령할 수 없다");

            var ordered = false;
            var rescued = false;
            for (var i = 0; i < 100 && !rescued; i++)
            {
                sim.Step();
                foreach (var e in sim.StepEvents)
                {
                    ordered |= e.Type == BattleEventType.RescueOrdered;
                    rescued |= e.Type == BattleEventType.Rescued && e.Target == downed.Index;
                }
            }

            Assert.IsTrue(ordered, "명령 이벤트가 다음 Step의 StepEvents에 들어가야 한다");
            Assert.IsTrue(rescued);
            Assert.AreEqual(UnitState.Rescued, downed.State);
            Assert.IsNull(tank.RescueTarget, "구조를 마친 영웅은 다시 싸운다");
            Assert.IsTrue(tank.IsActive);

            StepSeconds(sim, data.Balance.RescueTimeSeconds * 2f, data.Balance);
            Assert.AreEqual(UnitState.Rescued, downed.State, "구조된 영웅은 시간이 지나도 죽지 않는다");
        }

        [Test]
        public void RescueCommand_RejectsInvalidRequests()
        {
            var sim = SetupWithDowned(true, out var downed, out var tank);

            Assert.AreEqual(CommandResult.InvalidTarget, sim.TryRescue(tank), "서 있는 영웅은 구조 대상이 아니다");
            Assert.AreEqual(CommandResult.InvalidTarget, sim.TryRescue(null));
            Assert.AreEqual(CommandResult.InvalidTarget, sim.TryRescue(sim.Enemies[0]));

            // 지휘 포인트를 다 쓰게 만든다
            var start = data.Balance.CommandPointsStart;
            var cost = data.Balance.RescueCommandCost;
            tank.RescueTarget = tank; // 구조자로 뽑히지 않게
            Assert.AreEqual(CommandResult.NoRescuer, sim.TryRescue(downed));
            tank.RescueTarget = null;

            for (var i = 0; i < start / cost; i++)
            {
                Assert.AreEqual(CommandResult.Success, sim.TryRescue(downed));
                downed.RescuedBy = null; // 같은 대상에게 다시 명령할 수 있게
                tank.RescueTarget = null;
            }

            Assert.AreEqual(CommandResult.NotEnoughPoints, sim.TryRescue(downed));
        }

        [Test]
        public void CommandPoints_RegenerateUpToMax()
        {
            var sim = SetupWithDowned(false, out _, out _);
            var b = data.Balance;

            StepSeconds(sim, b.CommandPointRegenSeconds, b);
            Assert.AreEqual(b.CommandPointsStart + 1, sim.CommandPoints, 0.05f);

            StepSeconds(sim, b.CommandPointRegenSeconds * (b.CommandPointsMax + 5), b);
            Assert.AreEqual(b.CommandPointsMax, sim.CommandPoints, 0.0001f);
        }

        [Test]
        public void Retreat_EndsBattleImmediately()
        {
            var sim = SetupWithDowned(true, out var downed, out _);
            sim.Retreat();

            Assert.AreEqual(BattleOutcome.Retreat, sim.Outcome);
            Assert.IsTrue(sim.IsFinished);
            Assert.AreEqual(BattleEventType.Retreated, sim.StepEvents[sim.StepEvents.Count - 1].Type);
            Assert.AreEqual(CommandResult.BattleOver, sim.TryRescue(downed));
        }

        [Test]
        public void RealBattle_HeroGoesDown_TimerStarts()
        {
            var weak = Hero("영웅", 30);
            var sim = new BattleSimulator(new List<BattleUnit> { weak },
                new List<BattleUnit> { Monster(1_000_000, 50) }, data.Balance, new SeededRandom(3),
                BattleRules.Dangerous);

            for (var i = 0; i < 600 && weak.State == UnitState.Active; i++)
            {
                sim.Step();
            }

            Assert.AreEqual(UnitState.Downed, weak.State);
            Assert.AreEqual(data.Balance.RescueTimeSeconds, sim.RescueTimeLeft(weak), 0.0001f);
        }
    }
}
