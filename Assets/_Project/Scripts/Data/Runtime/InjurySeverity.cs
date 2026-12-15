namespace LastArk.Data.Runtime
{
    /// <summary>부상 정도. 부상 중인 영웅은 전투에 나갈 수 없다.</summary>
    public enum InjurySeverity
    {
        None,
        Light,  // 경상: 안전 전투에서 쓰러짐
        Heavy   // 중상: 위험 전투에서 쓰러졌다가 살아남음
    }
}
