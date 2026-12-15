using System;

namespace LastArk.Data.Runtime
{
    /// <summary>영웅의 부상 상태. 회복 시각이 지나면 자동으로 나은 것으로 본다.</summary>
    [Serializable]
    public sealed class InjuryState
    {
        public InjurySeverity severity;

        /// <summary>회복되는 시각 (UTC Unix 초).</summary>
        public long recoverAtUtc;

        public bool IsInjured(long nowUtc)
        {
            return severity != InjurySeverity.None && nowUtc < recoverAtUtc;
        }
    }
}
