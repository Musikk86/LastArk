using System;
using System.Collections.Generic;

namespace LastArk.Data.Runtime
{
    /// <summary>
    /// 추모관 기록 한 건. 영구 사망한 영웅을 사망 시점 그대로 보존한다 (부활 불가).
    /// </summary>
    [Serializable]
    public sealed class MemorialEntry
    {
        /// <summary>사망 시점의 영웅 데이터 (isAlive = false).</summary>
        public HeroData hero;

        /// <summary>사망한 단계 (StageDef id, Phase 3 3단계부터).</summary>
        public string stageId;

        public long diedAtUtc;

        /// <summary>함께 출전한 영웅 id (관계·감정 변화용, Phase 7).</summary>
        public List<string> partyMemberIds = new List<string>();

        /// <summary>추모 문구 (선택).</summary>
        public string epitaph;
    }
}
