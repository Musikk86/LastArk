namespace LastArk.Systems.Combat
{
    public enum BattleOutcome
    {
        Ongoing,  // 진행 중
        Victory,  // 적 전멸
        Defeat,   // 아군 전원 전투 불능 (전멸)
        Timeout,  // 제한 시간 초과 (패배로 처리)
        Retreat   // 후퇴 명령
    }
}
