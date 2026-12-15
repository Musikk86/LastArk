using System.Collections.Generic;
using LastArk.Systems.Combat;

namespace LastArk.Systems.Survival
{
    /// <summary>전투 후 처리 결과 (결과 화면용).</summary>
    public sealed class SurvivalReport
    {
        public BattleOutcome Outcome;
        public bool Lethal;
        public readonly List<HeroFateEntry> Fates = new List<HeroFateEntry>();

        public int Count(HeroFate fate)
        {
            var count = 0;
            foreach (var entry in Fates)
            {
                if (entry.Fate == fate)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
