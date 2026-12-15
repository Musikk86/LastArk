namespace LastArk.Data.Definitions
{
    /// <summary>스킬 대상 고르는 규칙.</summary>
    public enum SkillTarget
    {
        CurrentEnemy,       // 지금 공격 중인 적
        EnemyLowestHp,      // 사거리 안에서 HP가 가장 낮은 적
        AllyLowestHpRatio,  // HP 비율이 가장 낮은 아군 (회복 기준치 이하일 때만)
        Self                // 자신 (도발 등)
    }
}
