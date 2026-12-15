using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Presentation.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastArk.EditorTools
{
    /// <summary>
    /// 메뉴 [LastArk > Phase 1 설정 실행]
    /// Phase 1에 필요한 폴더, 데이터 에셋, Scene(Boot/Ark/Battle), 빌드 Scene 목록, 화면 방향을 한 번에 설정한다.
    /// 이미 있는 파일은 덮어쓰지 않으므로 여러 번 실행해도 안전하다.
    /// </summary>
    public static class ProjectSetupMenu
    {
        public const string ScenesFolder = "Assets/_Project/Scenes";
        public const string BootScenePath = ScenesFolder + "/" + SceneNames.Boot + ".unity";
        private const string ArkScenePath = ScenesFolder + "/" + SceneNames.Ark + ".unity";
        private const string BattleScenePath = ScenesFolder + "/" + SceneNames.Battle + ".unity";
        private const string DatabasePath = "Assets/_Project/GameData/GameDatabase.asset";
        private const string BalancePath = "Assets/_Project/GameData/Balance/BalanceConfig.asset";

        [MenuItem("LastArk/Phase 1 설정 실행", priority = 0)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EnsureFolder("Assets/_Project/Scenes");
            EnsureFolder("Assets/_Project/GameData/Balance");

            var database = LoadOrCreateAsset<GameDatabase>(DatabasePath);
            var balance = LoadOrCreateAsset<BalanceConfig>(BalancePath);

            CreateBootSceneIfMissing(database, balance);
            CreateSimpleSceneIfMissing(ArkScenePath, typeof(ArkDebugView), "ArkDebug");
            CreateSimpleSceneIfMissing(BattleScenePath, null, null);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootScenePath, true),
                new EditorBuildSettingsScene(ArkScenePath, true),
                new EditorBuildSettingsScene(BattleScenePath, true)
            };

            ApplyPlayerSettings();
            AssetDatabase.SaveAssets();

            EditorSceneManager.OpenScene(BootScenePath);
            PlayModeStartScene.Apply();
            Debug.Log("[LastArk] Phase 1 설정 완료: Boot/Ark/Battle Scene, GameDatabase, BalanceConfig, 가로 화면");
        }

        private static void CreateBootSceneIfMissing(GameDatabase database, BalanceConfig balance)
        {
            if (AssetExists(BootScenePath))
            {
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootObject = new GameObject("GameBootstrap");
            var bootstrap = bootObject.AddComponent<GameBootstrap>();

            var serialized = new SerializedObject(bootstrap);
            serialized.FindProperty("database").objectReferenceValue = database;
            serialized.FindProperty("balance").objectReferenceValue = balance;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, BootScenePath);
        }

        private static void CreateSimpleSceneIfMissing(string path, System.Type componentType, string objectName)
        {
            if (AssetExists(path))
            {
                return;
            }

            // 카메라와 조명이 포함된 기본 Scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            if (componentType != null)
            {
                new GameObject(objectName).AddComponent(componentType);
            }

            EditorSceneManager.SaveScene(scene, path);
        }

        private static void ApplyPlayerSettings()
        {
            PlayerSettings.productName = "LAST ARK";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
        }

        private static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static bool AssetExists(string path)
        {
            return !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets));
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parts = path.Split('/');
            var current = parts[0];
            var stack = new List<string>(parts);
            stack.RemoveAt(0);
            foreach (var part in stack)
            {
                var next = current + "/" + part;
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, part);
                }

                current = next;
            }
        }
    }
}
