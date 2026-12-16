using System;
using System.Text;
using LastArk.Data.Definitions;
using LastArk.Presentation.UI;
using LastArk.Systems.Combat;
using LastArk.Systems.Expedition;
using LastArk.Systems.Survival;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LastArk.Presentation.Battle
{
    /// <summary>전투 결과 화면: 승패, 최초 클리어, 영웅별 무사·부상·전사, 거점으로 돌아가기.</summary>
    public sealed class BattleResultPanel
    {
        private readonly GameObject root;
        private readonly TextMeshProUGUI title;
        private readonly TextMeshProUGUI body;

        public BattleResultPanel(RectTransform parent, UiFactory ui, Action onReturn)
        {
            var overlay = ui.Panel("Result", parent, UiTheme.Overlay);
            UiFactory.Stretch(overlay.rectTransform);
            root = overlay.gameObject;

            var box = ui.Panel("Box", overlay.rectTransform, UiTheme.Panel).rectTransform;
            box.anchorMin = box.anchorMax = new Vector2(0.5f, 0.5f);
            box.sizeDelta = new Vector2(1100f, 880f); // 무직 영웅마다 적성 줄이 하나씩 늘어난다

            title = ui.Text("Title", box, "", 56f, UiTheme.Accent, TextAlignmentOptions.Center);
            UiFactory.Place(title.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(0f, -120f), Vector2.zero);

            body = ui.Text("Body", box, "", UiTheme.FontBody, UiTheme.Text, TextAlignmentOptions.TopLeft);
            UiFactory.Stretch(body.rectTransform, 80f, 140f, 80f, 130f);

            var button = ui.Button("Return", box, "거점으로 돌아가기", UiTheme.FontLarge, () => onReturn(),
                UiTheme.ButtonSelected);
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 70f);
            rect.sizeDelta = new Vector2(420f, 80f);

            root.SetActive(false);
        }

        public void Show(ExpeditionResult result, long nowUtc, GameDatabase database)
        {
            var survival = result.Survival;
            switch (survival.Outcome)
            {
                case BattleOutcome.Victory:
                    title.text = "승리";
                    title.color = UiTheme.Accent;
                    break;
                case BattleOutcome.Defeat:
                    title.text = "전멸";
                    title.color = UiTheme.Danger;
                    break;
                case BattleOutcome.Timeout:
                    title.text = "시간 초과 (패배)";
                    title.color = UiTheme.Danger;
                    break;
                default:
                    title.text = "후퇴";
                    title.color = UiTheme.TextDim;
                    break;
            }

            var text = new StringBuilder();
            text.AppendLine($"{result.Stage.StageNumber}단계 · {result.Stage.DisplayName}" +
                            (survival.Lethal ? $"  <color=#{Hex(UiTheme.Danger)}>(위험 단계)</color>" : ""));
            if (result.FirstClear)
            {
                text.AppendLine($"<color=#{Hex(UiTheme.Accent)}><b>최초 클리어!</b></color>" +
                                (result.Stage.Dangerous ? " 이제 이 단계에서는 영웅이 죽지 않습니다." : ""));
            }

            if (result.UnlockedStage != null)
            {
                text.AppendLine($"<color=#{Hex(UiTheme.Accent)}>{result.UnlockedStage.StageNumber}단계 " +
                                $"「{result.UnlockedStage.DisplayName}」가 열렸습니다.</color>");
            }

            var rewards = result.Rewards;
            if (rewards != null && (rewards.Gold > 0 || rewards.SummonStones > 0 || rewards.AscensionStones > 0))
            {
                var stones = rewards.SummonStones > 0
                    ? $"    소환석 <b>+{rewards.SummonStones}</b>" + (rewards.LuckySummonStone ? " (행운!)" : "")
                    : "";
                var ascension = rewards.AscensionStones > 0
                    ? $"    승급석 <b>+{rewards.AscensionStones}</b>" + (rewards.LuckyAscensionStone ? " (행운!)" : "")
                    : "";
                text.AppendLine($"보상  골드 <b>+{rewards.Gold}</b>{stones}{ascension}");
            }

            text.AppendLine();
            foreach (var entry in survival.Fates)
            {
                text.AppendLine($"<b>{entry.Name}</b><pos=32%>{FateLabel(entry, nowUtc)}<pos=66%>{ExpLabel(rewards, entry.HeroId)}");
                var aptitude = AptitudeLabel(rewards, entry.HeroId, database);
                if (aptitude.Length > 0)
                {
                    text.AppendLine(aptitude);
                }

                var talents = TalentLabel(rewards, entry.HeroId, database);
                if (talents.Length > 0)
                {
                    text.AppendLine(talents);
                }
            }

            if (survival.Count(HeroFate.Died) > 0)
            {
                text.AppendLine();
                text.AppendLine($"<color=#{Hex(UiTheme.TextDim)}>전사한 영웅은 추모관에 기록되었습니다.</color>");
            }

            body.text = text.ToString();
            root.transform.SetAsLastSibling();
            root.SetActive(true);
        }

        private static string FateLabel(HeroFateEntry entry, long nowUtc)
        {
            switch (entry.Fate)
            {
                case HeroFate.Unharmed:
                    return "무사";
                case HeroFate.LightInjury:
                    return $"<color=#{Hex(UiTheme.Accent)}>경상</color> ({HeroFormat.Remaining(entry.RecoverAtUtc - nowUtc)} 휴식)";
                case HeroFate.HeavyInjury:
                    return $"<color=#{Hex(UiTheme.Danger)}>중상</color> ({HeroFormat.Remaining(entry.RecoverAtUtc - nowUtc)} 휴식)";
                default:
                    return $"<color=#{Hex(UiTheme.Danger)}><b>전사</b></color>";
            }
        }

        private static string ExpLabel(RewardReport rewards, string heroId)
        {
            var gain = rewards?.Heroes.Find(g => g.HeroId == heroId);
            if (gain == null)
            {
                return "";
            }

            if (gain.LeveledUp)
            {
                return $"<color=#{Hex(UiTheme.Accent)}><b>Lv {gain.LevelBefore} → {gain.LevelAfter}</b></color>" +
                       (gain.AtMaxLevel ? " (최대)" : "");
            }

            if (gain.AtMaxLevel)
            {
                return $"<color=#{Hex(UiTheme.TextDim)}>Lv {gain.LevelAfter} 최대 (승급 필요)</color>";
            }

            return gain.Exp > 0 ? $"경험치 +{gain.Exp}" : "";
        }

        /// <summary>무직 영웅의 적성 변화 한 줄: "  적성 검사 +16 (48/150) · 방패기사 +18 (54/150)". 처음 다 차면 "전직 가능!".</summary>
        private static string AptitudeLabel(RewardReport rewards, string heroId, GameDatabase database)
        {
            var gain = rewards?.Heroes.Find(g => g.HeroId == heroId);
            if (gain == null || gain.Aptitude.Count == 0)
            {
                return "";
            }

            var line = new StringBuilder($"<size=22><color=#{Hex(UiTheme.TextDim)}>    적성 ");
            var eligible = false;
            for (var i = 0; i < gain.Aptitude.Count; i++)
            {
                var a = gain.Aptitude[i];
                line.Append(i > 0 ? " · " : "")
                    .Append($"{HeroFormat.NameOf<JobDef>(database, a.JobId)} +{a.Points} ({Math.Min(a.Total, a.Required)}/{a.Required})");
                eligible |= a.BecameEligible;
            }

            line.Append("</color>");
            if (eligible)
            {
                line.Append($"  <color=#{Hex(UiTheme.Accent)}><b>전직 가능! (영웅 상세 창)</b></color>");
            }

            return line.Append("</size>").ToString();
        }

        /// <summary>새로 발견한 재능 한 줄: "    재능 발견! 불굴" (부정 특성은 붉은색).</summary>
        private static string TalentLabel(RewardReport rewards, string heroId, GameDatabase database)
        {
            var gain = rewards?.Heroes.Find(g => g.HeroId == heroId);
            if (gain == null || gain.DiscoveredTalentIds.Count == 0)
            {
                return "";
            }

            var line = new StringBuilder("<size=24>    ");
            for (var i = 0; i < gain.DiscoveredTalentIds.Count; i++)
            {
                if (!database.TryGet<TalentDef>(gain.DiscoveredTalentIds[i], out var def))
                {
                    continue;
                }

                var color = def.IsPositive ? UiTheme.Accent : UiTheme.Danger;
                line.Append(i > 0 ? "  " : "")
                    .Append($"<color=#{Hex(color)}><b>{(def.IsPositive ? "재능 발견!" : "특성 발견…")} {def.DisplayName}</b></color>");
            }

            return line.Append("</size>").ToString();
        }

        private static string Hex(Color color)
        {
            return ColorUtility.ToHtmlStringRGB(color);
        }
    }
}
