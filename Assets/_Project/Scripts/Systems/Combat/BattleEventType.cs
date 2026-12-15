namespace LastArk.Systems.Combat
{
    public enum BattleEventType
    {
        Hit,      // 피해를 줌 (Amount = 피해량, Critical = 치명타)
        Miss,     // 빗나감
        Skill,    // 스킬 사용 (Target = 스킬 대상)
        Heal,     // 회복 (Amount = 회복량)
        Taunt,    // 도발당함 (Source = 도발한 유닛, Target = 도발당한 유닛)
        Downed,   // 영웅 전투 불능
        Killed    // 몬스터 처치
    }
}
