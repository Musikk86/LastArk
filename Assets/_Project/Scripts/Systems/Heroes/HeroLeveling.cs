using System;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 경험치와 레벨업. 필요 경험치 = 기본 × 레벨^지수, 최대 레벨은 현재 등급(currentStar)으로 정해진다.
    /// hero.exp는 "지금 레벨에서 쌓인 경험치". 최대 레벨에 도달하면 남는 경험치는 버린다 (승급은 Phase 5).
    /// </summary>
    public static class HeroLeveling
    {
        public static int MaxLevel(HeroData hero, BalanceConfig balance)
        {
            var table = balance.MaxLevelByStar;
            if (table == null || table.Length == 0)
            {
                return 1;
            }

            var index = Math.Max(0, Math.Min(table.Length - 1, hero.currentStar - 1));
            return Math.Max(1, table[index]);
        }

        public static bool IsMaxLevel(HeroData hero, BalanceConfig balance)
        {
            return hero.level >= MaxLevel(hero, balance);
        }

        /// <summary>레벨 level에서 다음 레벨까지 필요한 경험치.</summary>
        public static long ExpToNext(int level, BalanceConfig balance)
        {
            return Math.Max(1L, (long)Math.Round(balance.ExpCurveBase * Math.Pow(Math.Max(1, level), balance.ExpCurveExponent)));
        }

        /// <summary>경험치를 더하고 오른 레벨 수를 돌려준다.</summary>
        public static int AddExp(HeroData hero, long amount, BalanceConfig balance)
        {
            if (amount <= 0)
            {
                return 0;
            }

            var maxLevel = MaxLevel(hero, balance);
            if (hero.level >= maxLevel)
            {
                hero.exp = 0;
                return 0;
            }

            var before = hero.level;
            hero.exp += amount;
            while (hero.level < maxLevel)
            {
                var need = ExpToNext(hero.level, balance);
                if (hero.exp < need)
                {
                    break;
                }

                hero.exp -= need;
                hero.level++;
            }

            if (hero.level >= maxLevel)
            {
                hero.exp = 0;
            }

            return hero.level - before;
        }
    }
}
