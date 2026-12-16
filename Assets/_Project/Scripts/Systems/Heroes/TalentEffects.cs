using System.Collections.Generic;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 영웅이 가진 재능의 효과 합계 (Phase 5 3단계). 2026-12-16 결정: 발견 여부와 관계없이 적용한다.
    /// 전투 루프 밖(전투 시작·결과 처리)에서만 부른다.
    /// </summary>
    public sealed class TalentEffects
    {
        public float MaxHpRatio;
        public float PhysicalAttackRatio;
        public float MagicAttackRatio;
        public float CritChanceBonus;
        public int EvasionBonus;
        public float LowHpAttackRatio;
        public float LowHpThreshold;
        public float RescueTimeBonus;
        public int CommandPointsBonus;

        public static readonly TalentEffects None = new TalentEffects();

        public static TalentEffects Of(HeroData hero, GameDatabase database)
        {
            if (database == null || hero.talents == null || hero.talents.Count == 0)
            {
                return None;
            }

            var sum = new TalentEffects();
            foreach (var def in Defs(hero, database))
            {
                sum.MaxHpRatio += def.MaxHpRatio;
                sum.PhysicalAttackRatio += def.PhysicalAttackRatio;
                sum.MagicAttackRatio += def.MagicAttackRatio;
                sum.CritChanceBonus += def.CritChanceBonus;
                sum.EvasionBonus += def.EvasionBonus;
                sum.RescueTimeBonus += def.RescueTimeBonus;
                sum.CommandPointsBonus += def.CommandPointsBonus;
                if (def.LowHpAttackRatio > sum.LowHpAttackRatio)
                {
                    sum.LowHpAttackRatio = def.LowHpAttackRatio;
                    sum.LowHpThreshold = def.LowHpThreshold;
                }
            }

            return sum;
        }

        /// <summary>이 직업의 적성 획득 배율 (1 = 보너스 없음).</summary>
        public static float AptitudeMultiplier(HeroData hero, string jobId, GameDatabase database)
        {
            var multiplier = 1f;
            foreach (var def in Defs(hero, database))
            {
                for (var i = 0; i < def.AptitudeJobIds.Count; i++)
                {
                    if (def.AptitudeJobIds[i] == jobId)
                    {
                        multiplier += def.AptitudeRatio;
                    }
                }
            }

            return multiplier;
        }

        /// <summary>대기만성: (적용 시작 레벨, 배율). 없으면 (0, 1).</summary>
        public static void LateGrowth(HeroData hero, GameDatabase database, out int fromLevel, out float multiplier)
        {
            fromLevel = 0;
            multiplier = 1f;
            foreach (var def in Defs(hero, database))
            {
                if (def.LateGrowthFromLevel > 0 && def.LateGrowthMultiplier > multiplier)
                {
                    fromLevel = def.LateGrowthFromLevel;
                    multiplier = def.LateGrowthMultiplier;
                }
            }
        }

        private static IEnumerable<TalentDef> Defs(HeroData hero, GameDatabase database)
        {
            if (database == null || hero.talents == null)
            {
                yield break;
            }

            foreach (var state in hero.talents)
            {
                if (database.TryGet<TalentDef>(state.talentId, out var def))
                {
                    yield return def;
                }
            }
        }
    }
}
