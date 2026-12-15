namespace LastArk.Systems.Heroes
{
    /// <summary>은퇴 결과 상태.</summary>
    public enum RetireStatus
    {
        Success,
        HeroNotFound,   // 보유 목록에 없는 영웅
        HeroDead        // 사망한 영웅은 은퇴할 수 없다 (추모관 대상)
    }
}
