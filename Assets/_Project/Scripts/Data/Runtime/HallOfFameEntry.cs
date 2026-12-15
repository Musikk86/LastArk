using System;
using System.Collections.Generic;

namespace LastArk.Data.Runtime
{
    /// <summary>
    /// 명예의 전당 기록 한 건. 은퇴한 영웅을 은퇴 시점 그대로 보존한다 (C12).
    /// </summary>
    [Serializable]
    public sealed class HallOfFameEntry
    {
        /// <summary>은퇴 시점의 영웅 데이터.</summary>
        public HeroData hero;

        public long retiredAtUtc;

        /// <summary>전승(합성)으로 은퇴한 경우 계승자 id. 단순 은퇴는 빈 값. (Phase 6)</summary>
        public string successorHeroId;

        /// <summary>전승된 항목 요약. (Phase 6)</summary>
        public List<string> inheritedItems = new List<string>();
    }
}
