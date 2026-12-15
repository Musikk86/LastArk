namespace LastArk.Systems.Combat
{
    public enum UnitState
    {
        Active,   // 싸우는 중
        Downed,   // 전투 불능 (영웅). 구조 타이머가 흐르는 중
        Rescued,  // 구조되어 전장에서 빠짐 (영웅). 전투 후 부상
        Dead      // 처치된 몬스터, 또는 구조 시간을 넘겨 영구 사망한 영웅 (위험 전투)
    }
}
