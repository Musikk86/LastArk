namespace LastArk.Core
{
    /// <summary>기기(PC/휴대폰)의 시계를 사용한다.</summary>
    public sealed class SystemClock : IClock
    {
        public long UtcNowSeconds => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }
}
