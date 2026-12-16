using LastArk.Data.Definitions;
using LastArk.Presentation.UI;
using LastArk.Systems.Combat;
using TMPro;
using UnityEngine;

namespace LastArk.Presentation.Battle
{
    /// <summary>
    /// 전투 유닛 하나의 화면 표시: 캡슐(역할별 색) + 머리 위 HP바 + 쓰러졌을 때 남은 구조 시간.
    /// 임시 그래픽 (ROADMAP Phase 3: 캡슐 + 색상 + HP바). 캐릭터 모델이 생기면 이 클래스만 바꾼다.
    /// 매 프레임 호출되므로 값이 바뀔 때만 글자를 다시 쓴다 (메모리 할당 최소화).
    /// </summary>
    public sealed class BattleUnitVisual
    {
        private const float SmoothSpeed = 12f;
        private const float BarHeightAboveGround = 2.3f;
        private static readonly Color DownedColor = new Color(0.35f, 0.35f, 0.38f);
        private static readonly Color DeadColor = new Color(0.25f, 0.08f, 0.08f);

        private readonly Transform body;
        private readonly Material material;
        private readonly Color baseColor;
        private readonly RectTransform bar;
        private readonly RectTransform fill;
        private readonly TextMeshProUGUI timerText;
        private UnitState shownState = UnitState.Active;
        private float shownRatio = -1f;
        private int shownSeconds = -1;
        private bool shownEnraged;
        private static readonly Color EnragedColor = new Color(1f, 0.15f, 0.1f);

        public BattleUnitVisual(BattleUnit unit, Transform worldParent, RectTransform barParent, UiFactory ui)
        {
            Unit = unit;
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = (unit.IsHero ? "Hero_" : "Monster_") + unit.Name;
            Object.Destroy(go.GetComponent<Collider>()); // 물리는 쓰지 않는다
            body = go.transform;
            body.SetParent(worldParent, false);
            var scale = unit.IsBoss ? 1.3f : 0.8f;
            body.localScale = new Vector3(scale, scale, scale);
            body.position = ToWorld(unit.Position);

            var renderer = go.GetComponent<Renderer>();
            material = renderer.material; // 유닛마다 복사본 (10마리 정도라 괜찮다)
            baseColor = ColorFor(unit);
            material.color = baseColor;

            // 머리 위 HP바
            bar = ui.Panel("Bar_" + unit.Name, barParent, new Color(0f, 0f, 0f, 0.7f)).rectTransform;
            bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 0.5f);
            bar.sizeDelta = new Vector2(unit.IsBoss ? 130f : 90f, 12f);
            var fillImage = ui.Panel("Fill", bar, unit.Team == BattleTeam.Ally
                ? new Color(0.35f, 0.8f, 0.4f)
                : new Color(0.85f, 0.3f, 0.25f));
            fill = fillImage.rectTransform;
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.offsetMin = new Vector2(2f, 2f);
            fill.offsetMax = new Vector2(-2f, -2f);

            timerText = ui.Text("Timer", bar, "", UiTheme.FontSmall, UiTheme.Accent, TextAlignmentOptions.Center);
            timerText.rectTransform.anchorMin = timerText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            timerText.rectTransform.sizeDelta = new Vector2(200f, 34f);
            timerText.rectTransform.anchoredPosition = new Vector2(0f, 22f);
        }

        public BattleUnit Unit { get; }

        /// <summary>전투 평면 좌표 (x, y) → 3D 바닥 좌표 (x, 0, y).</summary>
        public static Vector3 ToWorld(Vector2 position)
        {
            return new Vector3(position.x, 0f, position.y);
        }

        /// <summary>
        /// 매 프레임: 위치를 부드럽게 따라가고 상태·HP바를 갱신한다.
        /// 상태나 글자가 바뀌었으면 true (그 순간에는 글자 처리로 작은 할당이 생길 수 있다 — 측정에서 "예상된 할당").
        /// </summary>
        public bool Tick(float deltaTime, float rescueTimeLeft, Camera camera, RectTransform canvasRect)
        {
            var changed = false;
            // 서 있으면 캡슐 중심이 높이 1×크기, 누우면 반지름(0.5×크기)
            var lying = Unit.State == UnitState.Downed || Unit.State == UnitState.Dead;
            var target = ToWorld(Unit.Position) + Vector3.up * (body.localScale.y * (lying ? 0.5f : 1f));
            var t = 1f - Mathf.Exp(-SmoothSpeed * deltaTime);
            body.position = Vector3.Lerp(body.position, target, t);

            if (Unit.State != shownState)
            {
                ApplyState(Unit.State);
                changed = true;
            }

            // 보스 분노: 몸이 커지고 붉게 빛난다
            if (Unit.Enraged && !shownEnraged)
            {
                shownEnraged = true;
                if (Unit.IsActive)
                {
                    material.color = EnragedColor;
                    body.localScale = Vector3.one * 1.5f;
                }
            }

            var ratio = Unit.HpRatio;
            if (!Mathf.Approximately(ratio, shownRatio))
            {
                shownRatio = ratio;
                fill.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
            }

            var seconds = Unit.State == UnitState.Downed && rescueTimeLeft > 0f ? Mathf.CeilToInt(rescueTimeLeft) : 0;
            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                timerText.text = seconds > 0 ? SecondsLabel(seconds) : string.Empty;
                changed = true;
            }

            if (!bar.gameObject.activeSelf)
            {
                return changed;
            }

            var screen = camera.WorldToScreenPoint(ToWorld(Unit.Position) + Vector3.up * BarHeightAboveGround);
            if (screen.z >= 0f &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out var local))
            {
                bar.anchoredPosition = local;
            }

            return changed;
        }

        private void ApplyState(UnitState state)
        {
            shownState = state;
            switch (state)
            {
                case UnitState.Active:
                    body.gameObject.SetActive(true);
                    body.rotation = Quaternion.identity;
                    material.color = baseColor;
                    bar.gameObject.SetActive(true);
                    break;
                case UnitState.Downed:
                    body.rotation = Quaternion.Euler(0f, 0f, 90f); // 쓰러져 눕는다
                    material.color = DownedColor;
                    break;
                case UnitState.Rescued:
                    // 구조되어 전장에서 빠짐
                    body.gameObject.SetActive(false);
                    bar.gameObject.SetActive(false);
                    break;
                case UnitState.Dead:
                    if (Unit.IsHero)
                    {
                        body.rotation = Quaternion.Euler(0f, 0f, 90f);
                        material.color = DeadColor;
                    }
                    else
                    {
                        body.gameObject.SetActive(false);
                    }

                    bar.gameObject.SetActive(false);
                    break;
            }
        }

        // 0~15초 정도라 미리 만들어 둔 문자열을 쓴다 (매번 새 문자열을 만들지 않도록)
        private static readonly string[] SecondLabels = BuildSecondLabels(60);

        private static string SecondsLabel(int seconds)
        {
            return seconds < SecondLabels.Length ? SecondLabels[seconds] : seconds + "초";
        }

        private static string[] BuildSecondLabels(int count)
        {
            var labels = new string[count];
            for (var i = 0; i < count; i++)
            {
                labels[i] = $"구조 {i}초";
            }

            return labels;
        }

        private static Color ColorFor(BattleUnit unit)
        {
            if (unit.Team == BattleTeam.Enemy)
            {
                switch (unit.Role)
                {
                    case CombatRole.Ranged:
                    case CombatRole.Caster:
                        return new Color(0.75f, 0.35f, 0.25f);
                    case CombatRole.Healer:
                        return new Color(0.55f, 0.3f, 0.6f);
                    case CombatRole.Tank:
                        return new Color(0.45f, 0.4f, 0.42f);
                    default:
                        return unit.IsBoss ? new Color(0.55f, 0.1f, 0.15f) : new Color(0.7f, 0.2f, 0.2f);
                }
            }

            switch (unit.Role)
            {
                case CombatRole.Tank: return new Color(0.3f, 0.45f, 0.85f);
                case CombatRole.Melee: return new Color(0.35f, 0.7f, 0.9f);
                case CombatRole.Ranged: return new Color(0.35f, 0.8f, 0.45f);
                case CombatRole.Caster: return new Color(0.6f, 0.45f, 0.9f);
                case CombatRole.Healer: return new Color(0.95f, 0.88f, 0.55f);
                default: return new Color(0.65f, 0.7f, 0.8f);
            }
        }

        public void Destroy()
        {
            Object.Destroy(material);
        }
    }
}
