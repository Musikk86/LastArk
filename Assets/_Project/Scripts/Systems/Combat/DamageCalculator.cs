using System;
using LastArk.Core;
using LastArk.Data.Definitions;

namespace LastArk.Systems.Combat
{
    /// <summary>
    /// 명중·치명타·방어 계산 (순수 함수). 공식과 계수는 Docs/BALANCE.md, BalanceConfig.
    /// - 명중률 = 기본 90% + (명중 − 회피) × 0.5%  (60% ~ 99%)
    /// - 받는 피해 = 공격력 × 배율 × 100 / (100 + 방어력)  × 무작위 ±5%  × 치명타 1.5
    /// - 최소 피해 1
    /// </summary>
    public static class DamageCalculator
    {
        public static float HitChance(int accuracy, int evasion, BalanceConfig balance)
        {
            var chance = balance.HitChanceBase + (accuracy - evasion) * balance.HitChancePerPoint;
            return Math.Max(balance.HitChanceMin, Math.Min(balance.HitChanceMax, chance));
        }

        /// <summary>방어력으로 줄어든 피해 (무작위·치명타 적용 전).</summary>
        public static float Mitigate(float rawDamage, int defense, BalanceConfig balance)
        {
            var constant = balance.DefenseConstant;
            return rawDamage * constant / (constant + Math.Max(0, defense));
        }

        public static DamageResult Roll(IRandom random, float attack, float multiplier, int defense, int accuracy,
            int evasion, float critChance, BalanceConfig balance)
        {
            if (random.Value01() >= HitChance(accuracy, evasion, balance))
            {
                return DamageResult.Miss;
            }

            var damage = Mitigate(attack * multiplier, defense, balance);
            damage *= 1f + balance.DamageVariance * (random.Value01() * 2f - 1f);

            var critical = random.Value01() < critChance;
            if (critical)
            {
                damage *= balance.CritDamageMultiplier;
            }

            return new DamageResult(true, critical, Math.Max(1, (int)Math.Round(damage)));
        }

        public static int Heal(int magicAttack, float multiplier)
        {
            return Math.Max(1, (int)Math.Round(magicAttack * multiplier));
        }
    }
}
