namespace LastArk.Systems.Summon
{
    /// <summary>소환 결과 상태.</summary>
    public enum SummonStatus
    {
        Success,
        InvalidCount,       // 소환 횟수가 1 미만
        NotEnoughStones,    // 소환석 부족
        HeroCapReached,     // 보유 한도 초과 → 은퇴로 자리를 만들어야 함
        MissingRateTable    // 소환 확률표 데이터 없음 (설정 오류)
    }
}
