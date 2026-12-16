using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// 거점(Ark) 화면 전체를 만들고 관리한다: 상단 바, 왼쪽 메뉴, 소환·영웅·명예의 전당 화면, 상세 창, 확인 창.
    /// Ark Scene의 "ArkUI" 오브젝트에 붙는다 (메뉴 LastArk > Phase 2 화면 설정이 자동으로 배치).
    /// 서비스 이벤트(소환·은퇴)를 구독해 화면을 갱신한다 — 매 프레임 Update로 확인하지 않는다.
    /// </summary>
    public sealed class ArkUiRoot : MonoBehaviour
    {
        public enum Tab
        {
            Summon,
            Heroes,
            Expedition,
            HallOfFame,
            Memorial
        }

        /// <summary>전투에서 돌아왔을 때 처음 보여줄 탭 (전투 화면이 정한다). 한 번 쓰면 비운다.</summary>
        public static Tab? NextTab;

        private const float TopBarHeight = 100f;
        private const float NavWidth = 280f;

        [Tooltip("한글 글꼴 (TextMeshPro Font Asset). 메뉴 LastArk > Phase 2 화면 설정이 자동으로 연결한다")]
        [SerializeField] private TMP_FontAsset font;

        private readonly Dictionary<Tab, Button> navButtons = new Dictionary<Tab, Button>();
        private GameContext context;
        private UiFactory ui;
        private TopBarView topBar;
        private SummonView summonView;
        private HeroListView heroListView;
        private HallOfFameView hallOfFameView;
        private ExpeditionView expeditionView;
        private MemorialView memorialView;
        private HeroDetailView detailView;
        private ConfirmDialog confirmDialog;
        private Tab currentTab;

        public GameContext Context => context;
        public UiFactory Ui => ui;

        private void Awake()
        {
            // Boot를 거치지 않고 실행된 경우 Boot부터 다시 시작한다.
            if (GameContext.Current == null)
            {
                enabled = false;
                SceneManager.LoadScene(SceneNames.Boot);
            }
        }

        private void Start()
        {
            context = GameContext.Current;
            if (context?.Save == null)
            {
                return;
            }

            if (font == null)
            {
                Debug.LogError("[LastArk] ArkUiRoot에 한글 글꼴이 없습니다. 메뉴 LastArk > Phase 2 화면 설정을 실행해 주세요.");
            }

            ui = new UiFactory(font);
            EnsureEventSystem();
            Build();

            context.Summon.HeroesSummoned += OnHeroesSummoned;
            context.Retirement.HeroRetired += OnHeroRetired;
            var firstTab = NextTab ?? (context.Save.heroes.Count == 0 ? Tab.Summon : Tab.Heroes);
            NextTab = null;
            ShowTab(firstTab);
        }

        private void OnDestroy()
        {
            if (context?.Summon != null)
            {
                context.Summon.HeroesSummoned -= OnHeroesSummoned;
            }

            if (context?.Retirement != null)
            {
                context.Retirement.HeroRetired -= OnHeroRetired;
            }
        }

        public void ShowTab(Tab tab)
        {
            currentTab = tab;
            detailView.Hide();
            summonView.gameObject.SetActive(tab == Tab.Summon);
            heroListView.gameObject.SetActive(tab == Tab.Heroes);
            hallOfFameView.gameObject.SetActive(tab == Tab.HallOfFame);
            expeditionView.gameObject.SetActive(tab == Tab.Expedition);
            memorialView.gameObject.SetActive(tab == Tab.Memorial);
            foreach (var pair in navButtons)
            {
                UiFactory.SetButtonColor(pair.Value, pair.Key == tab ? UiTheme.ButtonSelected : UiTheme.Button);
            }

            RefreshAll();
        }

        /// <summary>영웅 상세 창을 연다. readOnlyNote가 있으면 은퇴 버튼 대신 그 문구를 보여준다 (명예의 전당).</summary>
        public void OpenDetail(HeroData hero, string readOnlyNote = null)
        {
            detailView.Show(hero, readOnlyNote);
        }

        public void Confirm(string message, string okLabel, System.Action onOk)
        {
            confirmDialog.Show(message, okLabel, onOk);
        }

        public void ShowMessage(string text)
        {
            topBar.ShowMessage(text);
        }

        public void RefreshAll()
        {
            topBar.Refresh();
            switch (currentTab)
            {
                case Tab.Summon:
                    summonView.Refresh();
                    break;
                case Tab.Heroes:
                    heroListView.Refresh();
                    break;
                case Tab.HallOfFame:
                    hallOfFameView.Refresh();
                    break;
                case Tab.Expedition:
                    expeditionView.Refresh();
                    break;
                case Tab.Memorial:
                    memorialView.Refresh();
                    break;
            }
        }

        private void OnHeroesSummoned(IReadOnlyList<HeroData> heroes)
        {
            RefreshAll();
        }

        private void OnHeroRetired(HallOfFameEntry entry)
        {
            RefreshAll();
        }

        private void Build()
        {
            var canvasObject = new GameObject("Canvas", typeof(RectTransform)) { layer = 5 };
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            var root = canvasObject.transform;

            UiFactory.Stretch(ui.Panel("Background", root, UiTheme.Background).rectTransform);

            topBar = UiFactory.CreateRect("TopBar", root).gameObject.AddComponent<TopBarView>();
            UiFactory.Place((RectTransform)topBar.transform, new Vector2(0f, 1f), Vector2.one,
                new Vector2(0f, -TopBarHeight), Vector2.zero);
            topBar.Build(ui, context);

            BuildNav(root);

            var content = UiFactory.CreateRect("Content", root);
            UiFactory.Stretch(content, NavWidth + 24f, TopBarHeight + 20f, 24f, 20f);

            summonView = CreateView<SummonView>("SummonView", content);
            summonView.Build(this);
            heroListView = CreateView<HeroListView>("HeroListView", content);
            heroListView.Build(this);
            hallOfFameView = CreateView<HallOfFameView>("HallOfFameView", content);
            hallOfFameView.Build(this);
            expeditionView = CreateView<ExpeditionView>("ExpeditionView", content);
            expeditionView.Build(this);
            memorialView = CreateView<MemorialView>("MemorialView", content);
            memorialView.Build(this);
            detailView = CreateView<HeroDetailView>("HeroDetailView", content);
            detailView.Build(this);

            confirmDialog = UiFactory.CreateRect("ConfirmDialog", root).gameObject.AddComponent<ConfirmDialog>();
            confirmDialog.Build(ui);
        }

        private void BuildNav(Transform root)
        {
            var nav = ui.Panel("Nav", root, UiTheme.Panel).rectTransform;
            UiFactory.Place(nav, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, new Vector2(NavWidth, -TopBarHeight - 4f));

            var y = 30f;
            AddNavButton(nav, Tab.Summon, "소환의 전당", ref y);
            AddNavButton(nav, Tab.Heroes, "영웅", ref y);
            AddNavButton(nav, Tab.Expedition, "출정", ref y);
            AddNavButton(nav, Tab.HallOfFame, "명예의 전당", ref y);
            AddNavButton(nav, Tab.Memorial, "추모관", ref y);

            // 개발용 버튼: 에디터와 개발 빌드에서만 보인다
            if (!Application.isEditor && !Debug.isDebugBuild)
            {
                return;
            }

            var label = ui.Text("DevLabel", nav, "개발용", UiTheme.FontSmall, UiTheme.TextDim);
            label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(0f, 0f);
            label.rectTransform.pivot = new Vector2(0f, 0f);
            label.rectTransform.anchoredPosition = new Vector2(24f, 380f);
            label.rectTransform.sizeDelta = new Vector2(NavWidth - 48f, 40f);

            // 승급 확인용: 살아 있는 영웅 전원에게 경험치 (최대 레벨에서 멈춘다)
            AddDevButton(nav, "전원 경험치 +2000", 310f, () =>
            {
                var leveled = 0;
                foreach (var hero in context.Save.heroes)
                {
                    var before = hero.level;
                    HeroLeveling.AddExp(hero, 2000, context.Balance);
                    if (hero.level > before)
                    {
                        leveled++;
                    }
                }

                context.SaveGame();
                ShowMessage($"전원 경험치 +2000, {leveled}명 레벨 상승 (개발용)");
                RefreshAll();
            });

            // 플레이 확인용: 경상·중상을 기다리지 않고 바로 회복 (실제 게임은 시간이 지나야 회복, 의무실은 Phase 6)
            AddDevButton(nav, "부상 모두 회복", 240f, () =>
            {
                var healed = 0;
                foreach (var hero in context.Save.heroes)
                {
                    if (hero.injury.severity == InjurySeverity.None)
                    {
                        continue;
                    }

                    hero.injury.severity = InjurySeverity.None;
                    hero.injury.recoverAtUtc = 0;
                    healed++;
                }

                context.SaveGame();
                ShowMessage(healed > 0 ? $"영웅 {healed}명의 부상을 회복시켰습니다. (개발용)" : "부상 중인 영웅이 없습니다.");
                RefreshAll();
            });

            // 영구 사망 확인용: 클리어한 위험 단계를 다시 "최초 클리어 전"으로 되돌린다
            AddDevButton(nav, "클리어 기록 초기화", 170f, () =>
                Confirm("<b>클리어 기록 초기화 (개발용)</b>\n\n모든 단계가 다시 \"최초 클리어 전\"이 됩니다.\n" +
                        "위험 단계에서 다시 <b>영구 사망</b>이 일어납니다.\n(영웅·자원·추모관은 그대로)",
                    "초기화", () =>
                    {
                        var count = context.Save.clearedStageIds.Count;
                        context.Save.clearedStageIds.Clear();
                        context.SaveGame();
                        ShowMessage($"클리어 기록 {count}개를 지웠습니다. (개발용)");
                        RefreshAll();
                    }));
            AddDevButton(nav, "소환석 +10", 100f, () =>
            {
                context.Save.player.AddResource(ResourceIds.SummonStone, 10);
                context.SaveGame();
                ShowMessage("소환석 10개를 받았습니다. (개발용)");
                RefreshAll();
            });
            AddDevButton(nav, "저장 폴더 열기", 30f, () =>
                Application.OpenURL("file:///" + System.IO.Path.Combine(Application.persistentDataPath, "save")));
        }

        private void AddNavButton(RectTransform nav, Tab tab, string label, ref float y)
        {
            var button = ui.Button("Nav_" + tab, nav, label, UiTheme.FontLarge, () => ShowTab(tab));
            UiFactory.PlaceTopLeft((RectTransform)button.transform, 20f, y, NavWidth - 40f, 80f);
            navButtons[tab] = button;
            y += 96f;
        }

        private void AddDevButton(RectTransform nav, string label, float bottom, UnityEngine.Events.UnityAction onClick)
        {
            var button = ui.Button("Dev_" + label, nav, label, UiTheme.FontSmall, onClick);
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0f, 0f);
            rect.anchoredPosition = new Vector2(20f, bottom);
            rect.sizeDelta = new Vector2(NavWidth - 40f, 60f);
        }

        private static T CreateView<T>(string name, Transform parent) where T : MonoBehaviour
        {
            var rect = UiFactory.CreateRect(name, parent);
            UiFactory.Stretch(rect);
            return rect.gameObject.AddComponent<T>();
        }

        /// <summary>클릭을 받기 위한 EventSystem이 없으면 만든다 (전투 화면도 사용).</summary>
        public static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            // 이 프로젝트는 새 Input System 전용이므로 InputSystemUIInputModule을 쓴다
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            var module = eventSystem.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }
    }
}
