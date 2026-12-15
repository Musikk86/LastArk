namespace LastArk.Systems.Survival
{
    /// <summary>결과 화면에 보여줄 영웅 한 명의 전투 후 결과.</summary>
    public sealed class HeroFateEntry
    {
        public string HeroId;
        public string Name;
        public HeroFate Fate;

        /// <summary>부상이면 회복 시각 (UTC Unix 초), 아니면 0.</summary>
        public long RecoverAtUtc;
    }
}
