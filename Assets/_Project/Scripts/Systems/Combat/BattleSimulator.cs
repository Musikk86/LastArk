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
    /// - 전술 명령: TryRescue(구조), Retreat(후퇴). 영웅은 HP 0이면 전투 불능(Downed) → 구조 타이머.
    ///   위험 전투(Rules.Lethal)에서 타이머가 끝나면 Dead. 전투 후 부상·사망 반영은 SurvivalService.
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

        // Step() 사이에 내린 명령의 이벤트. 다음 Step()의 StepEvents에 넣어 화면이 놓치지 않게 한다.
        private readonly List<BattleEvent> commandEvents = new List<BattleEvent>(4);

        public BattleSimulator(IReadOnlyList<BattleUnit> allyUnits, IReadOnlyList<BattleUnit> enemyUnits,
            BalanceConfig balance, IRandom random, BattleRules rules = null)
        {
            this.balance = balance;
            this.random = random;
            Rules = rules ?? BattleRules.Safe;
            AddTeam(allyUnits, BattleTeam.Ally, allies);
            AddTeam(enemyUnits, BattleTeam.Enemy, enemies);

            // 시작 지휘 포인트 + 재능 "타고난 지휘관" (파티에 있는 만큼, 최대치까지)
            var bonus = 0;
            for (var i = 0; i < allies.Count; i++)
            {
                bonus += allies[i].CommandPointsBonus;
            }

            CommandPoints = Math.Min(balance.CommandPointsMax, balance.CommandPointsStart + bonus);
            CheckOutcome();
        }

        public BattleRules Rules { get; }

        /// <summary>지휘 포인트 (소수점은 회복 진행 중인 몫). 화면에는 내림한 정수로 보여준다.</summary>
        public float CommandPoints { get; private set; }

        /// <summary>쓰러진 영웅의 남은 구조 시간(초). 쓰러진 상태가 아니면 0.</summary>
        public float RescueTimeLeft(BattleUnit unit)
        {
            if (unit.State != UnitState.Downed)
            {
                return 0f;
            }

            return Math.Max(0f, RescueTimeOf(unit) - (Time - unit.DownedAtTime));
        }

        /// <summary>이 영웅의 구조 가능 시간 (기본 + 재능 "생존 본능").</summary>
        public float RescueTimeOf(BattleUnit unit)
        {
            return balance.RescueTimeSeconds + unit.RescueTimeBonus;
        }

        /// <summary>
        /// 구조 명령: 지휘 포인트를 써서 가장 가까운 아군 영웅을 쓰러진 영웅에게 보낸다.
        /// 도착하면 구조 완료(전장에서 빠짐). 가는 도중 구조자가 쓰러지면 명령은 취소된다(포인트 반환 없음).
        /// </summary>
        public CommandResult TryRescue(BattleUnit downed)
        {
            if (IsFinished)
            {
                return CommandResult.BattleOver;
            }

            if (downed == null || downed.Team != BattleTeam.Ally || !downed.IsHero || downed.State != UnitState.Downed)
            {
                return CommandResult.InvalidTarget;
            }

            if (downed.RescuedBy != null)
            {
                return CommandResult.AlreadyOrdered;
            }

            if (CommandPoints < balance.RescueCommandCost)
            {
                return CommandResult.NotEnoughPoints;
            }

            BattleUnit rescuer = null;
            var best = float.MaxValue;
            for (var i = 0; i < allies.Count; i++)
            {
                var ally = allies[i];
                if (!ally.IsActive || !ally.IsHero || ally.RescueTarget != null)
                {
                    continue;
                }

                var distance = (ally.Position - downed.Position).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    rescuer = ally;
                }
            }

            if (rescuer == null)
            {
                return CommandResult.NoRescuer;
            }

            CommandPoints -= balance.RescueCommandCost;
            rescuer.RescueTarget = downed;
            downed.RescuedBy = rescuer;
            commandEvents.Add(new BattleEvent(Time, BattleEventType.RescueOrdered, rescuer.Index, downed.Index));
            return CommandResult.Success;
        }

        /// <summary>후퇴 명령 (비용 없음). 서 있는 영웅은 무사, 쓰러진 채 남겨진 영웅은 위험 전투에서 사망 (SurvivalRules).</summary>
        public void Retreat()
        {
            if (IsFinished)
            {
                return;
            }

            Outcome = BattleOutcome.Retreat;
            stepEvents.Add(new BattleEvent(Time, BattleEventType.Retreated, -1, -1));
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
            stepEvents.AddRange(commandEvents);
            commandEvents.Clear();
            var dt = balance.BattleTickSeconds;
            Time += dt;
            CommandPoints = Math.Min(balance.CommandPointsMax, CommandPoints + dt / balance.CommandPointRegenSeconds);

            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i];
                if (unit.State == UnitState.Downed)
                {
                    UpdateDowned(unit);
                    continue;
                }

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

            // 구조 명령을 받은 영웅은 싸우지 않고 쓰러진 동료에게 달려간다
            if (unit.RescueTarget != null)
            {
                MoveToRescue(unit, dt);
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
                    if (amount > 0)
                    {
                        caster.HealsDone++;
                    }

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
            // 재능 "불굴": HP가 낮을 때 공격력 증가
            if (attacker.LowHpAttackRatio > 0f && attacker.HpRatio <= attacker.LowHpThreshold)
            {
                multiplier *= 1f + attacker.LowHpAttackRatio;
            }

            var result = DamageCalculator.Roll(random, attacker.PowerFor(type), multiplier,
                defender.DefenseAgainst(type), attacker.Accuracy, defender.Evasion, attacker.CritChance, balance);

            if (!result.Hit)
            {
                attacker.Misses++;
                defender.Evasions++;
                stepEvents.Add(new BattleEvent(Time, BattleEventType.Miss, attacker.Index, defender.Index));
                return;
            }

            var dealt = Math.Min(result.Amount, defender.Hp);
            defender.Hp -= dealt;
            attacker.DamageDealt += dealt;
            defender.DamageTaken += dealt;
            attacker.HitsLanded++;
            defender.HitsReceived++;
            stepEvents.Add(new BattleEvent(Time, BattleEventType.Hit, attacker.Index, defender.Index, result.Amount,
                result.Critical));

            if (defender.Hp > 0)
            {
                if (defender.HpRatio < defender.LowestHpRatio)
                {
                    defender.LowestHpRatio = defender.HpRatio;
                }

                if (defender.EnrageHpRatio > 0f && !defender.Enraged && defender.HpRatio <= defender.EnrageHpRatio)
                {
                    Enrage(defender);
                }

                return;
            }

            attacker.Kills++;
            defender.Target = null;
            defender.TauntedBy = null;
            defender.DownedAtTime = Time;
            if (defender.IsHero)
            {
                defender.State = UnitState.Downed;
                defender.WasDowned = true;
                CancelRescueOrder(defender); // 구조하러 가던 중 쓰러지면 명령 취소
                stepEvents.Add(new BattleEvent(Time, BattleEventType.Downed, attacker.Index, defender.Index));
            }
            else
            {
                defender.State = UnitState.Dead;
                stepEvents.Add(new BattleEvent(Time, BattleEventType.Killed, attacker.Index, defender.Index));
            }
        }

        /// <summary>보스 페이즈 전환: 공격력·공격 속도가 오르고, 정해져 있으면 스킬이 바뀐다 (바로 한 번 쓸 수 있게).</summary>
        private void Enrage(BattleUnit boss)
        {
            boss.Enraged = true;
            boss.PhysicalAttack = (int)Math.Round(boss.PhysicalAttack * boss.EnrageAttackMultiplier);
            boss.MagicAttack = (int)Math.Round(boss.MagicAttack * boss.EnrageAttackMultiplier);
            boss.AttackInterval *= boss.EnrageIntervalMultiplier;
            if (boss.EnrageSkill != null)
            {
                boss.Skill = boss.EnrageSkill;
                boss.SkillCooldown = 0f;
            }

            stepEvents.Add(new BattleEvent(Time, BattleEventType.Enraged, boss.Index, boss.Index));
        }

        /// <summary>쓰러진 영웅의 구조 시간 확인. 위험 전투에서 시간을 넘기면 영구 사망.</summary>
        private void UpdateDowned(BattleUnit unit)
        {
            if (!Rules.Lethal || Time - unit.DownedAtTime < RescueTimeOf(unit))
            {
                return;
            }

            unit.State = UnitState.Dead;
            if (unit.RescuedBy != null)
            {
                unit.RescuedBy.RescueTarget = null;
                unit.RescuedBy = null;
            }

            stepEvents.Add(new BattleEvent(Time, BattleEventType.Died, -1, unit.Index));
        }

        private void MoveToRescue(BattleUnit rescuer, float dt)
        {
            var target = rescuer.RescueTarget;
            if (target.State != UnitState.Downed)
            {
                // 이미 사망했거나 다른 이유로 구조할 수 없게 됨
                rescuer.RescueTarget = null;
                target.RescuedBy = null;
                return;
            }

            if ((target.Position - rescuer.Position).sqrMagnitude <= balance.RescueReachDistance * balance.RescueReachDistance)
            {
                target.State = UnitState.Rescued;
                target.RescuedBy = null;
                rescuer.RescueTarget = null;
                stepEvents.Add(new BattleEvent(Time, BattleEventType.Rescued, rescuer.Index, target.Index));
                return;
            }

            MoveToward(rescuer, target, 0f, dt);
        }

        private static void CancelRescueOrder(BattleUnit rescuer)
        {
            if (rescuer.RescueTarget != null)
            {
                rescuer.RescueTarget.RescuedBy = null;
                rescuer.RescueTarget = null;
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

            if (!AnyActive(enemies) || (Rules.WinOnBossDefeat && AllBossesDown()))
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
                unit.RescueTarget = null;
                unit.RescuedBy = null;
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

        /// <summary>적 중에 보스가 있고, 모두 쓰러졌는가 (보스가 없으면 false).</summary>
        private bool AllBossesDown()
        {
            var anyBoss = false;
            for (var i = 0; i < enemies.Count; i++)
            {
                if (!enemies[i].IsBoss)
                {
                    continue;
                }

                anyBoss = true;
                if (enemies[i].IsActive)
                {
                    return false;
                }
            }

            return anyBoss;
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
