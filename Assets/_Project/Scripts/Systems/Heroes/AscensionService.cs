using System;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 승급 (Phase 5 2단계): 현재 등급 최대 레벨 + 승급석·골드 → 등급 +1, 최대 레벨이 늘어난다.
    /// 비용은 태생과 무관하게 현재 등급 기준 (C4). 일정 등급부터는 1차 직업이 필요하다 (무직은 2성까지).
    /// 레벨은 그대로 두고 경험치만 0부터 다시 쌓는다. 저장은 호출하는 쪽에서.
    /// </summary>
    public sealed class AscensionService
    {
        private readonly GameDatabase database;
        private readonly BalanceConfig balance;
        private readonly SaveData save;

        /// <summary>승급하면 알린다 (화면 갱신용).</summary>
        public event Action<HeroData> HeroAscended;

        public AscensionService(GameDatabase database, BalanceConfig balance, SaveData save)
        {
            this.database = database;
            this.balance = balance;
            this.save = save;
        }

        public int StoneCost(HeroData hero)
        {
            return balance.AscensionStoneCost(hero.currentStar);
        }

        public int GoldCost(HeroData hero)
        {
            return balance.AscensionGoldCost(hero.currentStar);
        }

        public AscensionStatus Check(HeroData hero)
        {
            if (hero == null || !hero.isAlive)
            {
                return AscensionStatus.HeroNotFound;
            }

            if (hero.currentStar >= balance.AscensionMaxStar)
            {
                return AscensionStatus.MaxStarReached;
            }

            if (!HeroLeveling.IsMaxLevel(hero, balance))
            {
                return AscensionStatus.NotMaxLevel;
            }

            if (hero.currentStar >= balance.AscensionJobRequiredFromStar && !HasJob(hero))
            {
                return AscensionStatus.NeedsJob;
            }

            if (save.player.GetResource(ResourceIds.AscensionStone) < StoneCost(hero))
            {
                return AscensionStatus.NotEnoughStones;
            }

            if (save.player.GetResource(ResourceIds.Gold) < GoldCost(hero))
            {
                return AscensionStatus.NotEnoughGold;
            }

            return AscensionStatus.Ok;
        }

        public AscensionStatus Ascend(string heroId)
        {
            var hero = save.heroes.Find(h => h.id == heroId);
            var status = Check(hero);
            if (status != AscensionStatus.Ok)
            {
                return status;
            }

            // Check에서 둘 다 충분함을 확인했으므로 한쪽만 빠지는 일은 없다
            save.player.TrySpendResource(ResourceIds.AscensionStone, StoneCost(hero));
            save.player.TrySpendResource(ResourceIds.Gold, GoldCost(hero));
            hero.currentStar++;
            hero.exp = 0;
            HeroAscended?.Invoke(hero);
            return AscensionStatus.Ok;
        }

        private bool HasJob(HeroData hero)
        {
            return database.TryGet<JobDef>(hero.jobId, out var job) && job.Tier > 0;
        }
    }
}
