namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 영웅 한 명의 전투 한 번 기록 (재능 발견 조건 검사용). 전투 유닛(BattleUnit)에서 옮겨 담는다 —
    /// 재능 규칙이 전투 코드에 직접 기대지 않도록 분리했다.
    /// </summary>
    public struct BattleRecord
    {
        public int MeleeHits;      // 근접 공격 명중
        public int MagicActions;   // 마법 공격 명중 + 치유
        public int Evasions;
        public int Misses;
        public float LowestHpRatio;
        public bool WasDowned;
        public bool WasRescued;
        public int PartyRescues;   // 같은 파티에서 구조에 성공한 횟수
    }
}
