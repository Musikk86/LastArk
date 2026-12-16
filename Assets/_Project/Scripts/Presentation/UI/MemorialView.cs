using LastArk.Data.Definitions;
using TMPro;
using UnityEngine;

namespace LastArk.Presentation.UI
{
    /// <summary>추모관: 영구 사망한 영웅 목록 (최근 사망이 위). 항목을 누르면 읽기 전용 상세 창.</summary>
    public sealed class MemorialView : MonoBehaviour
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

            var description = ui.Text("Description", transform,
                "안개 속에서 돌아오지 못한 영웅들. 이들의 이름과 마지막 싸움을 기억합니다.",
                UiTheme.FontSmall, UiTheme.TextDim);
            UiFactory.PlaceTopLeft(description.rectTransform, 0f, 64f, 1400f, 40f);

            list = ui.ScrollList("List", transform, 8f);
            UiFactory.Stretch((RectTransform)list.parent.parent, 0f, 120f, 0f, 0f);

            emptyText = ui.Text("Empty", transform, "추모관에 오른 영웅이 없습니다.", UiTheme.FontBody,
                UiTheme.TextDim, TextAlignmentOptions.Center);
            UiFactory.Stretch(emptyText.rectTransform, 0f, 200f, 0f, 200f);
        }

        public void Refresh()
        {
            var context = root.Context;
            var entries = context.Save.memorial;
            title.text = $"추모관  <size=28><color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Text)}>{entries.Count}명</color></size>";

            UiFactory.ClearChildren(list);
            for (var i = entries.Count - 1; i >= 0; i--)
            {
                var entry = entries[i];
                var hero = entry.hero;
                var diedAt = HeroFormat.LocalDate(entry.diedAtUtc);
                var place = HeroFormat.NameOf<StageDef>(context.Database, entry.stageId);
                var text =
                    $"{HeroFormat.ColoredStars(hero.currentStar)}<pos=10%><b>{hero.name}</b>" +
                    $"<pos=33%>{HeroFormat.NameOf<OriginDef>(context.Database, hero.originId)} · {HeroFormat.NameOf<JobDef>(context.Database, hero.jobId)}" +
                    $"<pos=60%>Lv {hero.level}<pos=70%><size=20>{place}</size><pos=84%><size=20>{diedAt} 전사</size>";

                var note = $"추모관 · {place}에서 전사 ({diedAt})";
                var row = root.Ui.Button("Row", list, text, UiTheme.FontBody, () => root.OpenDetail(hero, note),
                    new Color(0.15f, 0.12f, 0.13f), TextAlignmentOptions.MidlineLeft);
                UiFactory.SetHeight(row, RowHeight);
            }

            emptyText.gameObject.SetActive(entries.Count == 0);
        }
    }
}
