using System;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 1차 전직 (C2: 조건 + 플레이어 승인). 조건 = 그 직업의 적성 점수가 필요 점수 이상.
    /// 희망 직업이면 충성도가 오르고, 아니면 내려간다 (성격 충직함·반항적은 감소 폭이 다름).
    /// 전직 후에도 적성 점수는 기록으로 남긴다.
    /// </summary>
    public static class JobChangeService
    {
        public static JobChangeStatus Check(HeroData hero, string jobId, GameDatabase database)
        {
            if (!hero.isAlive || hero.injury.severity != InjurySeverity.None)
            {
                return JobChangeStatus.HeroUnavailable;
            }

            if (!database.TryGet<JobDef>(jobId, out var job) || !job.UsesAptitude)
            {
                return JobChangeStatus.InvalidJob;
            }

            database.TryGet<JobDef>(hero.jobId, out var current);
            if (current != null && current.Tier > 0)
            {
                return JobChangeStatus.AlreadyHasJob;
            }

            return JobAptitude.IsEligible(hero, job) ? JobChangeStatus.Ok : JobChangeStatus.NotEnoughAptitude;
        }

        /// <summary>전직 시 충성도 변화량 (미리 보기용).</summary>
        public static int LoyaltyChange(HeroData hero, string jobId, BalanceConfig balance)
        {
            if (hero.desiredJobIds.Contains(jobId))
            {
                return balance.DesiredJobChangeLoyalty;
            }

            if (hero.personalityIds.Contains(balance.RebelliousPersonalityId))
            {
                return balance.RebelliousUndesiredJobChangeLoyalty;
            }

            if (hero.personalityIds.Contains(balance.LoyalPersonalityId))
            {
                return balance.LoyalUndesiredJobChangeLoyalty;
            }

            return balance.UndesiredJobChangeLoyalty;
        }

        /// <summary>전직한다. 성공하면 충성도 변화량을 loyaltyChange로 돌려준다. 저장은 호출하는 쪽에서.</summary>
        public static JobChangeStatus Change(HeroData hero, string jobId, GameDatabase database, BalanceConfig balance,
            out int loyaltyChange)
        {
            loyaltyChange = 0;
            var status = Check(hero, jobId, database);
            if (status != JobChangeStatus.Ok)
            {
                return status;
            }

            loyaltyChange = LoyaltyChange(hero, jobId, balance);
            hero.condition.loyalty = Math.Max(0, Math.Min(100, hero.condition.loyalty + loyaltyChange));
            hero.jobId = jobId;
            return JobChangeStatus.Ok;
        }
    }
}
