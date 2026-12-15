namespace LastArk.Systems.Heroes
{
    /// <summary>기본 능력치에서 계산되는 전투용 능력치. 저장하지 않고 필요할 때 계산한다.</summary>
    public readonly struct DerivedStats
    {
        public readonly int MaxHp;
        public readonly int PhysicalAttack;
        public readonly int MagicAttack;
        public readonly int PhysicalDefense;
        public readonly int MagicDefense;

        /// <summary>공격 간격(초). 작을수록 빠르다.</summary>
        public readonly float AttackInterval;

        /// <summary>치명타 확률 (0~1).</summary>
        public readonly float CritChance;

        /// <summary>전투력: 영웅의 대략적인 강함을 한 숫자로 나타낸 값.</summary>
        public readonly int Power;

        public DerivedStats(int maxHp, int physicalAttack, int magicAttack, int physicalDefense, int magicDefense,
            float attackInterval, float critChance, int power)
        {
            MaxHp = maxHp;
            PhysicalAttack = physicalAttack;
            MagicAttack = magicAttack;
            PhysicalDefense = physicalDefense;
            MagicDefense = magicDefense;
            AttackInterval = attackInterval;
            CritChance = critChance;
            Power = power;
        }
    }
}
