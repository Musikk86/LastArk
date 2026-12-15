using System;

namespace LastArk.Data.Runtime
{
    /// <summary>레벨이 1 오를 때 각 능력치가 오르는 양 (소수). 잠재력이 높을수록 크다.</summary>
    [Serializable]
    public sealed class StatGrowth
    {
        public float str;
        public float agi;
        public float vit;
        public float intel;
        public float sen;
        public float wil;
        public float luk;

        public float this[StatType type]
        {
            get
            {
                switch (type)
                {
                    case StatType.Str: return str;
                    case StatType.Agi: return agi;
                    case StatType.Vit: return vit;
                    case StatType.Int: return intel;
                    case StatType.Sen: return sen;
                    case StatType.Wil: return wil;
                    case StatType.Luk: return luk;
                    default: throw new ArgumentOutOfRangeException(nameof(type));
                }
            }
            set
            {
                switch (type)
                {
                    case StatType.Str: str = value; break;
                    case StatType.Agi: agi = value; break;
                    case StatType.Vit: vit = value; break;
                    case StatType.Int: intel = value; break;
                    case StatType.Sen: sen = value; break;
                    case StatType.Wil: wil = value; break;
                    case StatType.Luk: luk = value; break;
                    default: throw new ArgumentOutOfRangeException(nameof(type));
                }
            }
        }
    }
}
