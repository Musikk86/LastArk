using System;
using System.Collections.Generic;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;

namespace LastArk.Systems.Heroes
{
    /// <summary>
    /// 직업 적성 (Phase 5, 2026-12-16 결정 "전투 경험 기반").
    /// 무직 영웅이 고른 전투 방식(FightStyle)으로 한 행동 횟수가 해당 직업의 적성 점수가 된다.
    /// 어떤 방식·행동이 어느 직업으로 가는지는 JobDef(aptitudeStyle·aptitudeMetric)에 있다.
    /// </summary>
    public static class JobAptitude
    {
        public static int Get(HeroData hero, string jobId)
        {
            return hero.jobAptitude != null && hero.jobAptitude.TryGetValue(jobId, out var value) ? value : 0;
        }

        public static bool IsEligible(HeroData hero, JobDef job)
        {
            return job.UsesAptitude && Get(hero, job.Id) >= job.AptitudeRequired;
        }

        /// <summary>
        /// 전투 한 번의 행동 횟수로 적성을 쌓는다. ratio = 결과에 따른 비율 (승리 1, 패배·시간 초과 일부, 후퇴 0).
        /// 직업 하나당 전투 한 번에 BalanceConfig.AptitudeMaxPerBattle까지.
        /// </summary>
        public static List<AptitudeGain> Award(HeroData hero, FightStyle style, int hitsLanded, int hitsReceived,
            int heals, float ratio, GameDatabase database, BalanceConfig balance)
        {
            var gains = new List<AptitudeGain>();
            if (ratio <= 0f)
            {
                return gains;
            }

            if (hero.jobAptitude == null)
            {
                hero.jobAptitude = new Dictionary<string, int>();
            }

            foreach (var job in database.GetAll<JobDef>())
            {
                if (!job.UsesAptitude || job.AptitudeStyle != style)
                {
                    continue;
                }

                var actions = Count(job.AptitudeMetric, hitsLanded, hitsReceived, heals);
                var points = (int)Math.Round(actions * job.AptitudePerAction * ratio);
                points = Math.Min(points, balance.AptitudeMaxPerBattle);

                // 재능 보너스 (검술의 천재·마력 친화)는 전투당 상한을 넘을 수 있다
                points = (int)Math.Round(points * TalentEffects.AptitudeMultiplier(hero, job.Id, database));
                if (points <= 0)
                {
                    continue;
                }

                var before = Get(hero, job.Id);
                var total = before + points;
                hero.jobAptitude[job.Id] = total;
                gains.Add(new AptitudeGain
                {
                    JobId = job.Id,
                    Points = points,
                    Total = total,
                    Required = job.AptitudeRequired,
                    BecameEligible = before < job.AptitudeRequired && total >= job.AptitudeRequired
                });
            }

            return gains;
        }

        private static int Count(AptitudeMetric metric, int hitsLanded, int hitsReceived, int heals)
        {
            switch (metric)
            {
                case AptitudeMetric.HitsLanded: return hitsLanded;
                case AptitudeMetric.HitsReceived: return hitsReceived;
                case AptitudeMetric.Heals: return heals;
                default: return 0;
            }
        }
    }
}
