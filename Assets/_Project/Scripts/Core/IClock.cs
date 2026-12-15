namespace LastArk.Core
{
    /// <summary>
    /// 현재 시각 공급자. 오프라인 보상 계산과 저장 시각 기록에 사용한다.
    /// 추후 서버 시간으로 교체할 수 있도록 인터페이스로 분리한다.
    /// </summary>
    public interface IClock
    {
        /// <summary>현재 UTC 시각 (Unix 초).</summary>
        long UtcNowSeconds { get; }
    }
}
