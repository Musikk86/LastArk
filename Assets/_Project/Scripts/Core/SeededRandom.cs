namespace LastArk.Core
{
    /// <summary>System.Random 기반 난수. 같은 시드를 주면 같은 결과가 나온다.</summary>
    public sealed class SeededRandom : IRandom
    {
        private readonly System.Random random;

        public int Seed { get; }

        public SeededRandom(int seed)
        {
            Seed = seed;
            random = new System.Random(seed);
        }

        /// <summary>시드를 현재 시각으로 정한다.</summary>
        public SeededRandom() : this(System.Environment.TickCount)
        {
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return random.Next(minInclusive, maxExclusive);
        }

        public float Value01()
        {
            return (float)random.NextDouble();
        }
    }
}
