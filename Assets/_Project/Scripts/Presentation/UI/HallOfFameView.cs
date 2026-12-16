using LastArk.Data.Definitions;
using LastArk.Systems.Heroes;
using TMPro;
using UnityEngine;

namespace LastArk.Presentation.UI
{
    /// <summary>명예의 전당: 은퇴한 영웅 목록 (최근 은퇴가 위). 항목을 누르면 읽기 전용 상세 창.</summary>
    public sealed class HallOfFameView : MonoBehaviour
    {
        private const float RowHeight = 84f;

        private ArkUiRoot root;
        private TextMeshProUGUI title;
        private TextMeshProUGUI emptyText;
        private RectTransform list;

        public void Build(ArkUiRoot arkRoot)
        {
            root = arkRoot;
            var ui = root.Ui;

            title = ui.Text("Title", transform, "", UiTheme.FontTitle, UiTheme.Accent);
            UiFactory.PlaceTopLeft(title.rectTransform, 0f, 0f, 900f, 60f);

            var description = ui.Text("Description", transform, "방주를 위해 싸우고 물러난 영웅들의 기록입니다.",
                UiTheme.FontSmall, UiTheme.TextDim);
            UiFactory.PlaceTopLeft(description.rectTransform, 0f, 64f, 1200f, 40f);

            list = ui.ScrollList("List", transform, 8f);
            UiFactory.Stretch((RectTransform)list.parent.parent, 0f, 120f, 0f, 0f);

            emptyText = ui.Text("Empty", transform, "아직 명예의 전당에 오른 영웅이 없습니다.", UiTheme.FontBody,
                UiTheme.TextDim, TextAlignmentOptions.Center);
            UiFactory.Stretch(emptyText.rectTransform, 0f, 200f, 0f, 200f);
        }

        public void Refresh()
        {
            var context = root.Context;
            var entries = context.Save.hallOfFame;
            title.text = $"명예의 전당  <size=28><color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Text)}>{entries.Count}명</color></size>";

            UiFactory.ClearChildren(list);
            for (var i = entries.Count - 1; i >= 0; i--)
            {
                var entry = entries[i];
                var hero = entry.hero;
                var power = StatCalculator.Calculate(hero, context.Balance, context.Database).Power;
                var retiredAt = HeroFormat.LocalDate(entry.retiredAtUtc);
                var text =
                    $"{HeroFormat.ColoredStars(hero.currentStar)}<pos=10%><b>{hero.name}</b>" +
                    $"<pos=33%>{HeroFormat.NameOf<OriginDef>(context.Database, hero.originId)} · {HeroFormat.NameOf<JobDef>(context.Database, hero.jobId)}" +
                    $"<pos=60%>Lv {hero.level}<pos=70%>전투력 {power}<pos=84%><size=20>은퇴 {retiredAt}</size>";

                var row = root.Ui.Button("Row", list, text, UiTheme.FontBody,
                    () => root.OpenDetail(hero, $"명예의 전당 · {retiredAt} 은퇴"), UiTheme.PanelLight,
                    TextAlignmentOptions.MidlineLeft);
                UiFactory.SetHeight(row, RowHeight);
            }

            emptyText.gameObject.SetActive(entries.Count == 0);
        }
    }
}
