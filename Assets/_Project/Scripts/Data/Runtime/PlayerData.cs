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
