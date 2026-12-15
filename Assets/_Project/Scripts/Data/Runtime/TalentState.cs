using System;

namespace LastArk.Data.Runtime
{
    /// <summary>영웅이 가진 재능 하나와 발견 여부. 소환 시에는 모두 숨겨져 있다.</summary>
    [Serializable]
    public sealed class TalentState
    {
        public string talentId;
        public bool discovered;
        public long discoveredAtUtc;
    }
}
