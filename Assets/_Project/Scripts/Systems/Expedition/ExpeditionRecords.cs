using System.Collections.Generic;
using LastArk.Data.Definitions;
using LastArk.Systems.Combat;
using LastArk.Systems.Heroes;

namespace LastArk.Systems.Expedition
{
    /// <summary>전투 유닛의 기록을 재능 발견용 기록(BattleRecord)으로 옮긴다. 게임과 모의 전투 도구가 같이 쓴다.</summary>
    public static class ExpeditionRecords
    {
        public static BattleRecord Of(BattleUnit unit, IReadOnlyList<BattleUnit> allies, BalanceConfig balance)
        {
            var partyRescues = 0;
            for (var i = 0; i < allies.Count; i++)
            {
                if (allies[i].State == UnitState.Rescued)
                {
                    partyRescues++;
                }
            }

            var melee = unit.AttackRange <= balance.DefaultMeleeRange + 0.5f && unit.AttackType == DamageType.Physical;
            return new BattleRecord
            {
                MeleeHits = melee ? unit.HitsLanded : 0,
                MagicActions = (unit.AttackType == DamageType.Magic ? unit.HitsLanded : 0) + unit.HealsDone,
                Evasions = unit.Evasions,
                Misses = unit.Misses,
                LowestHpRatio = unit.LowestHpRatio,
                WasDowned = unit.WasDowned,
                WasRescued = unit.State == UnitState.Rescued,
                PartyRescues = partyRescues
            };
        }
    }
}
