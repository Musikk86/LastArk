namespace LastArk.Systems.Survival
{
    /// <summary>전투가 끝난 뒤 영웅 한 명의 결과.</summary>
    public enum HeroFate
    {
        Unharmed,     // 무사
        LightInjury,  // 경상 (안전 전투에서 쓰러짐)
        HeavyInjury,  // 중상 (위험 전투에서 쓰러졌다가 살아남음)
        Died          // 영구 사망 (위험 전투만)
    }
}
