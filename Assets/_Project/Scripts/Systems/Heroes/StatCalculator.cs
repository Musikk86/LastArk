using System;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 능력치 계산. 공식의 계수는 BalanceConfig에 있다 (Docs/BALANCE.md).
    /// database를 넘기면 재능 효과(대기만성·HP·공격력·치명타)를 더한다 — 발견 전 재능도 적용 (Phase 5 3단계).
    /// 장비 효과는 Phase 6에서 여기에 더한다.
    /// </summary>
    public static class StatCalculator
    {
        /// <summary>현재 능력치 = 기본 + 성장률 × (레벨 - 1) + 훈련 보너스. 대기만성은 시작 레벨부터 성장률 배율.</summary>
        public static StatBlock GetCurrentStats(HeroData hero, GameDatabase database = null)
        {
            TalentEffects.LateGrowth(hero, database, out var lateFrom, out var lateMultiplier);
            var result = new StatBlock();
            var levelsGained = Math.Max(0, hero.level - 1);

            // 대기만성: lateFrom 레벨에 도달한 뒤 오른 레벨만 배율 적용 (Lv lateFrom → lateFrom+1부터)
            var lateLevels = lateFrom > 0 ? Math.Max(0, hero.level - lateFrom) : 0;
            var normalLevels = levelsGained - lateLevels;
            foreach (var type in StatTypes.All)
            {
                var grown = (int)Math.Floor(hero.growthRates[type] * (normalLevels + lateLevels * lateMultiplier));
                result[type] = hero.baseStats[type] + grown + hero.trainingBonus[type];
            }

            return result;
        }

        public static DerivedStats Calculate(HeroData hero, BalanceConfig balance, GameDatabase database = null)
        {
            var stats = GetCurrentStats(hero, database);
            var talent = TalentEffects.Of(hero, database);

            var maxHp = (int)Math.Round((balance.HpBase + stats.vit * balance.HpPerVit + hero.level * balance.HpPerLevel)
                                        * (1f + talent.MaxHpRatio));
            var physicalAttack = (int)Math.Round(stats.str * balance.PhysicalAttackPerStr * (1f + talent.PhysicalAttackRatio));
            var magicAttack = (int)Math.Round(stats.intel * balance.MagicAttackPerInt * (1f + talent.MagicAttackRatio));
            var physicalDefense = (int)Math.Round(stats.vit * balance.PhysicalDefensePerVit);
            var magicDefense = (int)Math.Round(stats.wil * balance.MagicDefensePerWil);
            var attackInterval = balance.BaseAttackInterval / (1f + stats.agi * balance.AttackSpeedPerAgi);
            var critChance = Math.Max(0f, Math.Min(1f,
                balance.CritChanceBase + stats.luk * balance.CritChancePerLuk + talent.CritChanceBonus));

            var power = (int)Math.Round(
                maxHp * balance.PowerHpWeight
                + Math.Max(physicalAttack, magicAttack) * balance.PowerAttackWeight
                + (physicalDefense + magicDefense) * balance.PowerDefenseWeight);

            return new DerivedStats(maxHp, physicalAttack, magicAttack, physicalDefense, magicDefense,
                attackInterval, critChance, power);
        }
    }
}
