namespace LastArk.Data.Definitions
{
    /// <summary>스킬 효과 종류 (MVP).</summary>
    public enum SkillEffect
    {
        Damage, // 피해 (areaRadius > 0이면 대상 주변 범위 피해)
        Heal,   // 회복
        Taunt   // 도발: 주변 적이 일정 시간 시전자만 공격한다
    }
}
