using System;
using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using UnityEngine;

namespace LastArk.Systems.Combat
{
    /// <summary>
    /// 전투 진행 (화면과 분리된 순수 로직). Step() 한 번 = BalanceConfig.BattleTickSeconds(0.1초).
    /// - 전투 화면은 매 프레임 필요한 만큼 Step()을 부르고 Units의 위치·HP와 StepEvents를 그린다
    /// - 오프라인 계산·테스트는 RunToEnd()로 한 번에 끝까지 돌린다
    /// - 같은 유닛 구성 + 같은 시드의 IRandom이면 항상 같은 결과
    /// 전투 불능 → 구조 → 중상/사망 처리는 Phase 3 2단계(SurvivalService)에서 추가한다.
    /// </summary>
    public sealed class BattleSimulator
    {
        // 시작 위치: 아군은 왼쪽(x < 0), 적은 오른쪽(x > 0)
        private const float FrontRowX = 4f;
        private const float BackRowX = 7f;
        private const float SlotSpacingY = 2f;

        private readonly BalanceConfig balance;
        private readonly IRandom random;
        private readonly List<BattleUnit> units = new List<BattleUnit>();
        private readonly List<BattleUnit> allies = new List<BattleUnit>();
        private readonly List<BattleUnit> enemies = new List<BattleUnit>();
        private readonly List<BattleEvent> stepEvents = new List<BattleEvent>(64);

        public BattleSimulator(IReadOnlyList<BattleUnit> allyUnits, IReadOnlyList<BattleUnit> enemyUnits,
            BalanceConfig balance, IRandom random)
        {
            this.balance = balance;
            this.random = random;
            AddTeam(allyUnits, BattleTeam.Ally, allies);
            AddTeam(enemyUnits, BattleTeam.Enemy, enemies);
            CheckOutcome();
        }

        /// <summary>전투 시작 후 흐른 시간(초).</summary>
        public float Time { get; private set; }

        public BattleOutcome Outcome { get; private set; } = BattleOutcome.Ongoing;

        public bool IsFinished => Outcome != BattleOutcome.Ongoing;

        public IReadOnlyList<BattleUnit> Units => units;
        public IReadOnlyList<BattleUnit> Allies => allies;
        public IReadOnlyList<BattleUnit> Enemies => enemies;

        /// <summary>마지막 Step()에서 일어난 일. 다음 Step()이 시작되면 지워진다.</summary>
        public IReadOnlyList<BattleEvent> StepEvents => stepEvents;

        /// <summary>전투가 끝날 때까지 진행한다. 매 틱의 일을 모두 받으려면 onStep을 넘긴다.</summary>
        public BattleOutcome RunToEnd(Action<BattleSimulator> onStep = null)
        {
            while (!IsFinished)
            {
                Step();
                onStep?.Invoke(this);
            }

            return Outcome;
        }

        public void Step()
        {
            if (IsFinished)
            {
                return;
            }

            stepEvents.Clear();
            var dt = balance.BattleTickSeconds;
            Time += dt;

            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i];
                if (!unit.IsActive)
                {
                    continue;
                }

                unit.AttackCooldown -= dt;
                unit.SkillCooldown -= dt;
                if (unit.TauntRemaining > 0f)
                {
                    unit.TauntRemaining -= dt;
                    if (unit.TauntRemaining <= 0f)
                    {
                        unit.TauntedBy = null;
                    }
                }
            }

            // 아군·적을 번갈아 행동시켜 한쪽이 항상 먼저 움직이는 유리함을 줄인다
            var count = Math.Max(allies.Count, enemies.Count);
            for (var i = 0; i < count; i++)
            {
                if (i < allies.Count)
                {
                    Act(allies[i], allies, enemies, dt);
                }

                if (i < enemies.Count)
                {
                    Act(enemies[i], enemies, allies, dt);
                }

                if (CheckOutcome())
                {
                    return;
                }
            }

            CheckOutcome();
        }

        private void Act(BattleUnit unit, List<BattleUnit> friends, List<BattleUnit> foes, float dt)
        {
            if (!unit.IsActive)
            {
                return;
            }

            var action = UnitBrain.Think(unit, friends, foes, balance);
            switch (action.Type)
            {
                case BattleActionType.Move:
                    MoveToward(unit, action.Target, action.Range, dt);
                    break;
                case BattleActionType.Attack:
                    unit.AttackCooldown = unit.AttackInterval;
                    Strike(unit, action.Target, unit.AttackType, 1f);
                    break;
                case BattleActionType.Skill:
                    UseSkill(unit, action.Target, friends, foes);
                    break;
            }
        }

        private void UseSkill(BattleUnit caster, BattleUnit target, List<BattleUnit> friends, List<BattleUnit> foes)
        {
            var skill = caster.Skill;
            caster.SkillCooldown = skill.Cooldown;
            stepEvents.Add(new BattleEvent(Time, BattleEventType.Skill, caster.Index, target.Index));

            switch (skill.Effect)
            {
                case SkillEffect.Damage:
                    if (skill.AreaRadius > 0f)
                    {
                        // 범위 피해: 대상 주변의 적 모두 (대상 포함)
                        var center = target.Position;
                        var radiusSqr = skill.AreaRadius * skill.AreaRadius;
                        for (var i = 0; i < foes.Count; i++)
                        {
                            var foe = foes[i];
                            if (foe.IsActive && (foe.Position - center).sqrMagnitude <= radiusSqr)
                            {
                                Strike(caster, foe, skill.DamageType, skill.Power);
                            }
                        }
                    }
                    else
                    {
                        Strike(caster, target, skill.DamageType, skill.Power);
                    }

                    break;

                case SkillEffect.Heal:
                    var amount = Math.Min(DamageCalculator.Heal(caster.MagicAttack, skill.Power), target.MaxHp - target.Hp);
                    target.Hp += amount;
                    caster.HealingDone += amount;
                    stepEvents.Add(new BattleEvent(Time, BattleEventType.Heal, caster.Index, target.Index, amount));
                    break;

                case SkillEffect.Taunt:
                    for (var i = 0; i < foes.Count; i++)
                    {
                        var foe = foes[i];
                        if (foe.IsActive && UnitBrain.InRange(caster, foe, skill.AreaRadius))
                        {
                            foe.TauntedBy = caster;
                            foe.TauntRemaining = skill.Duration;
                            foe.Target = caster;
                            stepEvents.Add(new BattleEvent(Time, BattleEventType.Taunt, caster.Index, foe.Index));
                        }
                    }

                    break;
            }
        }

        private void Strike(BattleUnit attacker, BattleUnit defender, DamageType type, float multiplier)
        {
            var result = DamageCalculator.Roll(random, attacker.PowerFor(type), multiplier,
                defender.DefenseAgainst(type), attacker.Accuracy, defender.Evasion, attacker.CritChance, balance);

            if (!result.Hit)
            {
                stepEvents.Add(new BattleEvent(Time, BattleEventType.Miss, attacker.Index, defender.Index));
                return;
            }

            var dealt = Math.Min(result.Amount, defender.Hp);
            defender.Hp -= dealt;
            attacker.DamageDealt += dealt;
            defender.DamageTaken += dealt;
            stepEvents.Add(new BattleEvent(Time, BattleEventType.Hit, attacker.Index, defender.Index, result.Amount,
                result.Critical));

            if (defender.Hp > 0)
            {
                return;
            }

            attacker.Kills++;
            defender.Target = null;
            defender.TauntedBy = null;
            defender.DownedAtTime = Time;
            if (defender.IsHero)
            {
                defender.State = UnitState.Downed;
                stepEvents.Add(new BattleEvent(Time, BattleEventType.Downed, attacker.Index, defender.Index));
            }
            else
            {
                defender.State = UnitState.Dead;
                stepEvents.Add(new BattleEvent(Time, BattleEventType.Killed, attacker.Index, defender.Index));
            }
        }

        private static void MoveToward(BattleUnit unit, BattleUnit target, float keepDistance, float dt)
        {
            var offset = target.Position - unit.Position;
            var distance = offset.magnitude;
            var travel = distance - keepDistance * 0.9f; // 사거리 조금 안쪽까지 들어간다
            if (travel <= 0f || distance <= 0f)
            {
                return;
            }

            var step = Math.Min(travel, unit.MoveSpeed * dt);
            unit.Position += offset / distance * step;
        }

        /// <returns>전투가 끝났으면 true.</returns>
        private bool CheckOutcome()
        {
            if (IsFinished)
            {
                return true;
            }

            if (!AnyActive(enemies))
            {
                Outcome = BattleOutcome.Victory;
            }
            else if (!AnyActive(allies))
            {
                Outcome = BattleOutcome.Defeat;
            }
            else if (Time >= balance.BattleTimeLimitSeconds)
            {
                Outcome = BattleOutcome.Timeout;
            }

            return IsFinished;
        }

        private void AddTeam(IReadOnlyList<BattleUnit> source, BattleTeam team, List<BattleUnit> list)
        {
            var side = team == BattleTeam.Ally ? -1f : 1f;
            var frontCount = 0;
            var backCount = 0;
            foreach (var unit in source)
            {
                if (unit.Row == BattleRow.Front)
                {
                    frontCount++;
                }
                else
                {
                    backCount++;
                }
            }

            var frontSlot = 0;
            var backSlot = 0;
            foreach (var unit in source)
            {
                unit.Index = units.Count;
                unit.Team = team;
                unit.State = UnitState.Active;
                unit.AttackCooldown = 0f;
                unit.SkillCooldown = unit.Skill != null ? unit.Skill.Cooldown * balance.SkillInitialCooldownRatio : 0f;

                var isFront = unit.Row == BattleRow.Front;
                var slot = isFront ? frontSlot++ : backSlot++;
                var rowCount = isFront ? frontCount : backCount;
                var y = (slot - (rowCount - 1) * 0.5f) * SlotSpacingY;
                unit.Position = new Vector2(side * (isFront ? FrontRowX : BackRowX), y);

                units.Add(unit);
                list.Add(unit);
            }
        }

        private static bool AnyActive(List<BattleUnit> list)
        {
            for (var i = 0; i < list.Count; i++)
            {
                if (list[i].IsActive)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
