using System;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 능력치 계산. 공식의 계수는 BalanceConfig에 있다 (Docs/BALANCE.md).
    /// 장비·재능 효과는 이후 단계에서 여기에 더한다.
    /// </summary>
    public static class StatCalculator
    {
        /// <summary>현재 능력치 = 기본 + 성장률 × (레벨 - 1) + 훈련 보너스</summary>
        public static StatBlock GetCurrentStats(HeroData hero)
        {
            var result = new StatBlock();
            var levelsGained = Math.Max(0, hero.level - 1);
            foreach (var type in StatTypes.All)
            {
                var grown = (int)Math.Floor(hero.growthRates[type] * levelsGained);
                result[type] = hero.baseStats[type] + grown + hero.trainingBonus[type];
            }

            return result;
        }

        public static DerivedStats Calculate(HeroData hero, BalanceConfig balance)
        {
            var stats = GetCurrentStats(hero);

            var maxHp = (int)Math.Round(balance.HpBase + stats.vit * balance.HpPerVit + hero.level * balance.HpPerLevel);
            var physicalAttack = (int)Math.Round(stats.str * balance.PhysicalAttackPerStr);
            var magicAttack = (int)Math.Round(stats.intel * balance.MagicAttackPerInt);
            var physicalDefense = (int)Math.Round(stats.vit * balance.PhysicalDefensePerVit);
            var magicDefense = (int)Math.Round(stats.wil * balance.MagicDefensePerWil);
            var attackInterval = balance.BaseAttackInterval / (1f + stats.agi * balance.AttackSpeedPerAgi);
            var critChance = Math.Min(1f, balance.CritChanceBase + stats.luk * balance.CritChancePerLuk);

            var power = (int)Math.Round(
                maxHp * balance.PowerHpWeight
                + Math.Max(physicalAttack, magicAttack) * balance.PowerAttackWeight
                + (physicalDefense + magicDefense) * balance.PowerDefenseWeight);

            return new DerivedStats(maxHp, physicalAttack, magicAttack, physicalDefense, magicDefense,
                attackInterval, critChance, power);
        }
    }
}
