using LastArk.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// Phase 1 확인용 임시 화면. 저장/불러오기가 동작하는지 눈으로 확인한다.
    /// 실제 거점 UI가 만들어지면(Phase 2 이후) 삭제한다.
    /// </summary>
    public sealed class ArkDebugView : MonoBehaviour
    {
        private const string GoldId = "gold";

        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;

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
            if (context?.Save == null)
            {
                return;
            }

            labelStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 24 };
            buttonStyle ??= new GUIStyle(GUI.skin.button) { fontSize = 22 };

            var save = context.Save;
            GUILayout.BeginArea(new Rect(40, 40, 900, 700));
            GUILayout.Label("LAST ARK - Phase 1 Debug", labelStyle);
            GUILayout.Label($"Load result: {context.LastLoadResult}", labelStyle);
            GUILayout.Label($"Boot count: {save.player.bootCount}", labelStyle);
            GUILayout.Label($"Gold: {save.player.GetResource(GoldId)}", labelStyle);
            GUILayout.Label($"Base level: {save.baseData.baseLevel}  /  Hero cap: {context.Balance.GetHeroCap(save.baseData.baseLevel)}", labelStyle);
            GUILayout.Label($"Saved at (UTC): {System.DateTimeOffset.FromUnixTimeSeconds(save.savedAtUtc):yyyy-MM-dd HH:mm:ss}", labelStyle);
            GUILayout.Space(20);

            if (GUILayout.Button("+100 Gold", buttonStyle, GUILayout.Width(400), GUILayout.Height(50)))
            {
                save.player.AddResource(GoldId, 100);
            }

            if (GUILayout.Button("Save now", buttonStyle, GUILayout.Width(400), GUILayout.Height(50)))
            {
                context.SaveGame();
            }

            if (GUILayout.Button("Open save folder", buttonStyle, GUILayout.Width(400), GUILayout.Height(50)))
            {
                Application.OpenURL("file:///" + System.IO.Path.Combine(Application.persistentDataPath, "save"));
            }

            GUILayout.EndArea();
        }
    }
}
