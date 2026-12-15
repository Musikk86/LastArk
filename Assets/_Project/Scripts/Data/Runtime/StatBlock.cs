using System;

namespace LastArk.Data.Runtime
{
    /// <summary>기본 능력치 7종 묶음 (정수). 영웅의 현재 능력치, 훈련 보너스 등에 사용한다.</summary>
    [Serializable]
    public sealed class StatBlock
    {
        public const int Count = 7;

        public int str;
        public int agi;
        public int vit;
        public int intel; // "int"는 C# 예약어라 intel로 쓴다.
        public int sen;
        public int wil;
        public int luk;

        public int this[StatType type]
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

        public int GetTotal()
        {
            return str + agi + vit + intel + sen + wil + luk;
        }
    }
}
