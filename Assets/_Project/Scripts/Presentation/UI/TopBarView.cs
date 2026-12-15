using System.Collections;
using LastArk.Core;
using LastArk.Data.Runtime;
using TMPro;
using UnityEngine;

namespace LastArk.Presentation.UI
{
    /// <summary>상단 바: 게임 이름, 알림 문구, 자원·보유 인원.</summary>
    public sealed class TopBarView : MonoBehaviour
    {
        private const float MessageSeconds = 4f;

        private GameContext context;
        private TextMeshProUGUI resources;
        private TextMeshProUGUI message;
        private Coroutine clearRoutine;

        public void Build(UiFactory ui, GameContext gameContext)
        {
            context = gameContext;
            gameObject.AddComponent<UnityEngine.UI.Image>().color = UiTheme.Panel;

            var title = ui.Text("Title", transform, "LAST ARK", UiTheme.FontTitle, UiTheme.Accent);
            UiFactory.Place(title.rectTransform, Vector2.zero, new Vector2(0.25f, 1f), new Vector2(30f, 0f), Vector2.zero);

            message = ui.Text("Message", transform, "", UiTheme.FontSmall, UiTheme.Accent, TextAlignmentOptions.Center);
            UiFactory.Place(message.rectTransform, new Vector2(0.2f, 0f), new Vector2(0.55f, 1f), Vector2.zero, Vector2.zero);

            resources = ui.Text("Resources", transform, "", UiTheme.FontBody, UiTheme.Text, TextAlignmentOptions.MidlineRight);
            UiFactory.Place(resources.rectTransform, new Vector2(0.5f, 0f), Vector2.one, Vector2.zero, new Vector2(-30f, 0f));
        }

        public void Refresh()
        {
            var save = context.Save;
            var player = save.player;
            resources.text =
                $"소환석 <color=#FFFFFF><b>{player.GetResource(ResourceIds.SummonStone)}</b></color>    " +
                $"승급석 <b>{player.GetResource(ResourceIds.AscensionStone)}</b>    " +
                $"골드 <b>{player.GetResource(ResourceIds.Gold)}</b>    " +
                $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>영웅 {save.heroes.Count} / {context.Summon.HeroCap}</color>";
        }

        /// <summary>잠깐 보였다가 사라지는 알림.</summary>
        public void ShowMessage(string text)
        {
            message.text = text;
            if (clearRoutine != null)
            {
                StopCoroutine(clearRoutine);
            }

            clearRoutine = StartCoroutine(ClearLater());
        }

        private IEnumerator ClearLater()
        {
            yield return new WaitForSeconds(MessageSeconds);
            message.text = "";
            clearRoutine = null;
        }
    }
}
