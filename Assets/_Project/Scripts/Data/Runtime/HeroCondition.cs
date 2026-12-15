using System;

namespace LastArk.Data.Runtime
{
    /// <summary>영웅 상태 지표 3종 (C9). 모두 0~100.</summary>
    [Serializable]
    public sealed class HeroCondition
    {
        /// <summary>피로도 (단기·몸): 전투·훈련으로 증가, 수면·휴식으로 회복.</summary>
        public int fatigue;

        /// <summary>스트레스 (중기·마음): 위험 던전·부상·동료 사망으로 증가.</summary>
        public int stress;

        /// <summary>충성도 (장기·관계): 명령 수행률·반항 확률에 영향.</summary>
        public int loyalty;
    }
}
