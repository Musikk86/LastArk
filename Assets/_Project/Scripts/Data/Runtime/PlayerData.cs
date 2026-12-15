using System;
using System.Collections.Generic;

namespace LastArk.Data.Runtime
{
    /// <summary>플레이어(방주 관리자) 정보와 보유 자원.</summary>
    [Serializable]
    public sealed class PlayerData
    {
        public string name = "관리자";
        public long createdAtUtc;

        /// <summary>게임을 실행한 횟수. Phase 1 저장 테스트용.</summary>
        public int bootCount;

        /// <summary>자원 보유량. 키 예: "gold", "summon_stone", "ascension_stone"</summary>
        public Dictionary<string, long> resources = new Dictionary<string, long>();

        /// <summary>지금까지 소환한 영웅 수 (통계).</summary>
        public int totalSummons;

        /// <summary>자원이 충분하면 차감하고 true, 부족하면 아무것도 바꾸지 않고 false.</summary>
        public bool TrySpendResource(string resourceId, long amount)
        {
            if (amount < 0 || GetResource(resourceId) < amount)
            {
                return false;
            }

            resources[resourceId] = GetResource(resourceId) - amount;
            return true;
        }

        public long GetResource(string resourceId)
        {
            return resources.TryGetValue(resourceId, out var amount) ? amount : 0;
        }

        public void AddResource(string resourceId, long amount)
        {
            resources[resourceId] = GetResource(resourceId) + amount;
        }
    }
}
