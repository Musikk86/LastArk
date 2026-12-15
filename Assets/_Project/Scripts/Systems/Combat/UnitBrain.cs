using System.Collections.Generic;
using LastArk.Data.Definitions;
using UnityEngine;

namespace LastArk.Systems.Combat
{
    /// <summary>
    /// 유닛 AI (영웅·몬스터 공용). 매 틱 다음 순서로 행동을 고른다.
    /// 1) 스킬이 준비됐고 쓸 대상이 있으면 → 사거리 안이면 스킬, 회복 스킬이면 다가간다
    /// 2) 공격 대상 선택: 도발당했으면 도발한 유닛 → 기존 대상 유지 → 가장 가까운 적
    /// 3) 사거리 안이면 기본 공격(간격이 차면), 밖이면 다가간다
    /// 성격에 따른 전투 성향 보정은 Phase 7(자율 행동)에서 추가한다.
    /// 전투 루프에서 매 틱 불리므로 새 객체를 만들지 않는다.
    /// </summary>
    public static class UnitBrain
    {
        private const float RangeTolerance = 0.05f;

        public static BattleAction Think(BattleUnit self, IReadOnlyList<BattleUnit> friends,
            IReadOnlyList<BattleUnit> foes, BalanceConfig balance)
        {
            // 1) 스킬
            var skill = self.Skill;
            if (skill != null && self.SkillCooldown <= 0f)
            {
                var skillTarget = FindSkillTarget(self, skill, friends, foes, balance);
                if (skillTarget != null)
                {
                    if (skill.Target == SkillTarget.Self || InRange(self, skillTarget, skill.Range))
                    {
                        return new BattleAction(BattleActionType.Skill, skillTarget);
                    }

                    if (skill.Effect == SkillEffect.Heal)
                    {
                        // 회복은 공격보다 우선: 다친 동료에게 다가간다
                        return new BattleAction(BattleActionType.Move, skillTarget, skill.Range);
                    }
                }
            }

            // 2) 공격 대상
            var target = ChooseAttackTarget(self, foes);
            self.Target = target;
            if (target == null)
            {
                return BattleAction.Idle;
            }

            // 3) 공격 또는 이동
            if (InRange(self, target, self.AttackRange))
            {
                return self.AttackCooldown <= 0f
                    ? new BattleAction(BattleActionType.Attack, target)
                    : BattleAction.Idle;
            }

            return new BattleAction(BattleActionType.Move, target, self.AttackRange);
        }

        public static BattleUnit ChooseAttackTarget(BattleUnit self, IReadOnlyList<BattleUnit> foes)
        {
            if (self.TauntedBy != null && self.TauntRemaining > 0f && self.TauntedBy.IsActive)
            {
                return self.TauntedBy;
            }

            if (self.Target != null && self.Target.IsActive && self.Target.Team != self.Team)
            {
                return self.Target;
            }

            return Nearest(self, foes);
        }

        public static bool InRange(BattleUnit a, BattleUnit b, float range)
        {
            return (a.Position - b.Position).sqrMagnitude <= (range + RangeTolerance) * (range + RangeTolerance);
        }

        private static BattleUnit FindSkillTarget(BattleUnit self, SkillDef skill, IReadOnlyList<BattleUnit> friends,
            IReadOnlyList<BattleUnit> foes, BalanceConfig balance)
        {
            switch (skill.Target)
            {
                case SkillTarget.CurrentEnemy:
                    return ChooseAttackTarget(self, foes);

                case SkillTarget.EnemyLowestHp:
                    return LowestHpInRange(self, foes, skill.Range);

                case SkillTarget.AllyLowestHpRatio:
                    return MostWoundedAlly(friends, balance.HealThreshold);

                case SkillTarget.Self:
                    // 도발 등: 주변에 적이 하나라도 있을 때만 쓴다
                    return skill.AreaRadius <= 0f || AnyInRadius(self, foes, skill.AreaRadius) ? self : null;

                default:
                    return null;
            }
        }

        private static BattleUnit Nearest(BattleUnit self, IReadOnlyList<BattleUnit> units)
        {
            BattleUnit best = null;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i];
                if (!unit.IsActive)
                {
                    continue;
                }

                var distance = (unit.Position - self.Position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = unit;
                }
            }

            return best;
        }

        private static BattleUnit LowestHpInRange(BattleUnit self, IReadOnlyList<BattleUnit> units, float range)
        {
            BattleUnit best = null;
            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i];
                if (unit.IsActive && InRange(self, unit, range) && (best == null || unit.Hp < best.Hp))
                {
                    best = unit;
                }
            }

            return best;
        }

        private static BattleUnit MostWoundedAlly(IReadOnlyList<BattleUnit> friends, float threshold)
        {
            BattleUnit best = null;
            for (var i = 0; i < friends.Count; i++)
            {
                var unit = friends[i];
                if (unit.IsActive && unit.HpRatio <= threshold && (best == null || unit.HpRatio < best.HpRatio))
                {
                    best = unit;
                }
            }

            return best;
        }

        private static bool AnyInRadius(BattleUnit self, IReadOnlyList<BattleUnit> units, float radius)
        {
            for (var i = 0; i < units.Count; i++)
            {
                if (units[i].IsActive && InRange(self, units[i], radius))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
