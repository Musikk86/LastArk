using System.Collections.Generic;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Summon
{
    /// <summary>소환 요청 한 번의 결과.</summary>
    public sealed class SummonResult
    {
        private static readonly List<HeroData> NoHeroes = new List<HeroData>();

        public SummonStatus Status { get; }

        /// <summary>새로 소환된 영웅들 (실패 시 빈 목록).</summary>
        public IReadOnlyList<HeroData> Heroes { get; }

        /// <summary>필요한 소환석 / 남은 자리 등 실패 원인 설명용 숫자.</summary>
        public long Required { get; }
        public long Available { get; }

        public bool IsSuccess => Status == SummonStatus.Success;

        private SummonResult(SummonStatus status, IReadOnlyList<HeroData> heroes, long required, long available)
        {
            Status = status;
            Heroes = heroes;
            Required = required;
            Available = available;
        }

        public static SummonResult Success(List<HeroData> heroes)
        {
            return new SummonResult(SummonStatus.Success, heroes, 0, 0);
        }

        public static SummonResult Fail(SummonStatus status, long required = 0, long available = 0)
        {
            return new SummonResult(status, NoHeroes, required, available);
        }
    }
}
