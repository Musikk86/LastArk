using System;
using LastArk.Presentation.UI;
using LastArk.Systems.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastArk.Presentation.Battle
{
    /// <summary>
    /// 전투 화면 아래쪽의 아군 영웅 카드: 이름, HP바, 상태, 구조 버튼.
    /// 구조 버튼은 위험 전투에서 영웅이 쓰러졌을 때만 보인다 (안전 전투에서는 죽지 않으므로 필요 없음).
    /// </summary>
    public sealed class BattleHeroCard
    {
        public const float Width = 300f;
        public const float Height = 170f;

        private readonly RectTransform hpFill;
        private readonly TextMeshProUGUI hpText;
        private readonly TextMeshProUGUI statusText;
        private readonly Button rescueButton;
        private readonly Image background;
        private readonly bool lethal;

        private float shownRatio = -1f;
        private int shownHp = -1;
        private int shownSeconds = -1;
        private UnitState shownState = (UnitState)(-1);
        private bool shownRescuing;
        private bool shownCanAfford = true;
        private bool shownGoingToRescue;

        public BattleHeroCard(BattleUnit unit, RectTransform parent, UiFactory ui, bool lethal, int rescueCost,
            Action<BattleUnit> onRescue)
        {
            Unit = unit;
            this.lethal = lethal;
            background = ui.Panel("Card_" + unit.Name, parent, UiTheme.PanelLight);
            var rect = background.rectTransform;
            rect.sizeDelta = new Vector2(Width, Height);

            var name = ui.Text("Name", rect, $"<b>{unit.Name}</b>", UiTheme.FontSmall, UiTheme.Text);
            UiFactory.PlaceTopLeft(name.rectTransform, 14f, 8f, Width - 28f, 34f);

            var hpBack = ui.Panel("HpBack", rect, new Color(0f, 0f, 0f, 0.6f)).rectTransform;
            UiFactory.PlaceTopLeft(hpBack, 14f, 48f, Width - 28f, 22f);
            hpFill = ui.Panel("HpFill", hpBack, new Color(0.35f, 0.8f, 0.4f)).rectTransform;
            hpFill.anchorMin = Vector2.zero;
            hpFill.anchorMax = Vector2.one;
            hpFill.offsetMin = new Vector2(2f, 2f);
            hpFill.offsetMax = new Vector2(-2f, -2f);
            hpText = ui.Text("HpText", hpBack, "", 18f, UiTheme.Text, TextAlignmentOptions.Center);
            UiFactory.Stretch(hpText.rectTransform);

            statusText = ui.Text("Status", rect, "", UiTheme.FontSmall, UiTheme.TextDim);
            UiFactory.PlaceTopLeft(statusText.rectTransform, 14f, 76f, Width - 28f, 32f);

            rescueButton = ui.Button("Rescue", rect, $"구조 (지휘 {rescueCost})", UiTheme.FontSmall,
                () => onRescue(Unit), UiTheme.Danger);
            UiFactory.PlaceTopLeft((RectTransform)rescueButton.transform, 14f, 114f, Width - 28f, 46f);
            rescueButton.gameObject.SetActive(false);
        }

        public BattleUnit Unit { get; }

        public RectTransform Rect => background.rectTransform;

        /// <summary>값이 바뀔 때만 글자를 고친다. 상태 문구가 바뀌었으면 true (메모리 측정에서 "예상된 할당").</summary>
        public bool Refresh(float rescueTimeLeft, bool canAffordRescue)
        {
            var ratio = Unit.HpRatio;
            if (!Mathf.Approximately(ratio, shownRatio))
            {
                shownRatio = ratio;
                hpFill.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
            }

            if (Unit.Hp != shownHp)
            {
                shownHp = Unit.Hp;
                // SetText(형식, 숫자)는 문자열을 새로 만들지 않는다. 정수는 float로 넘겨야 함수가 하나로 정해진다
                hpText.SetText("{0} / {1}", (float)Unit.Hp, (float)Unit.MaxHp);
            }

            var rescuing = Unit.RescuedBy != null;
            var goingToRescue = Unit.RescueTarget != null;
            var seconds = Unit.State == UnitState.Downed ? Mathf.CeilToInt(rescueTimeLeft) : 0;
            if (Unit.State == shownState && seconds == shownSeconds && rescuing == shownRescuing &&
                canAffordRescue == shownCanAfford && goingToRescue == shownGoingToRescue)
            {
                return false;
            }

            shownGoingToRescue = goingToRescue;
            shownState = Unit.State;
            shownSeconds = seconds;
            shownRescuing = rescuing;
            shownCanAfford = canAffordRescue;

            var showRescue = lethal && Unit.State == UnitState.Downed && !rescuing;
            rescueButton.gameObject.SetActive(showRescue);
            rescueButton.interactable = canAffordRescue;

            switch (Unit.State)
            {
                case UnitState.Active:
                    background.color = UiTheme.PanelLight;
                    statusText.color = UiTheme.TextDim;
                    statusText.text = Unit.RescueTarget != null ? "동료를 구하러 가는 중" : "전투 중";
                    break;
                case UnitState.Downed:
                    background.color = new Color(0.3f, 0.16f, 0.16f);
                    statusText.color = UiTheme.Accent;
                    if (!lethal)
                    {
                        statusText.text = "쓰러짐 (경상)";
                    }
                    else if (rescuing)
                    {
                        statusText.SetText("쓰러짐 · 구조 오는 중 {0}초", (float)seconds);
                    }
                    else
                    {
                        statusText.SetText("쓰러짐 · 구조 가능 {0}초", (float)seconds);
                    }

                    break;
                case UnitState.Rescued:
                    background.color = UiTheme.Panel;
                    statusText.color = UiTheme.TextDim;
                    statusText.text = "구조됨 · 전장 이탈";
                    break;
                case UnitState.Dead:
                    background.color = new Color(0.12f, 0.05f, 0.05f);
                    statusText.color = UiTheme.Danger;
                    statusText.text = "전사";
                    break;
            }

            return true;
        }
    }
}
