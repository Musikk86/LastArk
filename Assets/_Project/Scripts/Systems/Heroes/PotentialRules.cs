using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 잠재력 공개 규칙 (2026-12-16 결정: 대략만 공개).
    /// - 공개 전: 낮음 / 보통 / 높음 (PotentialBand)
    /// - 공개 후: 정확한 등급 (F ~ SSS)
    /// - 공개 조건: 레벨 BalanceConfig.PotentialRevealLevel 이상, 또는 potentialRevealed가 켜짐
    /// </summary>
    public static class PotentialRules
    {
        public static bool IsRevealed(HeroData hero, BalanceConfig balance)
        {
            return hero.potentialRevealed || hero.level >= balance.PotentialRevealLevel;
        }

        public static PotentialBand GetBand(Potential potential, BalanceConfig balance)
        {
            if (potential >= balance.PotentialBandHighMin)
            {
                return PotentialBand.High;
            }

            return potential >= balance.PotentialBandMediumMin ? PotentialBand.Medium : PotentialBand.Low;
        }
    }
}
