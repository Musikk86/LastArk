using System;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 단순 은퇴 (C12): 영웅을 보유 목록에서 빼서 명예의 전당에 보존하고 승급석을 지급한다.
    /// 영웅 합성(전승)은 Phase 6에서 InheritanceService로 추가한다.
    /// 저장 파일 기록은 호출하는 쪽(GameContext.SaveGame)이 한다.
    /// </summary>
    public sealed class RetirementService
    {
        private readonly BalanceConfig balance;
        private readonly IClock clock;
        private readonly SaveData save;

        /// <summary>은퇴가 끝나면 명예의 전당 기록과 함께 알린다 (UI 갱신용).</summary>
        public event Action<HallOfFameEntry> HeroRetired;

        public RetirementService(BalanceConfig balance, IClock clock, SaveData save)
        {
            this.balance = balance;
            this.clock = clock;
            this.save = save;
        }

        /// <summary>은퇴 시 받을 승급석 개수 (확인 창 표시용).</summary>
        public int RewardFor(HeroData hero)
        {
            return hero.birthStar * balance.RetireAscensionStonesPerBirthStar;
        }

        public RetireStatus Retire(string heroId, out HallOfFameEntry entry)
        {
            entry = null;
            var index = save.heroes.FindIndex(h => h.id == heroId);
            if (index < 0)
            {
                return RetireStatus.HeroNotFound;
            }

            var hero = save.heroes[index];
            if (!hero.isAlive)
            {
                return RetireStatus.HeroDead;
            }

            save.heroes.RemoveAt(index);
            entry = new HallOfFameEntry { hero = hero, retiredAtUtc = clock.UtcNowSeconds };
            save.hallOfFame.Add(entry);
            save.player.AddResource(ResourceIds.AscensionStone, RewardFor(hero));

            HeroRetired?.Invoke(entry);
            return RetireStatus.Success;
        }
    }
}
