using System.Collections.Generic;
using System.Text;
using LastArk.Core;
using LastArk.Presentation.UI;
using LastArk.Systems.Combat;
using LastArk.Systems.Expedition;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastArk.Presentation.Battle
{
    /// <summary>
    /// 전투 화면 (Battle Scene의 "BattleRoot" 오브젝트에 붙는다 — 메뉴 LastArk > Phase 3 전투 화면 설정이 자동 배치).
    /// - GameContext.ActiveBattle(출정 화면이 만든 전투)을 꺼내 화면 시간에 맞춰 Step()을 부른다
    /// - 위쪽: 단계·남은 시간·지휘 포인트·속도·후퇴 / 가운데: 캡슐 + HP바 / 아래: 아군 카드와 구조 버튼
    /// - 끝나면 결과를 반영하고 즉시 저장한 뒤 결과 화면을 보여준다
    /// - 전투 도중 게임을 끄면 후퇴로 처리하고 저장한다 (위험 단계에서 종료로 사망을 피할 수 없게)
    /// </summary>
    public sealed class BattleSceneRoot : MonoBehaviour
    {
        private const int MaxStepsPerFrame = 40;
        private const int LogLines = 6;
        private const int WarmUpFrames = 10;
        private static readonly float[] Speeds = { 1f, 2f, 4f };
        private static readonly string[] SpeedLabels = { "속도 ×1", "속도 ×2", "속도 ×4" };

        [Tooltip("한글 글꼴 (TextMeshPro Font Asset). 메뉴 LastArk > Phase 3 전투 화면 설정이 자동으로 연결한다")]
        [SerializeField] private TMP_FontAsset font;

        private readonly List<BattleUnitVisual> visuals = new List<BattleUnitVisual>();
        private readonly List<BattleHeroCard> cards = new List<BattleHeroCard>();
        private readonly string[] logLines = new string[LogLines];
        private readonly StringBuilder logBuilder = new StringBuilder(256);

        private GameContext context;
        private BattleSession session;
        private BattleSimulator battle;
        private UiFactory ui;
        private Camera battleCamera;
        private RectTransform barLayer;
        private TextMeshProUGUI timeText;
        private TextMeshProUGUI pointsText;
        private TextMeshProUGUI logText;
        private Button speedButton;
        private Button retreatButton;
        private ConfirmDialog confirmDialog;
        private BattleResultPanel resultPanel;
        private float accumulator;
        private int speedIndex;
        private int shownTimeLeft = -1;
        private int shownPoints = -1;
        private int logCount;

        // 메모리 할당 측정 (에디터·개발 빌드만). 전투가 끝나면 Editor.log에 요약을 남긴다
        private AllocationCounter allocationCounter;
        private bool expectedAllocationThisFrame; // 사건 기록·남은 시간 글자처럼 원래 할당이 있는 프레임
        private int measuredFrames;
        private int framesWithExpectedAllocation;
        private int framesWithUnexpectedAllocation;
        private int unexpectedAllocations;
        private int maxUnexpectedInFrame;
        private long unexpectedBytes;
        private long maxUnexpectedBytesInFrame;
        private const float MaxUnexpectedFrameRatio = 0.01f;
        private const long MaxBytesPerFrame = 2048;
        private const int MaxCountPerFrame = 10;

        private void Awake()
        {
            if (GameContext.Current == null)
            {
                enabled = false;
                SceneManager.LoadScene(SceneNames.Boot);
            }
        }

        private void Start()
        {
            context = GameContext.Current;
            session = context?.ActiveBattle;
            if (session == null || session.IsResolved)
            {
                // 출정 화면을 거치지 않고 Battle Scene을 바로 실행한 경우
                Debug.LogWarning("[LastArk] 진행할 전투가 없어 거점으로 돌아갑니다. (Boot 또는 Ark Scene에서 Play 후 출정하세요)");
                enabled = false;
                SceneManager.LoadScene(SceneNames.Ark);
                return;
            }

            if (font == null)
            {
                Debug.LogError("[LastArk] BattleSceneRoot에 한글 글꼴이 없습니다. 메뉴 LastArk > Phase 3 전투 화면 설정을 실행해 주세요.");
            }

            battle = session.Battle;
            ui = new UiFactory(font);
            ArkUiRoot.EnsureEventSystem();
            SetupCamera();
            var world = new GameObject("BattleWorld").transform;
            BuildGround(world);
            var canvas = BuildCanvas();

            foreach (var unit in battle.Units)
            {
                visuals.Add(new BattleUnitVisual(unit, world, barLayer, ui));
            }

            BuildTopBar(canvas);
            BuildCards(canvas);
            BuildLog(canvas);
            resultPanel = new BattleResultPanel(canvas, ui, ReturnToArk);
            confirmDialog = UiFactory.CreateRect("ConfirmDialog", canvas).gameObject.AddComponent<ConfirmDialog>();
            confirmDialog.Build(ui);

            AddLog(battle.Rules.Lethal
                ? "위험 단계입니다. 쓰러진 동료를 제때 구조하세요."
                : "전투 시작");

            if (Application.isEditor || Debug.isDebugBuild)
            {
                allocationCounter = new AllocationCounter();
            }
        }

        private void Update()
        {
            if (session == null || session.IsResolved)
            {
                return;
            }

            var measuring = allocationCounter != null && allocationCounter.IsAvailable && Time.frameCount > 2;
            expectedAllocationThisFrame = false;
            long bytesBefore = 0;
            if (measuring)
            {
                bytesBefore = System.GC.GetAllocatedBytesForCurrentThread();
                allocationCounter.Begin();
            }

            TickBattle();

            if (measuring)
            {
                var count = allocationCounter.End();
                RecordAllocations(count, System.GC.GetAllocatedBytesForCurrentThread() - bytesBefore);
            }

            if (battle.IsFinished)
            {
                FinishBattle();
            }
        }

        /// <summary>한 프레임 분량의 전투 진행과 화면 갱신 (할당 측정 대상).</summary>
        private void TickBattle()
        {
            // 확인 창이 떠 있는 동안은 멈춘다
            if (!confirmDialog.gameObject.activeSelf)
            {
                accumulator += Time.deltaTime * Speeds[speedIndex];
                var tick = context.Balance.BattleTickSeconds;
                var steps = 0;
                while (accumulator >= tick && !battle.IsFinished && steps < MaxStepsPerFrame)
                {
                    battle.Step();
                    ProcessEvents();
                    accumulator -= tick;
                    steps++;
                }

                if (steps == MaxStepsPerFrame)
                {
                    accumulator = 0f; // 너무 밀렸으면 따라잡기를 포기한다 (화면 멈춤 방지)
                }
            }

            var deltaTime = Time.deltaTime;
            for (var i = 0; i < visuals.Count; i++)
            {
                var visual = visuals[i];
                if (visual.Tick(deltaTime, battle.RescueTimeLeft(visual.Unit), battleCamera, barLayer))
                {
                    expectedAllocationThisFrame = true;
                }
            }

            var canAfford = battle.CommandPoints >= context.Balance.RescueCommandCost;
            for (var i = 0; i < cards.Count; i++)
            {
                if (cards[i].Refresh(battle.RescueTimeLeft(cards[i].Unit), canAfford))
                {
                    expectedAllocationThisFrame = true;
                }
            }

            RefreshTopBar();
        }

        private void RecordAllocations(int count, long bytes)
        {
            measuredFrames++;

            // 전투 화면이 처음 그려지는 몇 프레임은 글자·그래픽 준비로 할당이 생기는 게 정상
            if (measuredFrames <= WarmUpFrames)
            {
                expectedAllocationThisFrame = true;
            }

            if (count == 0)
            {
                return;
            }

            if (expectedAllocationThisFrame)
            {
                framesWithExpectedAllocation++;
                return;
            }

            framesWithUnexpectedAllocation++;
            unexpectedAllocations += count;
            unexpectedBytes += bytes;
            if (count > maxUnexpectedInFrame)
            {
                maxUnexpectedInFrame = count;
            }

            if (bytes > maxUnexpectedBytesInFrame)
            {
                maxUnexpectedBytesInFrame = bytes;
            }
        }

        private void LogAllocationReport()
        {
            if (allocationCounter == null || !allocationCounter.IsAvailable || measuredFrames == 0)
            {
                return;
            }

            // 스파이크 기준: 예상 밖 할당이 있는 프레임이 1%를 넘거나, 한 프레임에 2KB 넘게 할당하면 "확인 필요".
            // (TextMeshProUGUI는 글자가 처음 길어질 때 내부 버퍼를 한 번 키운다 — 이런 작은 1회성 할당은 정상)
            var bytesMeasured = unexpectedAllocations == 0 || unexpectedBytes > 0;
            var frameRatio = (float)framesWithUnexpectedAllocation / measuredFrames;
            var spike = frameRatio > MaxUnexpectedFrameRatio ||
                        (bytesMeasured ? maxUnexpectedBytesInFrame > MaxBytesPerFrame : maxUnexpectedInFrame > MaxCountPerFrame);
            var verdict = spike ? "확인 필요" : "정상 (스파이크 없음)";
            var bytesText = bytesMeasured
                ? $"총 {unexpectedBytes}바이트, 한 프레임 최대 {maxUnexpectedBytesInFrame}바이트"
                : "바이트 측정 불가";
            Debug.Log($"[LastArk] 전투 화면 메모리 할당 측정: {verdict} — 측정 프레임 {measuredFrames}개, " +
                      $"예상 밖 할당 프레임 {framesWithUnexpectedAllocation}개 ({frameRatio * 100f:0.00}%, " +
                      $"총 {unexpectedAllocations}회, 한 프레임 최대 {maxUnexpectedInFrame}회, {bytesText}), " +
                      $"상태 변화·사건 기록·시간 글자로 인한 예상된 할당 프레임 {framesWithExpectedAllocation}개");
        }

        private void OnApplicationQuit()
        {
            if (session == null || session.IsResolved || context == null)
            {
                return;
            }

            battle.Retreat();
            context.Expedition.Finish(session);
            context.SaveGame();
            Debug.Log("[LastArk] 전투 도중 종료되어 후퇴로 처리하고 저장했습니다.");
        }

        private void OnDestroy()
        {
            foreach (var visual in visuals)
            {
                visual.Destroy();
            }
        }

        private void FinishBattle()
        {
            var result = context.Expedition.Finish(session);
            context.SaveGame(); // 영구 사망은 바로 저장한다
            LogAllocationReport();
            speedButton.interactable = false;
            retreatButton.interactable = false;
            resultPanel.Show(result, context.Clock.UtcNowSeconds, context.Database);
        }

        private void ReturnToArk()
        {
            context.ActiveBattle = null;
            ArkUiRoot.NextTab = ArkUiRoot.Tab.Expedition;
            SceneManager.LoadScene(SceneNames.Ark);
        }

        private void OnRescue(BattleUnit downed)
        {
            switch (battle.TryRescue(downed))
            {
                case CommandResult.Success:
                    AddLog($"{downed.Name}을(를) 구하라는 명령을 내렸습니다.");
                    break;
                case CommandResult.NotEnoughPoints:
                    AddLog("지휘 포인트가 부족합니다.");
                    break;
                case CommandResult.NoRescuer:
                    AddLog("구조하러 갈 수 있는 동료가 없습니다.");
                    break;
            }
        }

        private void OnRetreat()
        {
            if (battle.IsFinished)
            {
                return;
            }

            var downed = 0;
            foreach (var unit in battle.Allies)
            {
                if (unit.State == UnitState.Downed)
                {
                    downed++;
                }
            }

            var message = battle.Rules.Lethal && downed > 0
                ? $"지금 후퇴하면 쓰러져 있는 영웅 <b>{downed}명</b>은 남겨져 <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}><b>영구 사망</b></color>합니다.\n\n그래도 후퇴하시겠습니까?"
                : "후퇴하면 이번 전투는 실패로 끝납니다.\n서 있는 영웅은 무사히 돌아옵니다.\n\n후퇴하시겠습니까?";
            confirmDialog.Show(message, "후퇴", () => battle.Retreat());
        }

        private void OnSpeed()
        {
            speedIndex = (speedIndex + 1) % Speeds.Length;
            UiFactory.SetButtonLabel(speedButton, SpeedLabels[speedIndex]);
        }

        private void ProcessEvents()
        {
            var events = battle.StepEvents;
            for (var i = 0; i < events.Count; i++)
            {
                var e = events[i];
                switch (e.Type)
                {
                    case BattleEventType.Downed:
                        AddLog($"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>{battle.Units[e.Target].Name} 쓰러짐!</color>");
                        break;
                    case BattleEventType.Rescued:
                        AddLog($"{battle.Units[e.Source].Name}이(가) {battle.Units[e.Target].Name}을(를) 구해 냈습니다.");
                        break;
                    case BattleEventType.Died:
                        AddLog($"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}><b>{battle.Units[e.Target].Name} 전사</b></color>");
                        break;
                    case BattleEventType.Killed:
                        AddLog(battle.Units[e.Target].IsBoss
                            ? $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}><b>{battle.Units[e.Target].Name} 토벌!</b></color>"
                            : $"{battle.Units[e.Target].Name} 처치");
                        break;
                    case BattleEventType.Enraged:
                        AddLog($"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}><b>{battle.Units[e.Source].Name}이(가) 분노했다!</b> 공격이 거세집니다.</color>");
                        break;
                }
            }
        }

        private void AddLog(string line)
        {
            expectedAllocationThisFrame = true;
            // 가장 오래된 줄을 밀어내고 새 줄을 넣는다 (일이 생길 때만 문자열을 만든다)
            if (logCount < LogLines)
            {
                logLines[logCount++] = line;
            }
            else
            {
                for (var i = 1; i < LogLines; i++)
                {
                    logLines[i - 1] = logLines[i];
                }

                logLines[LogLines - 1] = line;
            }

            logBuilder.Clear();
            for (var i = 0; i < logCount; i++)
            {
                logBuilder.AppendLine(logLines[i]);
            }

            logText.text = logBuilder.ToString();
        }

        private void RefreshTopBar()
        {
            var timeLeft = Mathf.Max(0, Mathf.CeilToInt(context.Balance.BattleTimeLimitSeconds - battle.Time));
            if (timeLeft != shownTimeLeft)
            {
                shownTimeLeft = timeLeft;
                expectedAllocationThisFrame = true;
                timeText.text = $"남은 시간 {timeLeft / 60}:{timeLeft % 60:00}"; // 1초에 한 번만 바뀐다
            }

            var points = Mathf.FloorToInt(battle.CommandPoints);
            if (points != shownPoints)
            {
                shownPoints = points;
                pointsText.SetText("지휘 포인트 {0} / {1}", (float)points, (float)context.Balance.CommandPointsMax);
            }
        }

        private void SetupCamera()
        {
            battleCamera = Camera.main;
            if (battleCamera == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                battleCamera = go.AddComponent<Camera>();
            }

            // 2.5D 쿼터뷰: 앞쪽 위에서 비스듬히 내려다본다. 아래 카드 영역만큼 전장을 조금 위로 올린다
            battleCamera.transform.position = new Vector3(0f, 13f, -12f);
            battleCamera.transform.LookAt(new Vector3(0f, 0f, -1.8f));
            battleCamera.fieldOfView = 42f;
            battleCamera.clearFlags = CameraClearFlags.SolidColor;
            battleCamera.backgroundColor = new Color(0.08f, 0.08f, 0.1f);
        }

        private static void BuildGround(Transform world)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            Destroy(ground.GetComponent<Collider>());
            ground.transform.SetParent(world, false);
            ground.transform.localScale = new Vector3(2.2f, 1f, 1.4f); // 22 × 14
            ground.GetComponent<Renderer>().material.color = new Color(0.22f, 0.21f, 0.2f);
        }

        private RectTransform BuildCanvas()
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
            var root = (RectTransform)canvasObject.transform;

            barLayer = UiFactory.CreateRect("Bars", root);
            UiFactory.Stretch(barLayer);
            return root;
        }

        private void BuildTopBar(RectTransform canvas)
        {
            var bar = ui.Panel("TopBar", canvas, new Color(0.1f, 0.1f, 0.13f, 0.9f)).rectTransform;
            UiFactory.Place(bar, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -90f), Vector2.zero);

            var stage = session.Stage;
            var danger = battle.Rules.Lethal
                ? $"  <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}>위험 · 영구 사망 있음</color>"
                : $"  <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.TextDim)}>안전</color>";
            var stageText = ui.Text("Stage", bar, $"<b>{stage.StageNumber}단계 · {stage.DisplayName}</b><size=22>{danger}</size>",
                UiTheme.FontBody, UiTheme.Accent);
            UiFactory.Place(stageText.rectTransform, Vector2.zero, new Vector2(0.4f, 1f), new Vector2(30f, 0f), Vector2.zero);

            timeText = ui.Text("Time", bar, "", UiTheme.FontBody, UiTheme.Text, TextAlignmentOptions.Center);
            UiFactory.Place(timeText.rectTransform, new Vector2(0.4f, 0f), new Vector2(0.55f, 1f), Vector2.zero, Vector2.zero);

            pointsText = ui.Text("Points", bar, "", UiTheme.FontBody, UiTheme.Accent, TextAlignmentOptions.Center);
            UiFactory.Place(pointsText.rectTransform, new Vector2(0.55f, 0f), new Vector2(0.72f, 1f), Vector2.zero, Vector2.zero);

            speedButton = ui.Button("Speed", bar, SpeedLabels[0], UiTheme.FontSmall, OnSpeed);
            UiFactory.PlaceTopRight((RectTransform)speedButton.transform, 260f, 15f, 200f, 60f);

            retreatButton = ui.Button("Retreat", bar, "후퇴", UiTheme.FontBody, OnRetreat, UiTheme.Danger);
            UiFactory.PlaceTopRight((RectTransform)retreatButton.transform, 30f, 15f, 210f, 60f);
        }

        private void BuildCards(RectTransform canvas)
        {
            var row = UiFactory.CreateRect("HeroCards", canvas);
            UiFactory.Place(row, Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 16f),
                new Vector2(0f, 16f + BattleHeroCard.Height));
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 16f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            foreach (var unit in battle.Allies)
            {
                if (unit.IsHero)
                {
                    cards.Add(new BattleHeroCard(unit, row, ui, battle.Rules.Lethal, context.Balance.RescueCommandCost,
                        OnRescue));
                }
            }
        }

        private void BuildLog(RectTransform canvas)
        {
            var panel = ui.Panel("Log", canvas, new Color(0f, 0f, 0f, 0.45f)).rectTransform;
            UiFactory.PlaceTopRight(panel, 20f, 110f, 520f, 250f);
            logText = ui.Text("Text", panel, "", UiTheme.FontSmall, UiTheme.Text, TextAlignmentOptions.BottomLeft);
            UiFactory.Stretch(logText.rectTransform, 16f, 10f, 16f, 10f);
        }
    }
}
