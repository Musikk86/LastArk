using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using LastArk.Systems.Summon;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// 개발 확인용 임시 화면 (Phase 1~2). 저장·소환·은퇴가 동작하는지 눈으로 확인한다.
    /// 실제 화면(Phase 2 3단계)이 만들어지면 삭제한다.
    /// </summary>
    public sealed class ArkDebugView : MonoBehaviour
    {
        private GUIStyle labelStyle;
        private GUIStyle smallStyle;
        private GUIStyle buttonStyle;
        private Vector2 heroScroll;
        private Vector2 hallScroll;
        private string message = "";
        private string pendingRetireId;

        private void Awake()
        {
            // Boot를 거치지 않고 실행된 경우(빌드에서 Scene 순서가 잘못된 경우 등) Boot부터 다시 시작한다.
            if (GameContext.Current == null)
            {
                SceneManager.LoadScene(SceneNames.Boot);
            }
        }

        private void OnGUI()
        {
            var context = GameContext.Current;
            if (context?.Save == null || context.Summon == null)
            {
                return;
            }

            labelStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 22 };
            smallStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 18 };
            buttonStyle ??= new GUIStyle(GUI.skin.button) { fontSize = 20 };

            DrawStatusAndButtons(context);
            DrawHeroList(context);
        }

        private void DrawStatusAndButtons(GameContext context)
        {
            var save = context.Save;
            var player = save.player;

            GUILayout.BeginArea(new Rect(30, 30, 560, Screen.height - 60));
            GUILayout.Label("LAST ARK - 개발 확인 화면 (Phase 2)", labelStyle);
            GUILayout.Label($"불러오기 결과: {context.LastLoadResult}", smallStyle);
            GUILayout.Label($"소환석 {player.GetResource(ResourceIds.SummonStone)}  /  승급석 {player.GetResource(ResourceIds.AscensionStone)}  /  골드 {player.GetResource(ResourceIds.Gold)}", labelStyle);
            GUILayout.Label($"영웅 {save.heroes.Count} / {context.Summon.HeroCap}명 (거점 Lv{save.baseData.baseLevel})", labelStyle);
            GUILayout.Label($"명예의 전당 {save.hallOfFame.Count}명  /  누적 소환 {player.totalSummons}회", labelStyle);
            GUILayout.Space(10);

            if (Button("소환석 +10"))
            {
                player.AddResource(ResourceIds.SummonStone, 10);
                message = "소환석 10개를 받았습니다.";
            }

            if (Button($"1회 소환 (소환석 {context.Summon.CostFor(1)})"))
            {
                DoSummon(context, 1);
            }

            var multi = context.Balance.MultiSummonCount;
            if (Button($"{multi}회 소환 (소환석 {context.Summon.CostFor(multi)})"))
            {
                DoSummon(context, multi);
            }

            if (Button("Save now"))
            {
                context.SaveGame();
                message = "저장했습니다.";
            }

            if (Button("Open save folder"))
            {
                Application.OpenURL("file:///" + System.IO.Path.Combine(Application.persistentDataPath, "save"));
            }

            GUILayout.Space(10);
            GUILayout.Label(message, smallStyle);

            GUILayout.Space(10);
            GUILayout.Label("명예의 전당", labelStyle);
            hallScroll = GUILayout.BeginScrollView(hallScroll);
            for (var i = save.hallOfFame.Count - 1; i >= 0; i--)
            {
                var entry = save.hallOfFame[i];
                var time = System.DateTimeOffset.FromUnixTimeSeconds(entry.retiredAtUtc).ToLocalTime();
                GUILayout.Label($"{Stars(entry.hero.birthStar)} {entry.hero.name}  (은퇴 {time:MM-dd HH:mm})", smallStyle);
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void DrawHeroList(GameContext context)
        {
            var save = context.Save;
            GUILayout.BeginArea(new Rect(620, 30, Screen.width - 650, Screen.height - 60));
            GUILayout.Label("보유 영웅", labelStyle);
            heroScroll = GUILayout.BeginScrollView(heroScroll);

            // 은퇴하면 목록이 바뀌므로 뒤에서부터 그린다 (최근 소환이 위)
            for (var i = save.heroes.Count - 1; i >= 0; i--)
            {
                var hero = save.heroes[i];
                var power = StatCalculator.Calculate(hero, context.Balance).Power;

                GUILayout.BeginHorizontal();
                GUILayout.Label(
                    $"{Stars(hero.birthStar)} {hero.name}  |  {NameOf<OriginDef>(context, hero.originId)} · {NameOf<JobDef>(context, hero.jobId)}  |  잠재력 {hero.potential}  |  전투력 {power}",
                    smallStyle, GUILayout.ExpandWidth(true));

                if (pendingRetireId == hero.id)
                {
                    if (GUILayout.Button($"확인 (승급석 +{context.Retirement.RewardFor(hero)})", buttonStyle, GUILayout.Width(240)))
                    {
                        DoRetire(context, hero.id);
                    }

                    if (GUILayout.Button("취소", buttonStyle, GUILayout.Width(90)))
                    {
                        pendingRetireId = null;
                        GUIUtility.ExitGUI();
                    }
                }
                else if (GUILayout.Button("은퇴", buttonStyle, GUILayout.Width(90)))
                {
                    pendingRetireId = hero.id;
                    GUIUtility.ExitGUI();
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void DoSummon(GameContext context, int count)
        {
            var result = context.Summon.Summon(count);
            switch (result.Status)
            {
                case SummonStatus.Success:
                    context.SaveGame(); // 소환 결과는 바로 저장한다
                    message = count == 1
                        ? $"소환 성공: {Stars(result.Heroes[0].birthStar)} {result.Heroes[0].name}"
                        : $"{count}명 소환 성공 (3성 {CountStar(result, 3)}명, 2성 {CountStar(result, 2)}명, 1성 {CountStar(result, 1)}명)";
                    break;
                case SummonStatus.NotEnoughStones:
                    message = $"소환석이 부족합니다. (필요 {result.Required}, 보유 {result.Available})";
                    break;
                case SummonStatus.HeroCapReached:
                    message = $"보유 한도가 찼습니다. (빈자리 {result.Available}명) 영웅을 은퇴시켜 자리를 만드세요.";
                    break;
                default:
                    message = $"소환 실패: {result.Status}";
                    break;
            }

            // 영웅 목록이 바뀌었으므로 이번 프레임 그리기를 중단한다 (OnGUI 배치 오류 방지)
            GUIUtility.ExitGUI();
        }

        private void DoRetire(GameContext context, string heroId)
        {
            pendingRetireId = null;
            if (context.Retirement.Retire(heroId, out var entry) == RetireStatus.Success)
            {
                context.SaveGame(); // 은퇴는 되돌릴 수 없으므로 바로 저장한다
                message = $"{entry.hero.name}이(가) 은퇴해 명예의 전당에 올랐습니다. 승급석 +{context.Retirement.RewardFor(entry.hero)}";
            }
            else
            {
                message = "은퇴할 수 없는 영웅입니다.";
            }

            GUIUtility.ExitGUI();
        }

        private bool Button(string text)
        {
            return GUILayout.Button(text, buttonStyle, GUILayout.Width(400), GUILayout.Height(44));
        }

        private static int CountStar(SummonResult result, int star)
        {
            var count = 0;
            foreach (var hero in result.Heroes)
            {
                if (hero.birthStar == star)
                {
                    count++;
                }
            }

            return count;
        }

        private static string Stars(int count)
        {
            return new string('★', Mathf.Max(0, count));
        }

        private static string NameOf<T>(GameContext context, string id) where T : DefinitionBase
        {
            return context.Database.TryGet<T>(id, out var definition) ? definition.DisplayName : id;
        }
    }
}
