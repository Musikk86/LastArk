namespace LastArk.Systems.Combat
{
    public enum BattleEventType
    {
        Hit,           // 피해를 줌 (Amount = 피해량, Critical = 치명타)
        Miss,          // 빗나감
        Skill,         // 스킬 사용 (Target = 스킬 대상)
        Heal,          // 회복 (Amount = 회복량)
        Taunt,         // 도발당함 (Source = 도발한 유닛, Target = 도발당한 유닛)
        Downed,        // 영웅 전투 불능 → 구조 타이머 시작
        Killed,        // 몬스터 처치
        RescueOrdered, // 구조 명령 (Source = 구조하러 가는 영웅, Target = 쓰러진 영웅)
        Rescued,       // 구조 완료 (Source = 구조한 영웅, Target = 구조된 영웅)
        Died,          // 영웅 영구 사망 (구조 시간 초과, 위험 전투만)
        Retreated,     // 후퇴 명령
        Enraged        // 보스 분노 페이즈 시작 (Source = 보스)
    }
}
