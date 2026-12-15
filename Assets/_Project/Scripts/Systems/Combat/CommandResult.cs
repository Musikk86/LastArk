namespace LastArk.Systems.Combat
{
    /// <summary>전술 명령(구조 등) 결과.</summary>
    public enum CommandResult
    {
        Success,
        BattleOver,        // 이미 끝난 전투
        InvalidTarget,     // 쓰러진 아군 영웅이 아님
        AlreadyOrdered,    // 이미 누군가 구조하러 가는 중
        NotEnoughPoints,   // 지휘 포인트 부족
        NoRescuer          // 구조하러 갈 수 있는 아군이 없음
    }
}
