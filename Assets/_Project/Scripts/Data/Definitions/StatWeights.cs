using System;
using LastArk.Data.Runtime;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 능력치 분배 비중. 예) 광부는 근력·체력 비중이 높다.
    /// 1.0이 보통, 클수록 그 능력치에 많이 배분된다.
    /// </summary>
    [Serializable]
    public sealed class StatWeights
    {
        [Min(0f)] public float str = 1f;
        [Min(0f)] public float agi = 1f;
        [Min(0f)] public float vit = 1f;
        [Min(0f)] public float intel = 1f;
        [Min(0f)] public float sen = 1f;
        [Min(0f)] public float wil = 1f;
        [Min(0f)] public float luk = 1f;

        public StatWeights()
        {
        }

        public StatWeights(float str, float agi, float vit, float intel, float sen, float wil, float luk)
        {
            this.str = str;
            this.agi = agi;
            this.vit = vit;
            this.intel = intel;
            this.sen = sen;
            this.wil = wil;
            this.luk = luk;
        }

        public float Get(StatType type)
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
    }
}
