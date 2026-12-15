using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// 코드로 UI 부품(패널, 글자, 버튼, 스크롤 목록)을 만드는 도구.
    /// MVP 단계에서는 프리팹 대신 코드로 화면을 만들어, 에디터에서 연결할 항목을 최소화한다.
    /// </summary>
    public sealed class UiFactory
    {
        private const int UiLayer = 5;
        private readonly TMP_FontAsset font;

        public UiFactory(TMP_FontAsset font)
        {
            this.font = font;
        }

        public static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = UiLayer };
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        /// <summary>부모를 가득 채우고 가장자리 여백을 둔다.</summary>
        public static void Stretch(RectTransform rect, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        /// <summary>부모 기준 비율(anchor)과 픽셀 여백(offset)으로 위치를 정한다.</summary>
        public static void Place(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin,
            Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        /// <summary>위쪽 왼쪽 기준으로 고정 크기 배치.</summary>
        public static void PlaceTopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        /// <summary>위쪽 오른쪽 기준으로 고정 크기 배치.</summary>
        public static void PlaceTopRight(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        /// <summary>아래쪽 오른쪽 기준으로 고정 크기 배치.</summary>
        public static void PlaceBottomRight(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(-x, y);
            rect.sizeDelta = new Vector2(width, height);
        }

        public static void SetHeight(Component component, float height)
        {
            // Unity 오브젝트는 ?? 연산자로 null 확인을 하면 안 된다 (에디터의 "가짜 null")
            if (!component.TryGetComponent<LayoutElement>(out var element))
            {
                element = component.gameObject.AddComponent<LayoutElement>();
            }

            element.minHeight = height;
            element.preferredHeight = height;
        }

        public static void ClearChildren(Transform parent)
        {
            for (var i = parent.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(parent.GetChild(i).gameObject);
            }
        }

        public Image Panel(string name, Transform parent, Color color)
        {
            var image = CreateRect(name, parent).gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        public TextMeshProUGUI Text(string name, Transform parent, string text, float size, Color color,
            TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft)
        {
            var label = CreateRect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                label.font = font;
            }

            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.richText = true;
            return label;
        }

        public Button Button(string name, Transform parent, string label, float size, UnityAction onClick,
            Color? color = null, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var image = Panel(name, parent, color ?? UiTheme.Button);
            var button = image.gameObject.AddComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
            button.colors = colors;
            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            var text = Text("Label", image.transform, label, size, UiTheme.Text, alignment);
            Stretch(text.rectTransform, 16f, 4f, 16f, 4f);
            return button;
        }

        public static void SetButtonLabel(Button button, string label)
        {
            button.GetComponentInChildren<TextMeshProUGUI>().text = label;
        }

        public static void SetButtonColor(Button button, Color color)
        {
            ((Image)button.targetGraphic).color = color;
        }

        /// <summary>세로 스크롤 목록. 반환값(content)에 항목을 추가하면 위에서부터 쌓인다.</summary>
        public RectTransform ScrollList(string name, Transform parent, float spacing)
        {
            var root = Panel(name, parent, new Color(0f, 0f, 0f, 0f)); // 투명하지만 드래그를 받는다
            var scroll = root.gameObject.AddComponent<ScrollRect>();

            var viewport = CreateRect("Viewport", root.transform);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = CreateRect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = Vector2.zero;

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.horizontal = false;
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            return content;
        }

        /// <summary>격자 스크롤 목록 (카드 나열용).</summary>
        public RectTransform ScrollGrid(string name, Transform parent, Vector2 cellSize, float spacing)
        {
            var content = ScrollList(name, parent, spacing);
            Object.DestroyImmediate(content.GetComponent<VerticalLayoutGroup>());
            var grid = content.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = cellSize;
            grid.spacing = new Vector2(spacing, spacing);
            return content;
        }
    }
}
