using System.Collections.Generic;
using System.Text;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// 영웅 상세 창: 기본 정보, 능력치·전투 능력, 성격·재능·상태, 은퇴 버튼.
    /// 재능은 발견된 것만 보여준다 (숨겨진 재능의 개수도 알려주지 않는다).
    /// 명예의 전당에서 열면 읽기 전용 (은퇴 버튼 대신 안내 문구).
    /// </summary>
    public sealed class HeroDetailView : MonoBehaviour
    {
        private ArkUiRoot root;
        private TextMeshProUGUI header;
        private TextMeshProUGUI subHeader;
        private TextMeshProUGUI infoColumn;
        private TextMeshProUGUI statColumn;
        private TextMeshProUGUI traitColumn;
        private TextMeshProUGUI readOnlyText;
        private Button retireButton;
        private RectTransform jobChangeArea;
        private Button ascendButton;
        private TextMeshProUGUI ascendLabel;
        private HeroData hero;

        public void Build(ArkUiRoot arkRoot)
        {
            root = arkRoot;
            var ui = root.Ui;
            gameObject.AddComponent<Image>().color = UiTheme.Panel; // 뒤 화면 클릭을 막는다

            header = ui.Text("Header", transform, "", UiTheme.FontTitle, UiTheme.Text);
            UiFactory.Place(header.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(30f, -80f), new Vector2(-260f, -20f));

            subHeader = ui.Text("SubHeader", transform, "", UiTheme.FontSmall, UiTheme.TextDim);
            UiFactory.Place(subHeader.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(30f, -124f), new Vector2(-260f, -80f));

            var close = ui.Button("Close", transform, "닫기", UiTheme.FontBody, Hide);
            UiFactory.PlaceTopRight((RectTransform)close.transform, 24f, 24f, 200f, 64f);

            infoColumn = CreateColumn(ui, "Info", 0f, 0.31f);
            statColumn = CreateColumn(ui, "Stats", 0.33f, 0.64f);
            traitColumn = CreateColumn(ui, "Traits", 0.66f, 1f);

            retireButton = ui.Button("Retire", transform, "은퇴", UiTheme.FontBody, AskRetire, UiTheme.Danger);
            UiFactory.PlaceBottomRight((RectTransform)retireButton.transform, 30f, 24f, 300f, 70f);

            ascendButton = ui.Button("Ascend", transform, "승급", UiTheme.FontSmall, AskAscend, UiTheme.ButtonSelected);
            UiFactory.PlaceBottomRight((RectTransform)ascendButton.transform, 346f, 24f, 330f, 70f);
            ascendLabel = ascendButton.GetComponentInChildren<TextMeshProUGUI>();

            // 전직 버튼 자리 (아래쪽 왼쪽, 전직 가능한 직업이 있을 때만 버튼이 생긴다)
            jobChangeArea = UiFactory.CreateRect("JobChangeArea", transform);
            jobChangeArea.anchorMin = jobChangeArea.anchorMax = jobChangeArea.pivot = Vector2.zero;
            jobChangeArea.anchoredPosition = new Vector2(30f, 24f);
            jobChangeArea.sizeDelta = new Vector2(1300f, 70f);

            readOnlyText = ui.Text("ReadOnly", transform, "", UiTheme.FontBody, UiTheme.Accent, TextAlignmentOptions.MidlineRight);
            UiFactory.PlaceBottomRight(readOnlyText.rectTransform, 30f, 24f, 900f, 70f);

            gameObject.SetActive(false);
        }

        public void Show(HeroData target, string readOnlyNote)
        {
            hero = target;
            var readOnly = !string.IsNullOrEmpty(readOnlyNote);
            retireButton.gameObject.SetActive(!readOnly);
            readOnlyText.gameObject.SetActive(readOnly);
            readOnlyText.text = readOnlyNote ?? "";

            Fill();
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            hero = null;
            gameObject.SetActive(false);
        }

        private void Fill()
        {
            var context = root.Context;
            var db = context.Database;
            var balance = context.Balance;

            header.text = $"{HeroFormat.ColoredStars(hero.currentStar)}  <b>{hero.name}</b>";
            subHeader.text =
                $"{HeroFormat.GenderLabel(hero.gender)} · {hero.age}세 · {HeroFormat.NameOf<NameTableDef>(db, hero.originWorldId)} {hero.originCountry} 출신" +
                $" · 소환일 {HeroFormat.LocalDate(hero.summonedAtUtc)}";

            // 1열: 기본 정보
            var info = new StringBuilder();
            AppendTitle(info, "기본 정보");
            info.AppendLine($"직업  {HeroFormat.NameOf<JobDef>(db, hero.jobId)}");
            if (HeroFormat.IsNovice(db, hero))
            {
                info.AppendLine($"전투 방식  {HeroFormat.StyleName(hero.fightStyle)}  {Dim("<size=22>(출정 화면에서 변경)</size>")}");
            }

            info.AppendLine($"이전 직업  {HeroFormat.NameOf<OriginDef>(db, hero.originId)}");
            info.AppendLine($"태생  {HeroFormat.ColoredStars(hero.birthStar)}");
            var maxLevel = HeroLeveling.MaxLevel(hero, balance);
            info.AppendLine(HeroLeveling.IsMaxLevel(hero, balance)
                ? $"레벨  {hero.level} / {maxLevel}  <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>(최대)</color>"
                : $"레벨  {hero.level} / {maxLevel}  <size=22>경험치 {hero.exp} / {HeroLeveling.ExpToNext(hero.level, balance)}</size>");
            info.AppendLine($"승급  {AscensionText(hero)}");
            info.AppendLine();
            AppendTitle(info, "잠재력");
            if (PotentialRules.IsRevealed(hero, balance))
            {
                info.AppendLine($"<size=36><b>{hero.potential}</b></size>");
            }
            else
            {
                info.AppendLine($"<size=36><b>{HeroFormat.PotentialLabel(hero, balance)}</b></size>");
                info.AppendLine($"{Dim($"레벨 {balance.PotentialRevealLevel}이 되면 정확한 등급이 드러납니다.")}");
            }

            info.AppendLine();
            AppendTitle(info, "희망 직업");
            info.AppendLine(JoinNames<JobDef>(db, hero.desiredJobIds, "없음"));
            infoColumn.text = info.ToString();

            // 2열: 능력치
            var current = StatCalculator.GetCurrentStats(hero, db);
            var derived = StatCalculator.Calculate(hero, balance, db); // 숨겨진 재능 효과도 수치에는 보인다
            var stats = new StringBuilder();
            AppendTitle(stats, "능력치");
            foreach (var type in StatTypes.All)
            {
                stats.AppendLine($"{HeroFormat.StatName(type)}<pos=30%><b>{current[type]}</b><pos=50%>{Dim($"성장 +{hero.growthRates[type]:0.00}/Lv")}");
            }

            stats.AppendLine();
            AppendTitle(stats, "전투 능력");
            stats.AppendLine($"최대 HP<pos=50%>{derived.MaxHp}");
            stats.AppendLine($"물리 공격력<pos=50%>{derived.PhysicalAttack}");
            stats.AppendLine($"마법 공격력<pos=50%>{derived.MagicAttack}");
            stats.AppendLine($"물리 방어력<pos=50%>{derived.PhysicalDefense}");
            stats.AppendLine($"마법 방어력<pos=50%>{derived.MagicDefense}");
            stats.AppendLine($"공격 간격<pos=50%>{derived.AttackInterval:0.00}초");
            stats.AppendLine($"치명타 확률<pos=50%>{derived.CritChance * 100f:0.#}%");
            stats.AppendLine($"<b>전투력<pos=50%>{derived.Power}</b>");
            statColumn.text = stats.ToString();

            // 3열: 성격·재능·상태
            var traits = new StringBuilder();
            AppendTitle(traits, "성격");
            foreach (var id in hero.personalityIds)
            {
                if (db.TryGet<PersonalityDef>(id, out var personality))
                {
                    traits.AppendLine($"<b>{personality.DisplayName}</b>  {Dim(personality.Description)}");
                }
            }

            traits.AppendLine();
            AppendTitle(traits, "재능");
            var anyDiscovered = false;
            foreach (var talent in hero.talents)
            {
                if (!talent.discovered || !db.TryGet<TalentDef>(talent.talentId, out var def))
                {
                    continue;
                }

                anyDiscovered = true;
                var color = def.IsPositive ? UiTheme.Accent : UiTheme.Danger;
                traits.AppendLine($"<color=#{ColorUtility.ToHtmlStringRGB(color)}><b>{def.DisplayName}</b></color>  {Dim(def.Description)}");
            }

            if (!anyDiscovered)
            {
                traits.AppendLine(Dim("아직 발견된 재능이 없습니다.\n재능은 훈련과 전투 속에서 드러납니다."));
            }

            // 직업 적성: 무직일 때만 (전직 후에는 기록으로만 남는다)
            if (HeroFormat.IsNovice(db, hero))
            {
                traits.AppendLine();
                AppendTitle(traits, "직업 적성 <size=22>(전투 경험)</size>");
                foreach (var job in AptitudeJobs(db))
                {
                    var points = JobAptitude.Get(hero, job.Id);
                    var line = $"{job.DisplayName}<pos=30%>{points} / {job.AptitudeRequired}<pos=55%>" +
                               Dim($"<size=22>{HeroFormat.StyleName(job.AptitudeStyle)} · {MetricName(job.AptitudeMetric)}</size>");
                    traits.AppendLine(points >= job.AptitudeRequired
                        ? $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}><b>{line}</b></color>"
                        : line);
                }
            }

            traits.AppendLine();
            AppendTitle(traits, "상태");
            // 두 줄로 줄여 아래쪽 버튼과 겹치지 않게 한다
            traits.AppendLine($"피로도 {hero.condition.fatigue}<pos=33%>스트레스 {hero.condition.stress}<pos=66%>충성도 {hero.condition.loyalty}");
            var injury = HeroFormat.InjuryLabel(hero, root.Context.Clock.UtcNowSeconds);
            traits.AppendLine(string.IsNullOrEmpty(injury)
                ? "부상 없음"
                : $"부상 <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}>{injury}</color>");
            traitColumn.text = traits.ToString();
            BuildJobChangeButtons();
            UpdateAscendButton();
        }

        /// <summary>승급 상태 한 줄: 가능하면 비용, 아니면 이유.</summary>
        private string AscensionText(HeroData target)
        {
            var ascension = root.Context.Ascension;
            var cost = $"승급석 {ascension.StoneCost(target)} · 골드 {ascension.GoldCost(target)}";
            switch (ascension.Check(target))
            {
                case AscensionStatus.Ok:
                    return $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}><b>가능</b></color>  <size=22>({cost})</size>";
                case AscensionStatus.MaxStarReached:
                    return Dim("최고 등급 (현재 버전)");
                case AscensionStatus.NotMaxLevel:
                    return Dim($"<size=22>최대 레벨에 도달하면 가능 ({cost})</size>");
                case AscensionStatus.NeedsJob:
                    return Dim("<size=22>무직은 여기까지. 전직하면 승급할 수 있습니다</size>");
                case AscensionStatus.NotEnoughStones:
                    return $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}><size=22>승급석 부족 ({cost})</size></color>";
                case AscensionStatus.NotEnoughGold:
                    return $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}><size=22>골드 부족 ({cost})</size></color>";
                default:
                    return Dim("-");
            }
        }

        private void UpdateAscendButton()
        {
            var ascension = root.Context.Ascension;
            var visible = retireButton.gameObject.activeSelf && ascension.Check(hero) != AscensionStatus.MaxStarReached;
            ascendButton.gameObject.SetActive(visible);
            if (!visible)
            {
                return;
            }

            ascendButton.interactable = ascension.Check(hero) == AscensionStatus.Ok;
            ascendLabel.text = $"승급 ★{hero.currentStar + 1}  <size=20>(승급석 {ascension.StoneCost(hero)} · 골드 {ascension.GoldCost(hero)})</size>";
        }

        private void AskAscend()
        {
            var target = hero;
            var context = root.Context;
            var before = HeroLeveling.MaxLevel(target, context.Balance);
            root.Confirm(
                $"<b>{target.name}</b>을(를) {HeroFormat.ColoredStars(target.currentStar + 1)}로 승급시키겠습니까?\n\n" +
                $"비용: 승급석 {context.Ascension.StoneCost(target)}개, 골드 {context.Ascension.GoldCost(target)}\n" +
                $"최대 레벨 {before} → <b>{context.Balance.MaxLevelByStar[Mathf.Min(target.currentStar, context.Balance.MaxLevelByStar.Length - 1)]}</b>",
                "승급", () => Ascend(target));
        }

        private void Ascend(HeroData target)
        {
            var context = root.Context;
            if (context.Ascension.Ascend(target.id) != AscensionStatus.Ok)
            {
                root.ShowMessage("지금은 승급할 수 없습니다.");
                return;
            }

            context.SaveGame(); // 자원을 쓰는 되돌릴 수 없는 변화이므로 바로 저장한다
            root.ShowMessage($"{target.name}이(가) {target.currentStar}성으로 승급했습니다! 최대 레벨 {HeroLeveling.MaxLevel(target, context.Balance)}");
            root.RefreshAll();
            if (hero == target)
            {
                Fill();
            }
        }

        /// <summary>전직 가능한 직업마다 버튼 하나 (아래쪽 왼쪽부터). 읽기 전용이면 만들지 않는다.</summary>
        private void BuildJobChangeButtons()
        {
            UiFactory.ClearChildren(jobChangeArea);
            if (!retireButton.gameObject.activeSelf)
            {
                return;
            }

            var db = root.Context.Database;
            var x = 0f;
            foreach (var job in AptitudeJobs(db))
            {
                if (JobChangeService.Check(hero, job.Id, db) != JobChangeStatus.Ok)
                {
                    continue;
                }

                var target = job;
                var button = root.Ui.Button("JobChange_" + job.Id, jobChangeArea, $"{job.DisplayName}(으)로 전직",
                    UiTheme.FontSmall, () => AskJobChange(target), UiTheme.Accent);
                var rect = (RectTransform)button.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
                rect.anchoredPosition = new Vector2(x, 0f);
                rect.sizeDelta = new Vector2(230f, 70f);
                x += 246f;
            }
        }

        private void AskJobChange(JobDef job)
        {
            var target = hero;
            var balance = root.Context.Balance;
            var loyalty = JobChangeService.LoyaltyChange(target, job.Id, balance);
            var desired = target.desiredJobIds.Contains(job.Id);
            var loyaltyText = desired
                ? $"희망하던 직업입니다. 충성도 <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>+{loyalty}</color>"
                : $"희망 직업이 아닙니다. 충성도 <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}>{loyalty}</color>";
            root.Confirm(
                $"<b>{target.name}</b>을(를) <b>{job.DisplayName}</b>(으)로 전직시키겠습니까?\n\n{job.Description}\n{loyaltyText}\n\n" +
                Dim("전직은 되돌릴 수 없습니다. 전투 방식은 직업이 정합니다."),
                "전직", () => ChangeJob(target, job));
        }

        private void ChangeJob(HeroData target, JobDef job)
        {
            var context = root.Context;
            if (JobChangeService.Change(target, job.Id, context.Database, context.Balance, out var loyalty) != JobChangeStatus.Ok)
            {
                root.ShowMessage("지금은 전직할 수 없습니다.");
                return;
            }

            context.SaveGame(); // 되돌릴 수 없는 변화이므로 바로 저장한다
            root.ShowMessage($"{target.name}이(가) {job.DisplayName}(으)로 전직했습니다. (충성도 {(loyalty >= 0 ? "+" : "")}{loyalty})");
            root.RefreshAll();
            if (hero == target)
            {
                Fill();
            }
        }

        private static List<JobDef> AptitudeJobs(GameDatabase db)
        {
            var jobs = new List<JobDef>();
            foreach (var job in db.GetAll<JobDef>())
            {
                if (job.UsesAptitude)
                {
                    jobs.Add(job);
                }
            }

            jobs.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            return jobs;
        }

        private static string MetricName(AptitudeMetric metric)
        {
            switch (metric)
            {
                case AptitudeMetric.HitsLanded: return "공격 명중";
                case AptitudeMetric.HitsReceived: return "공격 받기";
                case AptitudeMetric.Heals: return "치유";
                default: return "-";
            }
        }

        private void AskRetire()
        {
            if (hero == null)
            {
                return;
            }

            var target = hero;
            var reward = root.Context.Retirement.RewardFor(target);
            root.Confirm(
                $"<b>{target.name}</b>을(를) 은퇴시키겠습니까?\n\n은퇴한 영웅은 명예의 전당에 기록되며 <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}>되돌릴 수 없습니다.</color>\n보상: 승급석 {reward}개",
                "은퇴", () => Retire(target));
        }

        private void Retire(HeroData target)
        {
            if (root.Context.Retirement.Retire(target.id, out var entry) != RetireStatus.Success)
            {
                root.ShowMessage("은퇴할 수 없는 영웅입니다.");
                return;
            }

            root.Context.SaveGame(); // 은퇴는 되돌릴 수 없으므로 바로 저장한다
            Hide();
            root.ShowMessage($"{entry.hero.name}이(가) 명예의 전당에 올랐습니다. 승급석 +{root.Context.Retirement.RewardFor(entry.hero)}");
            root.RefreshAll();
        }

        private TextMeshProUGUI CreateColumn(UiFactory ui, string name, float from, float to)
        {
            var column = ui.Text(name, transform, "", UiTheme.FontSmall, UiTheme.Text, TextAlignmentOptions.TopLeft);
            // 아래쪽 버튼(높이 70 + 여백 24) 위에서 끝나게 하고, 내용이 넘치면 글자를 줄여 칸 안에 맞춘다
            UiFactory.Place(column.rectTransform, new Vector2(from, 0f), new Vector2(to, 1f), new Vector2(30f, 120f), new Vector2(-10f, -150f));
            column.lineSpacing = 6f;
            column.enableAutoSizing = true;
            column.fontSizeMax = UiTheme.FontSmall;
            column.fontSizeMin = 16f;
            return column;
        }

        private static void AppendTitle(StringBuilder builder, string title)
        {
            builder.AppendLine($"<size=28><color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>{title}</color></size>");
        }

        private static string Dim(string text)
        {
            return $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.TextDim)}>{text}</color>";
        }

        private static string JoinNames<T>(GameDatabase db, List<string> ids, string empty) where T : DefinitionBase
        {
            if (ids.Count == 0)
            {
                return empty;
            }

            var names = new List<string>();
            foreach (var id in ids)
            {
                names.Add(HeroFormat.NameOf<T>(db, id));
            }

            return string.Join(", ", names);
        }
    }
}
