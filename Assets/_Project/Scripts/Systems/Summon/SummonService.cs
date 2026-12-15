using System;
using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;

namespace LastArk.Systems.Summon
{
    /// <summary>
    /// 영웅 소환: 보유 한도 확인 → 소환석 차감 → 등급 추첨 → HeroFactory로 생성 → 저장 데이터에 추가.
    /// 검사에 실패하면 아무것도 바꾸지 않는다 (소환석도 쓰지 않음).
    /// 저장 파일 기록은 호출하는 쪽(GameContext.SaveGame)이 한다.
    /// </summary>
    public sealed class SummonService
    {
        private readonly GameDatabase database;
        private readonly BalanceConfig balance;
        private readonly IRandom random;
        private readonly IClock clock;
        private readonly SaveData save;
        private readonly HeroFactory factory;

        /// <summary>소환에 성공하면 새 영웅 목록과 함께 알린다 (UI 갱신용).</summary>
        public event Action<IReadOnlyList<HeroData>> HeroesSummoned;

        public SummonService(GameDatabase database, BalanceConfig balance, IRandom random, IClock clock,
            SaveData save)
        {
            this.database = database;
            this.balance = balance;
            this.random = random;
            this.clock = clock;
            this.save = save;
            factory = new HeroFactory(database, balance, random);
        }

        public int HeroCap => balance.GetHeroCap(save.baseData.baseLevel);

        public int FreeSlots => Math.Max(0, HeroCap - save.heroes.Count);

        public long CostFor(int count) => (long)balance.SummonStoneCost * count;

        /// <summary>실제로 소환하지 않고 가능한지만 확인한다 (버튼 활성화 등).</summary>
        public SummonStatus Check(int count)
        {
            return Validate(count, out _, out _, out _);
        }

        public SummonResult Summon(int count)
        {
            var status = Validate(count, out var rates, out var required, out var available);
            if (status != SummonStatus.Success)
            {
                return SummonResult.Fail(status, required, available);
            }

            save.player.TrySpendResource(ResourceIds.SummonStone, CostFor(count));

            var now = clock.UtcNowSeconds;
            var heroes = new List<HeroData>(count);
            for (var i = 0; i < count; i++)
            {
                var star = WeightedRandom.PickIndex(random, rates.StarRates) + 1;
                var hero = factory.Create(star, now);
                heroes.Add(hero);
                save.heroes.Add(hero);
            }

            save.player.totalSummons += count;
            HeroesSummoned?.Invoke(heroes);
            return SummonResult.Success(heroes);
        }

        private SummonStatus Validate(int count, out SummonRateTable rates, out long required, out long available)
        {
            rates = null;
            required = 0;
            available = 0;

            if (count < 1)
            {
                return SummonStatus.InvalidCount;
            }

            if (!database.TryGet(balance.ActiveSummonTableId, out rates) || rates.StarRates == null ||
                rates.StarRates.Length == 0)
            {
                return SummonStatus.MissingRateTable;
            }

            if (count > FreeSlots)
            {
                required = count;
                available = FreeSlots;
                return SummonStatus.HeroCapReached;
            }

            var cost = CostFor(count);
            var stones = save.player.GetResource(ResourceIds.SummonStone);
            if (stones < cost)
            {
                required = cost;
                available = stones;
                return SummonStatus.NotEnoughStones;
            }

            return SummonStatus.Success;
        }
    }
}
