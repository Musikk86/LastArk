using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Systems.Combat;
using NUnit.Framework;

namespace LastArk.Tests
{
    /// <summary>
    /// 전투 계산이 매 틱 메모리를 새로 만들지 않는지 (ROADMAP Phase 3 완료 조건 "전투 중 GC 할당 스파이크 없음").
    /// 스킬 5종(강타·도발·조준 사격·화염구 범위·치유)과 구조 명령이 모두 쓰이는 전투를 길게 돌려 센다.
    /// </summary>
    public sealed class BattleAllocationTests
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

        private BattleUnit Unit(string name, bool hero, CombatRole role, float range, string skillId, int hp, int attack)
        {
            return new BattleUnit
            {
                Name = name, IsHero = hero, Role = role, Row = BattleUnitFactory.DefaultRow(role),
                MaxHp = hp, Hp = hp, PhysicalAttack = attack, MagicAttack = attack,
                PhysicalDefense = 5, MagicDefense = 5, AttackType = DamageType.Physical,
                AttackInterval = 1f, AttackRange = range, MoveSpeed = 3f, Accuracy = 10, Evasion = 5,
                CritChance = 0.1f,
                Skill = string.IsNullOrEmpty(skillId) ? null : data.Database.Get<SkillDef>(skillId)
            };
        }

        [Test]
        public void BattleStep_DoesNotAllocate()
        {
            var counter = new AllocationCounter();
            if (!counter.IsAvailable)
            {
                Assert.Ignore("이 환경에서는 할당 측정(Recorder)을 쓸 수 없습니다.");
            }

            // 영웅은 잘 버티고 적은 아주 튼튼해서 끝나지 않는 전투 (계속 공격·스킬·치유가 일어난다)
            var allies = new List<BattleUnit>
            {
                // 방패기사는 도발로 공격을 받아 HP 70% 아래로 내려가야 치유가 쓰인다
                Unit("방패기사", true, CombatRole.Tank, 1.2f, "skill_taunt", 2_000, 8),
                Unit("검사", true, CombatRole.Melee, 1.2f, "skill_power_strike", 30_000, 10),
                Unit("궁수", true, CombatRole.Ranged, 6f, "skill_aimed_shot", 20_000, 10),
                Unit("마법사", true, CombatRole.Caster, 5.5f, "skill_fireball", 20_000, 10),
                Unit("성직자", true, CombatRole.Healer, 5f, "skill_heal", 20_000, 10),
                Unit("약한 영웅", true, CombatRole.Melee, 1.2f, "", 40, 1)
            };
            var enemies = new List<BattleUnit>();
            for (var i = 0; i < 5; i++)
            {
                enemies.Add(Unit("몬스터" + i, false, i == 4 ? CombatRole.Ranged : CombatRole.Melee,
                    i == 4 ? 6f : 1.2f, "", 1_000_000, 10));
            }

            var battle = new BattleSimulator(allies, enemies, data.Balance, new SeededRandom(3), BattleRules.Dangerous);

            // 준비 운동: 처음 실행할 때 생기는 1회성 할당(코드 준비 등)은 세지 않는다
            for (var i = 0; i < 100; i++)
            {
                battle.Step();
            }

            // 구조 경로도 측정하려고 한 명을 쓰러뜨려 둔다
            var weak = allies[5];
            weak.Hp = 0;
            weak.State = UnitState.Downed;
            weak.DownedAtTime = battle.Time;

            const int steps = 500; // 50초
            var allocations = counter.Count(() =>
            {
                battle.TryRescue(weak);
                for (var i = 0; i < steps; i++)
                {
                    battle.Step();
                }
            });

            Assert.IsFalse(battle.IsFinished, "측정 중 전투가 끝나면 안 된다");
            Assert.AreEqual(UnitState.Rescued, weak.State, "구조가 실제로 일어났다");
            Assert.Greater(allies[4].HealingDone, 0, "치유가 실제로 쓰였다");
            Assert.AreEqual(0, allocations, $"전투 {steps}틱 동안 메모리 할당 {allocations}회");
        }

        [Test]
        public void AllocationCounter_DetectsAllocation()
        {
            // 측정 도구 자체가 제대로 세는지 확인 (0만 나오는 고장 난 도구가 아님을 보장)
            var counter = new AllocationCounter();
            if (!counter.IsAvailable)
            {
                Assert.Ignore("이 환경에서는 할당 측정(Recorder)을 쓸 수 없습니다.");
            }

            object keep = null;
            var allocations = counter.Count(() =>
            {
                for (var i = 0; i < 10; i++)
                {
                    keep = new int[16];
                }
            });

            Assert.IsNotNull(keep);
            Assert.GreaterOrEqual(allocations, 10);
        }
    }
}
