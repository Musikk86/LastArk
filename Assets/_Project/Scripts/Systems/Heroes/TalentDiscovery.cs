using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 재능 발견 (Phase 5 3단계, 2026-12-16 결정 "조건 + 확률").
    /// 전투가 끝난 뒤 영웅별 전투 기록(BattleRecord)으로 숨겨진 재능의 조건을 검사하고,
    /// 조건을 채운 재능마다 TalentDef.DiscoveryChance 확률로 발견한다. 이미 발견한 재능은 건너뛴다.
    /// </summary>
    public static class TalentDiscovery
    {
        /// <returns>이번에 새로 발견한 재능 id 목록.</returns>
        /// <param name="randomChance">조건을 못 채워도 드러날 확률 (BalanceConfig.TalentRandomDiscoveryChance, 우연한 발견)</param>
        public static List<string> Check(HeroData hero, BattleRecord record, GameDatabase database, IRandom random,
            long nowUtc, float randomChance = 0f)
        {
            var found = new List<string>();
            if (hero.talents == null)
            {
                return found;
            }

            foreach (var state in hero.talents)
            {
                if (state.discovered || !database.TryGet<TalentDef>(state.talentId, out var def))
                {
                    continue;
                }

                var chance = Meets(def, hero, record) ? def.DiscoveryChance : randomChance;
                if (chance <= 0f || random.Value01() >= chance)
                {
                    continue;
                }

                state.discovered = true;
                state.discoveredAtUtc = nowUtc;
                found.Add(def.Id);
            }

            return found;
        }

        public static bool Meets(TalentDef def, HeroData hero, BattleRecord record)
        {
            var threshold = def.TriggerThreshold;
            switch (def.DiscoveryTrigger)
            {
                case TalentTrigger.MeleeHits: return record.MeleeHits >= threshold;
                case TalentTrigger.MagicActions: return record.MagicActions >= threshold;
                case TalentTrigger.SurvivedLowHp: return !record.WasDowned && record.LowestHpRatio <= threshold;
                case TalentTrigger.Evasions: return record.Evasions >= threshold;
                case TalentTrigger.Misses: return record.Misses >= threshold;
                case TalentTrigger.WasRescued: return record.WasRescued;
                case TalentTrigger.PartyRescue: return record.PartyRescues >= threshold;
                case TalentTrigger.Downed: return record.WasDowned;
                case TalentTrigger.ReachedLevel: return hero.level >= threshold;
                default: return false;
            }
        }
    }
}
