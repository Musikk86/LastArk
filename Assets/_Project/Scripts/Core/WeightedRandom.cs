using System;
using System.Collections.Generic;

namespace LastArk.Core
{
    /// <summary>
    /// 비중(확률)에 따라 무작위로 고르는 도구.
    /// 예) 비중 [55, 33, 12] → 0번이 55%, 1번이 33%, 2번이 12% 확률로 뽑힌다.
    /// </summary>
    public static class WeightedRandom
    {
        /// <summary>비중 목록에서 인덱스 하나를 뽑는다. 모든 비중이 0이면 -1.</summary>
        public static int PickIndex(IRandom random, IReadOnlyList<float> weights)
        {
            var total = 0f;
            for (var i = 0; i < weights.Count; i++)
            {
                total += Math.Max(0f, weights[i]);
            }

            if (total <= 0f)
            {
                return -1;
            }

            var roll = random.Value01() * total;
            for (var i = 0; i < weights.Count; i++)
            {
                var weight = Math.Max(0f, weights[i]);
                if (roll < weight)
                {
                    return i;
                }

                roll -= weight;
            }

            // 부동소수점 오차로 끝까지 온 경우: 비중이 0보다 큰 마지막 항목
            for (var i = weights.Count - 1; i >= 0; i--)
            {
                if (weights[i] > 0f)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>목록에서 항목별 비중에 따라 하나를 뽑는다. 뽑을 수 없으면 default.</summary>
        public static T Pick<T>(IRandom random, IReadOnlyList<T> items, Func<T, float> weightOf)
        {
            var weights = new float[items.Count];
            for (var i = 0; i < items.Count; i++)
            {
                weights[i] = weightOf(items[i]);
            }

            var index = PickIndex(random, weights);
            return index < 0 ? default : items[index];
        }

        /// <summary>목록에서 같은 확률로 하나를 뽑는다. 빈 목록이면 default.</summary>
        public static T PickUniform<T>(IRandom random, IReadOnlyList<T> items)
        {
            return items.Count == 0 ? default : items[random.Range(0, items.Count)];
        }
    }
}
