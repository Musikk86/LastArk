namespace LastArk.Systems.Combat
{
    /// <summary>공격 한 번의 판정 결과.</summary>
    public readonly struct DamageResult
    {
        public readonly bool Hit;
        public readonly bool Critical;
        public readonly int Amount;

        public DamageResult(bool hit, bool critical, int amount)
        {
            Hit = hit;
            Critical = critical;
            Amount = amount;
        }

        public static DamageResult Miss => new DamageResult(false, false, 0);
    }
}
