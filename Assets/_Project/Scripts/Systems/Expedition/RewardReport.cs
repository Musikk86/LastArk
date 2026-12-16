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

        /// <summary>승급석 (보스 단계, Phase 5 2단계).</summary>
        public long AscensionStones;

        /// <summary>반복 클리어에서 확률로 나온 승급석인가.</summary>
        public bool LuckyAscensionStone;

        public readonly List<HeroExpGain> Heroes = new List<HeroExpGain>();
    }
}
