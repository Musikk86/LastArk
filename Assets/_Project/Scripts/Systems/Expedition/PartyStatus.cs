namespace LastArk.Systems.Expedition
{
    /// <summary>파티 편성 검사 결과.</summary>
    public enum PartyStatus
    {
        Ok,
        Empty,            // 아무도 고르지 않음
        TooMany,          // 단계의 출전 인원 초과
        Duplicate,        // 같은 영웅이 두 번
        HeroNotFound,     // 보유하지 않은 영웅
        HeroUnavailable,  // 부상 중 (또는 사망)
        StageInvalid,     // 단계 데이터 없음·몬스터 없음
        StageLocked       // 앞 단계를 아직 클리어하지 않음
    }
}
