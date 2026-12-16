using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using UnityEngine;

namespace LastArk.Presentation.UI
{
    /// <summary>영웅 정보를 화면 글자로 바꾸는 도구 (한국어 표시 규칙을 한곳에 모은다).</summary>
    public static class HeroFormat
    {
        public static string Stars(int count)
        {
            return new string('★', Mathf.Max(0, count));
        }

        /// <summary>색이 입혀진 별 (TextMeshPro 서식 문자).</summary>
        public static string ColoredStars(int count)
        {
            return $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.StarColor(count))}>{Stars(count)}</color>";
        }

        public static string GenderLabel(Gender gender)
        {
            return gender == Gender.Male ? "남" : "여";
        }

        /// <summary>잠재력 표시: 공개 전에는 낮음/보통/높음, 공개 후에는 정확한 등급.</summary>
        public static string PotentialLabel(HeroData hero, BalanceConfig balance)
        {
            if (PotentialRules.IsRevealed(hero, balance))
            {
                return hero.potential.ToString();
            }

            switch (PotentialRules.GetBand(hero.potential, balance))
            {
                case PotentialBand.High: return "높음";
                case PotentialBand.Medium: return "보통";
                default: return "낮음";
            }
        }

        public static string StatName(StatType type)
        {
            switch (type)
            {
                case StatType.Str: return "근력";
                case StatType.Agi: return "민첩";
                case StatType.Vit: return "체력";
                case StatType.Int: return "지능";
                case StatType.Sen: return "감각";
                case StatType.Wil: return "정신";
                default: return "행운";
            }
        }

        /// <summary>무직 전투 방식 이름.</summary>
        public static string StyleName(FightStyle style)
        {
            switch (style)
            {
                case FightStyle.Ranged: return "원거리";
                case FightStyle.Magic: return "마법";
                case FightStyle.Heal: return "치유";
                default: return "근접";
            }
        }

        /// <summary>직업이 없거나 무직이면 true (전투 방식·적성을 보여 준다).</summary>
        public static bool IsNovice(GameDatabase database, HeroData hero)
        {
            database.TryGet<JobDef>(hero.jobId, out var job);
            return job == null || job.Tier == 0;
        }

        public static string NameOf<T>(GameDatabase database, string id) where T : DefinitionBase
        {
            if (string.IsNullOrEmpty(id))
            {
                return "-";
            }

            return database.TryGet<T>(id, out var definition) ? definition.DisplayName : id;
        }

        /// <summary>부상 표시: 부상 중이면 "중상 (2시간 15분 남음)", 아니면 빈 문자열.</summary>
        public static string InjuryLabel(HeroData hero, long nowUtc)
        {
            if (!hero.injury.IsInjured(nowUtc))
            {
                return string.Empty;
            }

            var kind = hero.injury.severity == InjurySeverity.Heavy ? "중상" : "경상";
            return $"{kind} ({Remaining(hero.injury.recoverAtUtc - nowUtc)} 남음)";
        }

        /// <summary>남은 시간을 "2시간 15분" / "15분" / "1분 미만"으로.</summary>
        public static string Remaining(long seconds)
        {
            var minutes = seconds / 60;
            if (minutes < 1)
            {
                return "1분 미만";
            }

            return minutes >= 60 ? $"{minutes / 60}시간 {minutes % 60}분" : $"{minutes}분";
        }

        public static string LocalDate(long utcSeconds)
        {
            return System.DateTimeOffset.FromUnixTimeSeconds(utcSeconds).ToLocalTime().ToString("yyyy-MM-dd HH:mm");
        }
    }
}
