using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastArk.Presentation.UI
{
    /// <summary>확인 창. 되돌릴 수 없는 행동(은퇴 등) 전에 한 번 더 묻는다.</summary>
    public sealed class ConfirmDialog : MonoBehaviour
    {
        private TextMeshProUGUI message;
        private Button okButton;
        private Action onOk;

        public void Build(UiFactory ui)
        {
            var rect = (RectTransform)transform;
            UiFactory.Stretch(rect);
            gameObject.AddComponent<Image>().color = UiTheme.Overlay; // 뒤 화면 클릭을 막는다

            var box = ui.Panel("Box", transform, UiTheme.PanelLight).rectTransform;
            box.anchorMin = box.anchorMax = new Vector2(0.5f, 0.5f);
            box.sizeDelta = new Vector2(900f, 420f);

            message = ui.Text("Message", box, "", UiTheme.FontBody, UiTheme.Text, TextAlignmentOptions.Center);
            UiFactory.Stretch(message.rectTransform, 40f, 30f, 40f, 120f);

            okButton = ui.Button("Ok", box, "확인", UiTheme.FontBody, OnOk, UiTheme.Danger);
            var okRect = (RectTransform)okButton.transform;
            okRect.anchorMin = okRect.anchorMax = new Vector2(0.5f, 0f);
            okRect.anchoredPosition = new Vector2(-150f, 60f);
            okRect.sizeDelta = new Vector2(260f, 70f);

            var cancel = ui.Button("Cancel", box, "취소", UiTheme.FontBody, Hide);
            var cancelRect = (RectTransform)cancel.transform;
            cancelRect.anchorMin = cancelRect.anchorMax = new Vector2(0.5f, 0f);
            cancelRect.anchoredPosition = new Vector2(150f, 60f);
            cancelRect.sizeDelta = new Vector2(260f, 70f);

            gameObject.SetActive(false);
        }

        public void Show(string text, string okLabel, Action confirmed)
        {
            message.text = text;
            UiFactory.SetButtonLabel(okButton, okLabel);
            onOk = confirmed;
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            onOk = null;
            gameObject.SetActive(false);
        }

        private void OnOk()
        {
            var action = onOk;
            Hide();
            action?.Invoke();
        }
    }
}
