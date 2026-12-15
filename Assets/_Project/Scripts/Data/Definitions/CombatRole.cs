namespace LastArk.Data.Definitions
{
    /// <summary>전투 역할. 전투 AI의 기본 행동 패턴을 정한다 (Phase 3).</summary>
    public enum CombatRole
    {
        None,      // 무직
        Tank,      // 방패기사: 적의 공격을 끌어 받는다
        Melee,     // 검사: 근접 공격
        Ranged,    // 궁수: 원거리 물리 공격
        Caster,    // 마법사: 원거리 마법 공격
        Healer     // 성직자: 회복·지원
    }
}
