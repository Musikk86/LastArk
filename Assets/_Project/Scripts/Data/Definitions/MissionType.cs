namespace LastArk.Data.Definitions
{
    /// <summary>임무 유형 (GAME_DESIGN 14장). MVP는 2종, 나머지(방어·구출·호위·생존 등)는 이후.</summary>
    public enum MissionType
    {
        Annihilation, // 섬멸전: 적을 모두 쓰러뜨리면 승리
        BossHunt      // 보스 토벌전: 보스를 쓰러뜨리면 남은 적과 상관없이 승리
    }
}
