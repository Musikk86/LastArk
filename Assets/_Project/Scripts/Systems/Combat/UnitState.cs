namespace LastArk.Systems.Combat
{
    public enum UnitState
    {
        Active,  // 싸우는 중
        Downed,  // 전투 불능 (영웅). 구조·사망 처리는 Phase 3 2단계
        Dead     // 처치됨 (몬스터)
    }
}
