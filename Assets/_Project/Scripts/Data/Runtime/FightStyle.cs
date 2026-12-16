namespace LastArk.Data.Runtime
{
    /// <summary>
    /// 무직 영웅의 전투 방식 (Phase 5, 2026-12-16 결정). 출정 화면에서 고른다.
    /// 직업이 있는 영웅은 직업이 전투 방식을 정하므로 이 값을 쓰지 않는다.
    /// 근접 외에는 "약한 흉내" — 공격력이 BalanceConfig.NoviceStylePowerRatio 배.
    /// </summary>
    public enum FightStyle
    {
        Melee,   // 근접: 주먹·막대기 → 검사·방패기사 적성
        Ranged,  // 원거리: 돌 던지기 → 궁수 적성
        Magic,   // 마법: 서툰 마력탄 → 마법사 적성
        Heal     // 치유: 서툰 응급 처치 → 성직자 적성
    }
}
