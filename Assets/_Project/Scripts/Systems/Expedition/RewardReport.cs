using System.Collections.Generic;

namespace LastArk.Systems.Expedition
{
    /// <summary>출정 한 번에서 받은 보상 (결과 화면용).</summary>
    public sealed class RewardReport
    {
        public long Gold;
        public long SummonStones;

        /// <summary>반복 클리어에서 확률로 나온 소환석인가.</summary>
        public bool LuckySummonStone;

        public readonly List<HeroExpGain> Heroes = new List<HeroExpGain>();
    }
}
