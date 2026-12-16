namespace LastArk.Systems.Heroes
{
    public enum AscensionStatus
    {
        Ok,
        HeroNotFound,
        NotMaxLevel,        // 현재 등급의 최대 레벨이 아님
        MaxStarReached,     // 이미 승급 가능한 최고 등급 (MVP 4성)
        NeedsJob,           // 이 등급부터는 1차 직업이 필요
        NotEnoughStones,
        NotEnoughGold
    }
}
