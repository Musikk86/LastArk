namespace LastArk.Data.Definitions
{
    /// <summary>직업 적성을 쌓는 전투 행동 (횟수 기준 — 피해량은 단계가 오를수록 커져서 쓰지 않는다).</summary>
    public enum AptitudeMetric
    {
        None,
        HitsLanded,    // 공격(기본 공격·스킬)을 맞힌 횟수
        HitsReceived,  // 공격을 받은 횟수
        Heals          // 동료를 치유한 횟수
    }
}
