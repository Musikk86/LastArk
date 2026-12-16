namespace LastArk.Systems.Heroes
{
    /// <summary>전투 한 번으로 쌓인 직업 적성 (결과 화면 표시용).</summary>
    public sealed class AptitudeGain
    {
        public string JobId;
        public int Points;
        public int Total;
        public int Required;

        /// <summary>이번 전투로 처음 필요 점수에 도달했는가 ("전직 가능" 알림).</summary>
        public bool BecameEligible;
    }
}
