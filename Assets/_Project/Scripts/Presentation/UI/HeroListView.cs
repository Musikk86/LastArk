using System.Collections.Generic;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// 보유 영웅 목록. 정렬(전투력·등급·최근 소환), 항목을 누르면 상세 창.
    /// 보유 한도가 수십 명이라 지금은 매번 다시 만든다. 수백 명이 되면 재사용 스크롤로 바꾼다 (ARCHITECTURE.md).
    /// </summary>
    public sealed class HeroListView : MonoBehaviour
    {
        private enum SortMode
        {
            Power,
            Star,
            Recent
        }

        private const float RowHeight = 84f;

        private readonly Dictionary<SortMode, Button> sortButtons = new Dictionary<SortMode, Button>();
        private readonly List<HeroData> sorted = new List<HeroData>();
        private readonly Dictionary<HeroData, int> powerCache = new Dictionary<HeroData, int>();
        private readonly Dictionary<HeroData, int> orderCache = new Dictionary<HeroData, int>();

        private ArkUiRoot root;
        private TextMeshProUGUI title;
        private TextMeshProUGUI emptyText;
        private RectTransform list;
        private SortMode sortMode = SortMode.Power;

        public void Build(ArkUiRoot arkRoot)
        {
            root = arkRoot;
            var ui = root.Ui;

            title = ui.Text("Title", transform, "", UiTheme.FontTitle, UiTheme.Accent);
            UiFactory.PlaceTopLeft(title.rectTransform, 0f, 0f, 700f, 60f);

            var x = 0f;
            AddSortButton(SortMode.Recent, "최근 소환순", ref x);
            AddSortButton(SortMode.Star, "등급순", ref x);
            AddSortButton(SortMode.Power, "전투력순", ref x);

            var header = ui.Text("Header", transform, RowText("등급", "이름", "출신 · 직업", "레벨", "잠재력", "전투력"),
                UiTheme.FontSmall, UiTheme.TextDim);
            UiFactory.Place(header.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(16f, -116f), new Vector2(-16f, -76f));

            list = ui.ScrollList("List", transform, 8f);
            UiFactory.Stretch((RectTransform)list.parent.parent, 0f, 120f, 0f, 0f);

            emptyText = ui.Text("Empty", transform, "보유한 영웅이 없습니다.\n왼쪽 메뉴의 소환의 전당에서 영웅을 소환하세요.",
                UiTheme.FontBody, UiTheme.TextDim, TextAlignmentOptions.Center);
            UiFactory.Stretch(emptyText.rectTransform, 0f, 200f, 0f, 200f);
        }

        public void Refresh()
        {
            var context = root.Context;
            var heroes = context.Save.heroes;
            title.text = $"영웅  <size=28><color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Text)}>{heroes.Count} / {context.Summon.HeroCap}명</color></size>";
            foreach (var pair in sortButtons)
            {
                UiFactory.SetButtonColor(pair.Value, pair.Key == sortMode ? UiTheme.ButtonSelected : UiTheme.Button);
            }

            // 정렬 기준값을 한 번씩만 계산해 둔다
            sorted.Clear();
            powerCache.Clear();
            orderCache.Clear();
            for (var i = 0; i < heroes.Count; i++)
            {
                sorted.Add(heroes[i]);
                powerCache[heroes[i]] = StatCalculator.Calculate(heroes[i], context.Balance, context.Database).Power;
                orderCache[heroes[i]] = i;
            }

            sorted.Sort(Compare);

            UiFactory.ClearChildren(list);
            var now = context.Clock.UtcNowSeconds;
            var injuryColor = ColorUtility.ToHtmlStringRGB(UiTheme.Danger);
            foreach (var hero in sorted)
            {
                var injured = hero.injury.IsInjured(now);
                var injuryMark = !injured ? string.Empty
                    : hero.injury.severity == InjurySeverity.Heavy ? $" <color=#{injuryColor}><size=80%>[중상]</size></color>"
                    : $" <color=#{injuryColor}><size=80%>[경상]</size></color>";
                var text = RowText(
                    HeroFormat.ColoredStars(hero.currentStar),
                    $"<b>{hero.name}</b>{injuryMark}",
                    $"{HeroFormat.NameOf<OriginDef>(context.Database, hero.originId)} · {HeroFormat.NameOf<JobDef>(context.Database, hero.jobId)}",
                    $"Lv {hero.level}",
                    HeroFormat.PotentialLabel(hero, context.Balance),
                    powerCache[hero].ToString());
                var row = root.Ui.Button("Row", list, text, UiTheme.FontBody, () => root.OpenDetail(hero),
                    UiTheme.PanelLight, TextAlignmentOptions.MidlineLeft);
                UiFactory.SetHeight(row, RowHeight);
            }

            emptyText.gameObject.SetActive(heroes.Count == 0);
        }

        private int Compare(HeroData a, HeroData b)
        {
            switch (sortMode)
            {
                case SortMode.Star:
                    var byStar = b.currentStar.CompareTo(a.currentStar);
                    return byStar != 0 ? byStar : powerCache[b].CompareTo(powerCache[a]);
                case SortMode.Recent:
                    return orderCache[b].CompareTo(orderCache[a]);
                default:
                    var byPower = powerCache[b].CompareTo(powerCache[a]);
                    return byPower != 0 ? byPower : orderCache[b].CompareTo(orderCache[a]);
            }
        }

        /// <summary>한 줄 안에서 칸을 맞춘다 (TextMeshPro의 pos 태그 = 가로 위치 %).</summary>
        private static string RowText(string star, string name, string originJob, string level, string potential, string power)
        {
            return $"{star}<pos=10%>{name}<pos=33%>{originJob}<pos=60%>{level}<pos=70%>{potential}<pos=84%>{power}";
        }

        private void AddSortButton(SortMode mode, string label, ref float x)
        {
            var button = root.Ui.Button("Sort_" + mode, transform, label, UiTheme.FontSmall, () =>
            {
                sortMode = mode;
                Refresh();
            });
            UiFactory.PlaceTopRight((RectTransform)button.transform, x, 4f, 200f, 56f);
            sortButtons[mode] = button;
            x += 212f;
        }
    }
}
