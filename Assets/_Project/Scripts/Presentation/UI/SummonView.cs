using System.Collections;
using System.Collections.Generic;
using System.Text;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Summon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastArk.Presentation.UI
{
    /// <summary>
    /// 소환의 전당: 확률 안내, 1회/10회 소환, 결과 카드.
    /// 보유 한도가 차면 "영웅 목록에서 은퇴" 안내 버튼을 보여준다.
    /// </summary>
    public sealed class SummonView : MonoBehaviour
    {
        private const float CardRevealDelay = 0.08f;
        private static readonly Vector2 CardSize = new Vector2(300f, 190f);

        private ArkUiRoot root;
        private TextMeshProUGUI ratesText;
        private TextMeshProUGUI statusText;
        private Button singleButton;
        private Button multiButton;
        private Button goToHeroesButton;
        private RectTransform resultGrid;
        private Coroutine revealRoutine;

        public void Build(ArkUiRoot arkRoot)
        {
            root = arkRoot;
            var ui = root.Ui;

            var title = ui.Text("Title", transform, "소환의 전당", UiTheme.FontTitle, UiTheme.Accent);
            UiFactory.PlaceTopLeft(title.rectTransform, 0f, 0f, 800f, 60f);

            ratesText = ui.Text("Rates", transform, "", UiTheme.FontSmall, UiTheme.TextDim);
            UiFactory.PlaceTopLeft(ratesText.rectTransform, 0f, 64f, 1000f, 40f);

            singleButton = ui.Button("Single", transform, "", UiTheme.FontBody, () => DoSummon(1), UiTheme.ButtonSelected);
            UiFactory.PlaceTopLeft((RectTransform)singleButton.transform, 0f, 120f, 380f, 90f);

            multiButton = ui.Button("Multi", transform, "", UiTheme.FontBody,
                () => DoSummon(root.Context.Balance.MultiSummonCount), UiTheme.ButtonSelected);
            UiFactory.PlaceTopLeft((RectTransform)multiButton.transform, 400f, 120f, 380f, 90f);

            statusText = ui.Text("Status", transform, "", UiTheme.FontBody, UiTheme.Text);
            UiFactory.PlaceTopLeft(statusText.rectTransform, 820f, 120f, 760f, 90f);

            goToHeroesButton = ui.Button("GoToHeroes", transform, "영웅 목록에서 은퇴시키기", UiTheme.FontSmall,
                () => root.ShowTab(ArkUiRoot.Tab.Heroes), UiTheme.Danger);
            UiFactory.PlaceTopLeft((RectTransform)goToHeroesButton.transform, 820f, 214f, 360f, 56f);
            goToHeroesButton.gameObject.SetActive(false);

            var resultTitle = ui.Text("ResultTitle", transform, "소환 결과", UiTheme.FontBody, UiTheme.TextDim);
            UiFactory.PlaceTopLeft(resultTitle.rectTransform, 0f, 280f, 600f, 40f);

            resultGrid = ui.ScrollGrid("Results", transform, CardSize, 12f);
            UiFactory.Stretch((RectTransform)resultGrid.parent.parent, 0f, 330f, 0f, 0f);
        }

        private void OnEnable()
        {
            // 다른 화면에 다녀오면 안내 문구를 지운다
            if (statusText != null)
            {
                statusText.text = "";
                goToHeroesButton.gameObject.SetActive(false);
            }
        }

        public void Refresh()
        {
            var context = root.Context;
            var summon = context.Summon;
            var multi = context.Balance.MultiSummonCount;
            UiFactory.SetButtonLabel(singleButton, $"1회 소환\n<size=20>소환석 {summon.CostFor(1)}</size>");
            UiFactory.SetButtonLabel(multiButton, $"{multi}회 소환\n<size=20>소환석 {summon.CostFor(multi)}</size>");
            ratesText.text = RatesDescription(context.Database, context.Balance);
        }

        private void DoSummon(int count)
        {
            var result = root.Context.Summon.Summon(count);
            goToHeroesButton.gameObject.SetActive(false);

            switch (result.Status)
            {
                case SummonStatus.Success:
                    root.Context.SaveGame(); // 소환 결과는 바로 저장한다
                    statusText.text = $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>{count}명의 영웅이 방주에 도착했습니다.</color>";
                    ShowResults(result.Heroes);
                    break;
                case SummonStatus.NotEnoughStones:
                    statusText.text = $"소환석이 부족합니다. (필요 {result.Required}개, 보유 {result.Available}개)";
                    break;
                case SummonStatus.HeroCapReached:
                    statusText.text = $"방주에 자리가 부족합니다. (빈자리 {result.Available}명)\n영웅을 은퇴시켜 자리를 만드세요.";
                    goToHeroesButton.gameObject.SetActive(true);
                    break;
                default:
                    statusText.text = $"소환할 수 없습니다. ({result.Status})";
                    break;
            }

            root.RefreshAll();
        }

        private void ShowResults(IReadOnlyList<HeroData> heroes)
        {
            if (revealRoutine != null)
            {
                StopCoroutine(revealRoutine);
            }

            UiFactory.ClearChildren(resultGrid);
            revealRoutine = StartCoroutine(RevealCards(new List<HeroData>(heroes)));
        }

        /// <summary>카드를 하나씩 보여주는 간단한 연출.</summary>
        private IEnumerator RevealCards(List<HeroData> heroes)
        {
            var wait = new WaitForSeconds(CardRevealDelay);
            foreach (var hero in heroes)
            {
                CreateCard(hero);
                yield return wait;
            }

            revealRoutine = null;
        }

        private void CreateCard(HeroData hero)
        {
            var context = root.Context;
            var highlight = hero.birthStar >= 3;
            var text =
                $"<size=36>{HeroFormat.ColoredStars(hero.birthStar)}</size>\n" +
                $"<b>{hero.name}</b>\n" +
                $"<size=20>{HeroFormat.NameOf<OriginDef>(context.Database, hero.originId)} · {HeroFormat.NameOf<JobDef>(context.Database, hero.jobId)}</size>\n" +
                $"<size=20>잠재력 {HeroFormat.PotentialLabel(hero, context.Balance)}</size>";

            var card = root.Ui.Button("Card", resultGrid, text, UiTheme.FontBody, () => root.OpenDetail(hero),
                highlight ? UiTheme.HighlightCard : UiTheme.PanelLight);
            if (highlight)
            {
                card.gameObject.AddComponent<Outline>().effectColor = UiTheme.Accent;
            }
        }

        private static string RatesDescription(GameDatabase database, BalanceConfig balance)
        {
            if (!database.TryGet<SummonRateTable>(balance.ActiveSummonTableId, out var table))
            {
                return "소환 확률표가 없습니다.";
            }

            var total = 0f;
            foreach (var rate in table.StarRates)
            {
                total += rate;
            }

            var builder = new StringBuilder("소환 확률   ");
            for (var i = 0; i < table.StarRates.Length; i++)
            {
                var percent = total > 0f ? table.StarRates[i] / total * 100f : 0f;
                builder.Append($"{HeroFormat.ColoredStars(i + 1)} {percent:0.#}%   ");
            }

            builder.Append("  |  잠재력은 태생 등급과 무관하게 정해집니다");
            return builder.ToString();
        }
    }
}
