using System.Collections.Generic;
using System.Text;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Combat;
using LastArk.Systems.Expedition;
using LastArk.Systems.Heroes;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// 출정 화면: 왼쪽 = 단계 선택과 정보, 오른쪽 = 영웅 선택(누르면 출전/해제)과 전열·후열 전환, 아래 = 출정 시작.
    /// 출정을 시작하면 GameContext.ActiveBattle에 전투를 넣고 Battle Scene으로 넘어간다.
    /// </summary>
    public sealed class ExpeditionView : MonoBehaviour
    {
        private const float StageColumnWidth = 520f;
        private const float RowHeight = 76f;
        private const float BottomBarHeight = 100f;

        private readonly List<PartySlot> party = new List<PartySlot>();
        private readonly List<HeroData> sortedHeroes = new List<HeroData>();
        private readonly Dictionary<HeroData, int> powerCache = new Dictionary<HeroData, int>();

        private ArkUiRoot root;
        private RectTransform stageList;
        private TextMeshProUGUI stageInfo;
        private RectTransform heroList;
        private TextMeshProUGUI summary;
        private Button startButton;
        private StageDef selectedStage;

        public void Build(ArkUiRoot arkRoot)
        {
            root = arkRoot;
            var ui = root.Ui;

            var title = ui.Text("Title", transform, "출정", UiTheme.FontTitle, UiTheme.Accent);
            UiFactory.PlaceTopLeft(title.rectTransform, 0f, 0f, 600f, 60f);

            // 왼쪽: 단계
            var left = UiFactory.CreateRect("StageColumn", transform);
            UiFactory.Place(left, Vector2.zero, new Vector2(0f, 1f), new Vector2(0f, BottomBarHeight + 10f),
                new Vector2(StageColumnWidth, -76f));

            // 단계 10개: 스크롤 목록 (카드 약 3장이 보인다)
            stageList = ui.ScrollList("StageList", left, 8f);
            var stageScrollRect = (RectTransform)stageList.GetComponentInParent<ScrollRect>().transform;
            UiFactory.Place(stageScrollRect, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -260f), Vector2.zero);

            var infoPanel = ui.Panel("StageInfo", left, UiTheme.Panel).rectTransform;
            UiFactory.Stretch(infoPanel, 0f, 276f, 0f, 0f);
            stageInfo = ui.Text("Text", infoPanel, "", UiTheme.FontSmall, UiTheme.Text, TextAlignmentOptions.TopLeft);
            UiFactory.Stretch(stageInfo.rectTransform, 24f, 20f, 24f, 20f);

            // 오른쪽: 영웅
            var right = UiFactory.CreateRect("HeroColumn", transform);
            UiFactory.Stretch(right, StageColumnWidth + 30f, 76f, 0f, BottomBarHeight + 10f);

            var hint = ui.Text("Hint", right, "영웅을 눌러 출전/해제. 무직은 보라색 버튼으로 전투 방식(적성)을 고릅니다.  (회색 = 출신, 흰색 = 직업)",
                UiTheme.FontSmall, UiTheme.TextDim);
            UiFactory.Place(hint.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -40f), Vector2.zero);

            heroList = ui.ScrollList("HeroList", right, 6f);
            UiFactory.Stretch((RectTransform)heroList.parent.parent, 0f, 50f, 0f, 0f);

            // 아래: 요약과 출정 버튼
            var bottom = ui.Panel("BottomBar", transform, UiTheme.Panel).rectTransform;
            UiFactory.Place(bottom, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, BottomBarHeight));
            summary = ui.Text("Summary", bottom, "", UiTheme.FontBody, UiTheme.Text);
            UiFactory.Stretch(summary.rectTransform, 30f, 0f, 420f, 0f);

            startButton = ui.Button("Start", bottom, "출정 시작", UiTheme.FontLarge, OnStart, UiTheme.ButtonSelected);
            UiFactory.PlaceBottomRight((RectTransform)startButton.transform, 20f, 14f, 360f, 72f);
        }

        public void Refresh()
        {
            var expedition = root.Context.Expedition;
            var stages = expedition.GetStages();
            if (selectedStage == null || !stages.Contains(selectedStage) || !expedition.IsUnlocked(selectedStage))
            {
                // 처음 열면 도전할 수 있는 가장 높은 단계를 고른다
                selectedStage = null;
                foreach (var stage in stages)
                {
                    if (expedition.IsUnlocked(stage))
                    {
                        selectedStage = stage;
                    }
                }
            }

            // 부상·사망·은퇴로 더 이상 나갈 수 없는 영웅은 편성에서 뺀다
            party.RemoveAll(slot =>
            {
                var hero = root.Context.Save.heroes.Find(h => h.id == slot.HeroId);
                return hero == null || !expedition.CanDeploy(hero);
            });

            if (selectedStage != null && party.Count > selectedStage.PartySize)
            {
                party.RemoveRange(selectedStage.PartySize, party.Count - selectedStage.PartySize);
            }

            BuildStageList(stages);
            BuildStageInfo();
            BuildHeroList();
            UpdateSummary();
        }

        private void BuildStageList(List<StageDef> stages)
        {
            UiFactory.ClearChildren(stageList);
            if (stages.Count == 0)
            {
                var empty = root.Ui.Text("Empty", stageList, "단계 데이터가 없습니다.\n메뉴 LastArk > MVP 데이터 생성을 실행하세요.",
                    UiTheme.FontSmall, UiTheme.TextDim);
                UiFactory.SetHeight(empty, 120f);
                return;
            }

            foreach (var stage in stages)
            {
                var label = $"<b>{stage.StageNumber}단계</b>  {stage.DisplayName}\n<size=20>{StageTag(stage)}</size>";
                var color = stage == selectedStage ? UiTheme.HighlightCard : UiTheme.PanelLight;
                var target = stage;
                var button = root.Ui.Button("Stage_" + stage.Id, stageList, label, UiTheme.FontBody,
                    () => SelectStage(target), color, TextAlignmentOptions.MidlineLeft);
                button.interactable = root.Context.Expedition.IsUnlocked(stage);
                UiFactory.SetHeight(button, 80f);
            }

            // 고른 단계가 보이도록 스크롤 위치를 맞춘다
            var scroll = stageList.GetComponentInParent<ScrollRect>();
            var index = stages.IndexOf(selectedStage);
            if (scroll != null && index >= 0 && stages.Count > 1)
            {
                Canvas.ForceUpdateCanvases();
                scroll.verticalNormalizedPosition = 1f - (float)index / (stages.Count - 1);
            }
        }

        private string StageTag(StageDef stage)
        {
            var expedition = root.Context.Expedition;
            var cleared = expedition.IsCleared(stage);
            if (!expedition.IsUnlocked(stage))
            {
                var previous = expedition.PreviousStage(stage);
                return Colored($"잠김 · {(previous != null ? previous.StageNumber : 0)}단계를 클리어하면 열립니다", UiTheme.TextDim);
            }

            string danger;
            if (expedition.IsLethal(stage))
            {
                danger = Colored("위험 · 영구 사망 있음", UiTheme.Danger);
            }
            else if (stage.Dangerous)
            {
                danger = Colored("위험 단계 · 클리어해서 안전", UiTheme.TextDim);
            }
            else
            {
                danger = Colored("안전 · 사망 없음", UiTheme.TextDim);
            }

            return cleared ? $"{danger}   {Colored("클리어", UiTheme.Accent)}" : danger;
        }

        private void BuildStageInfo()
        {
            if (selectedStage == null)
            {
                stageInfo.text = "";
                return;
            }

            var context = root.Context;
            var text = new StringBuilder();
            text.AppendLine($"<size=30><b>{selectedStage.StageNumber}단계 · {selectedStage.DisplayName}</b></size>");
            text.AppendLine(Colored(selectedStage.Description, UiTheme.TextDim));
            text.AppendLine();
            text.AppendLine(selectedStage.MissionType == MissionType.BossHunt
                ? $"임무  {Colored("보스 토벌전", UiTheme.Danger)} — 보스를 쓰러뜨리면 승리"
                : "임무  섬멸전 — 적을 모두 쓰러뜨리면 승리");
            text.AppendLine($"출전 인원  최대 {selectedStage.PartySize}명");
            text.AppendLine();
            text.AppendLine(Colored("등장 몬스터", UiTheme.Accent));

            // 같은 몬스터는 "잿빛 구울 ×2"로 묶어 보여준다
            var counts = new Dictionary<string, int>();
            var order = new List<string>();
            foreach (var id in selectedStage.MonsterIds)
            {
                if (!counts.ContainsKey(id))
                {
                    counts[id] = 0;
                    order.Add(id);
                }

                counts[id]++;
            }

            foreach (var id in order)
            {
                var boss = context.Database.TryGet<MonsterDef>(id, out var monster) && monster.IsBoss;
                var name = HeroFormat.NameOf<MonsterDef>(context.Database, id);
                text.AppendLine(boss
                    ? $"  {Colored($"<b>[보스] {name}</b>", UiTheme.Danger)}"
                    : $"  {name} ×{counts[id]}");
            }

            text.AppendLine();
            text.AppendLine(Colored("보상 (승리 시)", UiTheme.Accent));
            text.AppendLine($"  경험치 영웅당 {selectedStage.ExpReward}   골드 {selectedStage.GoldReward}");
            if (context.Expedition.IsCleared(selectedStage))
            {
                text.AppendLine(Colored(
                    $"  반복 클리어: {context.Balance.RepeatClearSummonStoneChance * 100f:0}% 확률로 소환석 1개", UiTheme.TextDim));
                if (selectedStage.RepeatAscensionStoneChance > 0f)
                {
                    text.AppendLine(Colored(
                        $"  반복 클리어: {selectedStage.RepeatAscensionStoneChance * 100f:0}% 확률로 승급석 1개", UiTheme.TextDim));
                }
            }
            else
            {
                text.AppendLine($"  최초 클리어: 골드 +{selectedStage.FirstClearGold}, 소환석 {selectedStage.FirstClearSummonStones}개" +
                                (selectedStage.FirstClearAscensionStones > 0
                                    ? $", 승급석 {selectedStage.FirstClearAscensionStones}개"
                                    : ""));
            }

            text.AppendLine();
            if (context.Expedition.IsLethal(selectedStage))
            {
                text.AppendLine(Colored("<b>위험 단계 (최초 클리어 전)</b>", UiTheme.Danger));
                text.AppendLine($"쓰러진 영웅을 {context.Balance.RescueTimeSeconds:0}초 안에 구조하지 못하거나 " +
                                "전멸·후퇴하면 쓰러진 영웅은 <b>영구 사망</b>합니다. 부활은 없습니다.");
            }
            else
            {
                text.AppendLine(Colored("이 단계에서는 영웅이 죽지 않습니다. 쓰러지면 경상을 입습니다.", UiTheme.TextDim));
            }

            stageInfo.text = text.ToString();
        }

        private void BuildHeroList()
        {
            var context = root.Context;
            sortedHeroes.Clear();
            sortedHeroes.AddRange(context.Save.heroes);
            powerCache.Clear();
            foreach (var hero in sortedHeroes)
            {
                powerCache[hero] = StatCalculator.Calculate(hero, context.Balance, context.Database).Power;
            }

            // 출전 가능 → 전투력 높은 순
            sortedHeroes.Sort((a, b) =>
            {
                var availableA = context.Expedition.CanDeploy(a);
                var availableB = context.Expedition.CanDeploy(b);
                if (availableA != availableB)
                {
                    return availableA ? -1 : 1;
                }

                return powerCache[b].CompareTo(powerCache[a]);
            });

            UiFactory.ClearChildren(heroList);
            var now = context.Clock.UtcNowSeconds;
            foreach (var hero in sortedHeroes)
            {
                var slot = party.Find(s => s.HeroId == hero.id);
                var available = context.Expedition.CanDeploy(hero);
                // 출전 중인 영웅은 칸 색으로 표시하고, 오른쪽에 전투 방식·진형 버튼을 둔다
                var status = available ? "" : Colored(HeroFormat.InjuryLabel(hero, now), UiTheme.Danger);
                var novice = HeroFormat.IsNovice(context.Database, hero);

                // 출신(이전 직업)은 흐린 색, 현재 직업은 밝은 색. 무직은 전투 방식을 함께 보여 준다
                var jobText = HeroFormat.NameOf<JobDef>(context.Database, hero.jobId);
                if (novice)
                {
                    jobText += Colored($"·{HeroFormat.StyleName(hero.fightStyle)}", UiTheme.TextDim);
                }

                var text = $"{HeroFormat.ColoredStars(hero.currentStar)}<pos=9%><b>{hero.name}</b>" +
                           $"<pos=25%>{Colored(HeroFormat.NameOf<OriginDef>(context.Database, hero.originId), UiTheme.TextDim)}" +
                           $"<pos=36%>{jobText}" +
                           $"<pos=50%>Lv {hero.level}<pos=58%>전투력 {powerCache[hero]}<pos=73%>{status}";
                var color = slot != null ? UiTheme.HighlightCard : UiTheme.PanelLight;
                var target = hero;
                var row = root.Ui.Button("Hero_" + hero.id, heroList, text, UiTheme.FontSmall,
                    () => ToggleHero(target), color, TextAlignmentOptions.MidlineLeft);
                row.interactable = available;
                UiFactory.SetHeight(row, RowHeight);

                if (slot != null)
                {
                    var rowButton = root.Ui.Button("Row", row.transform, slot.Row == BattleRow.Front ? "전열" : "후열",
                        UiTheme.FontSmall, () => ToggleRow(target),
                        slot.Row == BattleRow.Front ? UiTheme.Button : new Color(0.2f, 0.28f, 0.38f));
                    UiFactory.PlaceTopRight((RectTransform)rowButton.transform, 12f, 10f, 150f, RowHeight - 20f);

                    if (novice)
                    {
                        // 무직 전투 방식: 누를 때마다 근접 → 원거리 → 마법 → 치유. 고른 방식의 직업 적성이 쌓인다
                        var styleButton = root.Ui.Button("Style", row.transform, HeroFormat.StyleName(hero.fightStyle),
                            UiTheme.FontSmall, () => CycleStyle(target), new Color(0.32f, 0.25f, 0.4f));
                        UiFactory.PlaceTopRight((RectTransform)styleButton.transform, 172f, 10f, 150f, RowHeight - 20f);
                    }
                }
            }

            if (sortedHeroes.Count == 0)
            {
                var empty = root.Ui.Text("Empty", heroList, "보유한 영웅이 없습니다. 소환의 전당에서 영웅을 소환하세요.",
                    UiTheme.FontBody, UiTheme.TextDim, TextAlignmentOptions.Center);
                UiFactory.SetHeight(empty, 200f);
            }
        }

        private void UpdateSummary()
        {
            var max = selectedStage != null ? selectedStage.PartySize : 0;
            var front = 0;
            foreach (var slot in party)
            {
                if (slot.Row == BattleRow.Front)
                {
                    front++;
                }
            }

            summary.text = $"출전 <b>{party.Count} / {max}</b>명    전열 {front} · 후열 {party.Count - front}";
            startButton.interactable = selectedStage != null && party.Count > 0 &&
                                       root.Context.Expedition.IsUnlocked(selectedStage);
        }

        private void SelectStage(StageDef stage)
        {
            selectedStage = stage;
            Refresh();
        }

        private void ToggleHero(HeroData hero)
        {
            var index = party.FindIndex(s => s.HeroId == hero.id);
            if (index >= 0)
            {
                party.RemoveAt(index);
            }
            else if (selectedStage != null && party.Count >= selectedStage.PartySize)
            {
                root.ShowMessage($"이 단계는 최대 {selectedStage.PartySize}명까지 출전할 수 있습니다.");
                return;
            }
            else
            {
                party.Add(new PartySlot(hero.id, root.Context.Expedition.DefaultRowFor(hero)));
            }

            BuildHeroList();
            UpdateSummary();
        }

        private void CycleStyle(HeroData hero)
        {
            hero.fightStyle = (FightStyle)(((int)hero.fightStyle + 1) % 4);

            // 진형도 새 방식의 기본값으로 (원거리·마법·치유 = 후열). 바꾼 뒤 직접 다시 고를 수 있다
            var slot = party.Find(s => s.HeroId == hero.id);
            if (slot != null)
            {
                slot.Row = root.Context.Expedition.DefaultRowFor(hero);
            }

            BuildHeroList();
            UpdateSummary();
        }

        private void ToggleRow(HeroData hero)
        {
            var slot = party.Find(s => s.HeroId == hero.id);
            if (slot == null)
            {
                return;
            }

            slot.Row = slot.Row == BattleRow.Front ? BattleRow.Back : BattleRow.Front;
            BuildHeroList();
            UpdateSummary();
        }

        private void OnStart()
        {
            var context = root.Context;
            var status = context.Expedition.CheckParty(selectedStage, party);
            if (status != PartyStatus.Ok)
            {
                root.ShowMessage(StatusMessage(status));
                Refresh();
                return;
            }

            if (context.Expedition.IsLethal(selectedStage))
            {
                root.Confirm(
                    $"<b>{selectedStage.DisplayName}</b>은(는) 아직 클리어하지 못한 <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}><b>위험 단계</b></color>입니다.\n\n" +
                    "쓰러진 영웅을 제때 구조하지 못하거나 전멸·후퇴하면\n쓰러진 영웅은 영구 사망하며 되살릴 수 없습니다.\n\n출정하시겠습니까?",
                    "출정", Launch);
                return;
            }

            Launch();
        }

        private void Launch()
        {
            var context = root.Context;
            if (context.Expedition.Start(selectedStage, party, out var session) != PartyStatus.Ok)
            {
                Refresh();
                return;
            }

            context.ActiveBattle = session;
            SceneManager.LoadScene(SceneNames.Battle);
        }

        private static string StatusMessage(PartyStatus status)
        {
            switch (status)
            {
                case PartyStatus.Empty: return "출전할 영웅을 골라 주세요.";
                case PartyStatus.TooMany: return "출전 인원이 너무 많습니다.";
                case PartyStatus.HeroUnavailable: return "부상 중인 영웅은 출전할 수 없습니다.";
                case PartyStatus.StageLocked: return "아직 열리지 않은 단계입니다. 앞 단계를 먼저 클리어하세요.";
                case PartyStatus.StageInvalid: return "단계 데이터에 문제가 있습니다. MVP 데이터 생성을 다시 실행해 주세요.";
                default: return "편성을 확인해 주세요.";
            }
        }

        private static string Colored(string text, Color color)
        {
            return $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{text}</color>";
        }
    }
}
