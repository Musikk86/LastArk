using UnityEditor;
using UnityEditor.SceneManagement;

namespace LastArk.EditorTools
{
    /// <summary>
    /// 에디터에서 어떤 Scene을 열어 두고 Play를 눌러도 항상 Boot Scene부터 시작하게 한다.
    /// (저장 불러오기와 GameContext 생성이 Boot에서 이루어지기 때문)
    /// </summary>
    [InitializeOnLoad]
    public static class PlayModeStartScene
    {
        static PlayModeStartScene()
        {
            EditorApplication.delayCall += Apply;
        }

        public static void Apply()
        {
            EditorSceneManager.playModeStartScene =
                AssetDatabase.LoadAssetAtPath<SceneAsset>(ProjectSetupMenu.BootScenePath);
        }
    }
}
