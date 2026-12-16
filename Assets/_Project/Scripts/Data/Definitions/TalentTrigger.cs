namespace LastArk.Data.Definitions
{
    /// <summary>재능 발견 조건 (전투 한 번 기준, Phase 5 3단계). 조건을 채울 때마다 TalentDef.discoveryChance 확률로 발견.</summary>
    public enum TalentTrigger
    {
        None,            // 아직 발견 수단 없음
        MeleeHits,       // 근접 공격 명중 횟수 ≥ 기준
        MagicActions,    // 마법 공격 명중 + 치유 횟수 ≥ 기준
        SurvivedLowHp,   // HP 비율이 기준 이하로 떨어졌다가 쓰러지지 않고 전투를 마침
        Evasions,        // 적의 공격을 피한 횟수 ≥ 기준
        Misses,          // 자기 공격이 빗나간 횟수 ≥ 기준
        WasRescued,      // 쓰러졌다가 구조됨
        PartyRescue,     // 같은 파티에서 구조가 한 번 이상 성공
        Downed,          // 쓰러짐
        ReachedLevel     // 레벨 ≥ 기준
    }
}
