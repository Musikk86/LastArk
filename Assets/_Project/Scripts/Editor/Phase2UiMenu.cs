using LastArk.Core;
using LastArk.Presentation.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace LastArk.EditorTools
{
    /// <summary>
    /// 메뉴 LastArk > Phase 2 화면 설정
    /// 1) Assets/_Project/Art/Fonts 의 한글 글꼴(.ttf/.otf)로 TextMeshPro 글꼴 에셋을 만든다 (이미 있으면 그대로 사용)
    /// 2) Ark Scene에서 임시 확인 화면(ArkDebugView 오브젝트)을 빼고 ArkUI(ArkUiRoot)를 배치해 글꼴을 연결한다
    /// 여러 번 실행해도 안전하다.
    /// </summary>
    public static class Phase2UiMenu
    {
        private const string FontsFolder = "Assets/_Project/Art/Fonts";
        private const string FontAssetPath = FontsFolder + "/NotoSansKR SDF.asset";
        private const string ArkScenePath = ProjectSetupMenu.ScenesFolder + "/" + SceneNames.Ark + ".unity";

        [MenuItem("LastArk/Phase 2 화면 설정", priority = 3)]
        public static void Setup()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var fontAsset = EnsureFontAsset();
            if (fontAsset == null)
            {
                return;
            }

            var scene = EditorSceneManager.OpenScene(ArkScenePath, OpenSceneMode.Single);

            // Scene을 열면 쓰이지 않는 에셋이 메모리에서 내려가므로 글꼴을 다시 불러온다
            fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (fontAsset == null)
            {
                Debug.LogError($"[LastArk] 글꼴 에셋을 불러오지 못했습니다: {FontAssetPath}");
                return;
            }

            var removed = 0;
            foreach (var debugView in Object.FindObjectsByType<ArkDebugView>(FindObjectsInactive.Include))
            {
                Object.DestroyImmediate(debugView.gameObject);
                removed++;
            }

            var root = Object.FindAnyObjectByType<ArkUiRoot>();
            if (root == null)
            {
                root = new GameObject("ArkUI").AddComponent<ArkUiRoot>();
            }

            var fontName = fontAsset.name;
            var serialized = new SerializedObject(root);
            serialized.FindProperty("font").objectReferenceValue = fontAsset;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[LastArk] Phase 2 화면 설정 완료: Ark Scene에 ArkUI 배치, 글꼴 연결 ({fontName}), 임시 확인 화면 {removed}개 제거");
        }

        private static TMP_FontAsset EnsureFontAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (existing != null)
            {
                return existing;
            }

            if (Shader.Find("TextMeshPro/Distance Field") == null)
            {
                Debug.LogError("[LastArk] TextMeshPro 기본 리소스가 없습니다. 메뉴 Window > TextMeshPro > Import TMP Essential Resources를 먼저 실행해 주세요.");
                return null;
            }

            var fontPath = FindFontFile();
            if (fontPath == null)
            {
                Debug.LogError($"[LastArk] 한글 글꼴 파일이 없습니다. Noto Sans KR의 NotoSansKR-Regular.ttf를 {FontsFolder} 폴더에 넣은 뒤 다시 실행해 주세요.");
                return null;
            }

            var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            // 동적(Dynamic) 글꼴: 화면에 처음 나오는 글자를 그때그때 아틀라스에 추가한다 (한글 1만여 자를 미리 굽지 않아도 됨)
            var fontAsset = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048,
                AtlasPopulationMode.Dynamic, true);
            if (fontAsset == null)
            {
                Debug.LogError($"[LastArk] 글꼴 에셋을 만들지 못했습니다: {fontPath}");
                return null;
            }

            fontAsset.name = "NotoSansKR SDF";
            AssetDatabase.CreateAsset(fontAsset, FontAssetPath);
            fontAsset.atlasTextures[0].name = "NotoSansKR SDF Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
            fontAsset.material.name = "NotoSansKR SDF Material";
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            AssetDatabase.SaveAssets();
            Debug.Log($"[LastArk] 한글 글꼴 에셋 생성: {FontAssetPath} (원본 {fontPath})");
            return fontAsset;
        }

        /// <summary>Fonts 폴더의 글꼴 중 "Regular"가 들어간 파일을 우선 고른다.</summary>
        private static string FindFontFile()
        {
            if (!AssetDatabase.IsValidFolder(FontsFolder))
            {
                return null;
            }

            string fallback = null;
            foreach (var guid in AssetDatabase.FindAssets("t:Font", new[] { FontsFolder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.IndexOf("Regular", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return path;
                }

                fallback ??= path;
            }

            return fallback;
        }
    }
}
