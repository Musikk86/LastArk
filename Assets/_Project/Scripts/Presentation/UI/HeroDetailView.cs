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
                $"{HeroFormat.GenderLabel(hero.gender)} · {hero.age}세 · {HeroFormat.NameOf<NameTableDef>(db, hero.originWorldId)} {hero.originCountry} 출신";

            // 1열: 기본 정보
            var info = new StringBuilder();
            AppendTitle(info, "기본 정보");
            info.AppendLine($"직업  {HeroFormat.NameOf<JobDef>(db, hero.jobId)}");
            info.AppendLine($"이전 직업  {HeroFormat.NameOf<OriginDef>(db, hero.originId)}");
            info.AppendLine($"태생  {HeroFormat.ColoredStars(hero.birthStar)}");
            var maxLevel = HeroLeveling.MaxLevel(hero, balance);
            info.AppendLine(HeroLeveling.IsMaxLevel(hero, balance)
                ? $"레벨  {hero.level} / {maxLevel}  <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>(최대)</color>"
                : $"레벨  {hero.level} / {maxLevel}  <size=22>경험치 {hero.exp} / {HeroLeveling.ExpToNext(hero.level, balance)}</size>");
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
            info.AppendLine();
            info.AppendLine(Dim($"소환일 {HeroFormat.LocalDate(hero.summonedAtUtc)}"));
            infoColumn.text = info.ToString();

            // 2열: 능력치
            var current = StatCalculator.GetCurrentStats(hero);
            var derived = StatCalculator.Calculate(hero, balance);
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

            traits.AppendLine();
            AppendTitle(traits, "상태");
            traits.AppendLine($"피로도<pos=40%>{hero.condition.fatigue}");
            traits.AppendLine($"스트레스<pos=40%>{hero.condition.stress}");
            traits.AppendLine($"충성도<pos=40%>{hero.condition.loyalty}");
            var injury = HeroFormat.InjuryLabel(hero, root.Context.Clock.UtcNowSeconds);
            traits.AppendLine(string.IsNullOrEmpty(injury)
                ? "부상<pos=40%>없음"
                : $"부상<pos=40%><color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}>{injury}</color>");
            traitColumn.text = traits.ToString();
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
            UiFactory.Place(column.rectTransform, new Vector2(from, 0f), new Vector2(to, 1f), new Vector2(30f, 110f), new Vector2(-10f, -150f));
            column.lineSpacing = 12f;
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
