using UnityEngine;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// 임시 화면 색상·글자 크기. 다크 판타지 톤(어두운 바탕 + 금색 강조).
    /// UI 아트가 들어오면 이 값들을 교체한다.
    /// </summary>
    public static class UiTheme
    {
        public static readonly Color Background = new Color(0.07f, 0.07f, 0.09f);
        public static readonly Color Panel = new Color(0.12f, 0.12f, 0.15f);
        public static readonly Color PanelLight = new Color(0.17f, 0.17f, 0.21f);
        public static readonly Color Button = new Color(0.22f, 0.22f, 0.27f);
        public static readonly Color ButtonSelected = new Color(0.55f, 0.42f, 0.2f);
        public static readonly Color Accent = new Color(0.86f, 0.68f, 0.32f);
        public static readonly Color Danger = new Color(0.62f, 0.2f, 0.2f);
        public static readonly Color Text = new Color(0.93f, 0.91f, 0.86f);
        public static readonly Color TextDim = new Color(0.6f, 0.6f, 0.63f);
        public static readonly Color Overlay = new Color(0f, 0f, 0f, 0.65f);
        public static readonly Color HighlightCard = new Color(0.3f, 0.24f, 0.12f);

        public const float FontTitle = 40f;
        public const float FontLarge = 32f;
        public const float FontBody = 26f;
        public const float FontSmall = 22f;

        /// <summary>태생 등급별 별 색 (1성 회색 ~ 5성 붉은 금색).</summary>
        public static Color StarColor(int star)
        {
            switch (star)
            {
                case 1: return new Color(0.75f, 0.75f, 0.75f);
                case 2: return new Color(0.45f, 0.7f, 1f);
                case 3: return new Color(1f, 0.8f, 0.3f);
                case 4: return new Color(0.8f, 0.5f, 1f);
                default: return new Color(1f, 0.45f, 0.3f);
            }
        }
    }
}
