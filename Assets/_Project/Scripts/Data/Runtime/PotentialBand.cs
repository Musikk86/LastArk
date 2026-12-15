namespace LastArk.Data.Runtime
{
    /// <summary>
    /// 잠재력 대략 표시 (2026-12-16 결정): 정확한 등급이 공개되기 전에는 이 3단계만 보여준다.
    /// 경계는 BalanceConfig에서 정한다.
    /// </summary>
    public enum PotentialBand
    {
        Low,     // 낮음
        Medium,  // 보통
        High     // 높음
    }
}
