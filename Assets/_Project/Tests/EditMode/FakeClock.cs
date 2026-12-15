using LastArk.Core;

namespace LastArk.Tests
{
    /// <summary>테스트용 시계: 시각을 마음대로 정할 수 있다.</summary>
    public sealed class FakeClock : IClock
    {
        public long UtcNowSeconds { get; set; }

        public FakeClock(long now)
        {
            UtcNowSeconds = now;
        }
    }
}
