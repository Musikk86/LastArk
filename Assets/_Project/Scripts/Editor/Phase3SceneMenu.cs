using System.Linq;
using LastArk.Core;
using LastArk.Presentation.Battle;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastArk.EditorTools
{
    /// <summary>
    /// 메뉴 LastArk > Phase 3 전투 화면 설정
    /// Battle Scene에 BattleRoot(BattleSceneRoot)를 배치하고 한글 글꼴을 연결한다. 카메라가 없으면 만든다.
    /// Build Settings에 Battle Scene이 없으면 추가한다. 여러 번 실행해도 안전하다.
    /// </summary>
    public static class Phase3SceneMenu
    {
        private const string FontAssetPath = "Assets/_Project/Art/Fonts/NotoSansKR SDF.asset";
        private const string BattleScenePath = ProjectSetupMenu.ScenesFolder + "/" + SceneNames.Battle + ".unity";

        [MenuItem("LastArk/Phase 3 전투 화면 설정", priority = 4)]
        public static void Setup()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (fontAsset == null)
            {
                Debug.LogError("[LastArk] 한글 글꼴 에셋이 없습니다. 먼저 LastArk > Phase 2 화면 설정을 실행해 주세요.");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BattleScenePath) == null)
            {
                Debug.LogError($"[LastArk] {BattleScenePath}이(가) 없습니다. 먼저 LastArk > 프로젝트 초기 설정을 실행해 주세요.");
                return;
            }

            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            var root = Object.FindAnyObjectByType<BattleSceneRoot>();
            if (root == null)
            {
                root = new GameObject("BattleRoot").AddComponent<BattleSceneRoot>();
            }

            var serialized = new SerializedObject(root);
            serialized.FindProperty("font").objectReferenceValue = fontAsset;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var createdCamera = false;
            if (Object.FindAnyObjectByType<Camera>() == null)
            {
                var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
                cameraObject.AddComponent<Camera>();
                createdCamera = true;
            }

            var createdLight = false;
            if (Object.FindAnyObjectByType<Light>() == null)
            {
                var lightObject = new GameObject("Directional Light");
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                createdLight = true;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            var addedToBuild = false;
            if (EditorBuildSettings.scenes.All(s => s.path != BattleScenePath))
            {
                EditorBuildSettings.scenes = EditorBuildSettings.scenes
                    .Append(new EditorBuildSettingsScene(BattleScenePath, true)).ToArray();
                addedToBuild = true;
            }

            Debug.Log($"[LastArk] Phase 3 전투 화면 설정 완료: Battle Scene에 BattleRoot 배치, 글꼴 연결 ({fontAsset.name})" +
                      (createdCamera ? ", 카메라 생성" : "") + (createdLight ? ", 조명 생성" : "") +
                      (addedToBuild ? ", Build Settings에 추가" : ""));
        }
    }
}
