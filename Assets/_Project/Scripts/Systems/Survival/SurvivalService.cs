using System;
using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Combat;

namespace LastArk.Systems.Survival
{
    /// <summary>
    /// 전투가 끝난 뒤 영웅 상태를 저장 데이터에 반영한다.
    /// - 부상: HeroData.injury에 회복 시각 기록 (부상 중에는 출전 불가)
    /// - 영구 사망: 보유 목록에서 빼서 추모관(SaveData.memorial)에 보존. 부활 불가.
    /// 저장 파일 기록은 호출하는 쪽(GameContext.SaveGame)이 한다.
    /// </summary>
    public sealed class SurvivalService
    {
        private const long SecondsPerHour = 3600;

        private readonly BalanceConfig balance;
        private readonly IClock clock;
        private readonly SaveData save;

        /// <summary>영웅이 영구 사망해 추모관에 오르면 알린다 (UI 갱신, 나중에 관계·감정 변화용).</summary>
        public event Action<IReadOnlyList<MemorialEntry>> HeroesDied;

        /// <summary>지금 시각 (다른 서비스가 같은 시계를 쓰게 — 재능 발견 시각 기록 등).</summary>
        public long NowUtc => clock.UtcNowSeconds;

        public SurvivalService(BalanceConfig balance, IClock clock, SaveData save)
        {
            this.balance = balance;
            this.clock = clock;
            this.save = save;
        }

        /// <summary>살아 있고 부상 중이 아니면 출전할 수 있다.</summary>
        public bool CanDeploy(HeroData hero)
        {
            return hero.isAlive && !hero.injury.IsInjured(clock.UtcNowSeconds);
        }

        /// <summary>끝난 전투의 결과를 영웅 데이터에 반영한다. 진행 중인 전투면 예외.</summary>
        public SurvivalReport Apply(BattleSimulator battle, string stageId)
        {
            if (!battle.IsFinished)
            {
                throw new InvalidOperationException("끝나지 않은 전투는 처리할 수 없습니다.");
            }

            var now = clock.UtcNowSeconds;
            var report = new SurvivalReport { Outcome = battle.Outcome, Lethal = battle.Rules.Lethal };
            var partyIds = new List<string>();
            foreach (var unit in battle.Allies)
            {
                if (unit.IsHero)
                {
                    partyIds.Add(unit.SourceId);
                }
            }

            List<MemorialEntry> died = null;
            foreach (var unit in battle.Allies)
            {
                if (!unit.IsHero)
                {
                    continue;
                }

                var index = save.heroes.FindIndex(h => h.id == unit.SourceId);
                if (index < 0)
                {
                    continue; // 테스트용 유닛 등 저장 데이터에 없는 영웅
                }

                var hero = save.heroes[index];
                var fate = SurvivalRules.DecideFate(unit, battle.Outcome, battle.Rules.Lethal);
                var entry = new HeroFateEntry { HeroId = hero.id, Name = hero.name, Fate = fate };
                report.Fates.Add(entry);

                switch (fate)
                {
                    case HeroFate.LightInjury:
                        entry.RecoverAtUtc = Injure(hero, InjurySeverity.Light, balance.LightInjuryHours, now);
                        break;
                    case HeroFate.HeavyInjury:
                        entry.RecoverAtUtc = Injure(hero, InjurySeverity.Heavy, balance.HeavyInjuryHours, now);
                        break;
                    case HeroFate.Died:
                        save.heroes.RemoveAt(index);
                        var memorial = Bury(hero, stageId, now, partyIds);
                        if (died == null)
                        {
                            died = new List<MemorialEntry>();
                        }

                        died.Add(memorial);
                        break;
                }
            }

            if (died != null)
            {
                HeroesDied?.Invoke(died);
            }

            return report;
        }

        private static long Injure(HeroData hero, InjurySeverity severity, float hours, long now)
        {
            var recoverAt = now + (long)Math.Round(hours * SecondsPerHour);
            var injury = hero.injury;
            if (injury.IsInjured(now))
            {
                // 이미 다친 상태면 더 심한 쪽·더 늦은 회복 시각을 남긴다
                if (injury.severity > severity)
                {
                    severity = injury.severity;
                }

                recoverAt = Math.Max(recoverAt, injury.recoverAtUtc);
            }

            injury.severity = severity;
            injury.recoverAtUtc = recoverAt;
            return recoverAt;
        }

        private MemorialEntry Bury(HeroData hero, string stageId, long now, List<string> partyIds)
        {
            hero.isAlive = false;
            hero.deathAtUtc = now;
            hero.deathCause = "battle";
            hero.injury.severity = InjurySeverity.None;
            hero.injury.recoverAtUtc = 0;

            var entry = new MemorialEntry
            {
                hero = hero,
                stageId = stageId,
                diedAtUtc = now,
                partyMemberIds = new List<string>(partyIds)
            };
            entry.partyMemberIds.Remove(hero.id);
            save.memorial.Add(entry);
            return entry;
        }
    }
}
