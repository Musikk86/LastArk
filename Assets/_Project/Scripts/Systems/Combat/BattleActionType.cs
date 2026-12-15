namespace LastArk.Systems.Combat
{
    public enum BattleActionType
    {
        None,     // 대기 (공격 간격을 기다리는 중 등)
        Move,     // 대상에게 다가간다
        Attack,   // 기본 공격
        Skill     // 스킬 사용
    }
}
