using System.Collections.Generic;
using System.Text;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Systems.Combat;
using LastArk.Systems.Heroes;
using NUnit.Framework;

namespace LastArk.Tests
{
    /// <summary>
    /// 난이도 보고서: 단계 × 레벨마다 무직 파티(1성 3명 + 2성 2명)로 모의 전투를 돌려 승률을 기록한다.
    /// 결과는 Test Runner에서 이 테스트를 눌렀을 때 아래 출력 창(그리고 TestResults.xml)에 표로 나온다.
    /// 구조 명령은 쓰지 않는다(자동 전투만) — 실제 플레이는 구조·후퇴가 있어 이보다 조금 쉽다.
    /// </summary>
    public sealed class StageDifficultyReportTests
    {
        private static readonly int[] Levels = { 1, 3, 5, 7, 10 };
        private const int BattlesPerCell = 20;

        private TestGameData data;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private float WinRate(StageDef stage, int level, int seedBase)
        {
            var wins = 0;
            for (var n = 0; n < BattlesPerCell; n++)
            {
                var factory = new HeroFactory(data.Database, data.Balance, new SeededRandom(seedBase + n * 31));
                var allies = new List<BattleUnit>();
                for (var i = 0; i < 5; i++)
                {
                    var hero = factory.Create(i < 3 ? 1 : 2, 0);
                    hero.level = System.Math.Min(level, HeroLeveling.MaxLevel(hero, data.Balance));
                    allies.Add(BattleUnitFactory.FromHero(hero, data.Database, data.Balance));
                }

                var enemies = new List<BattleUnit>();
                foreach (var id in stage.MonsterIds)
                {
                    enemies.Add(BattleUnitFactory.FromMonster(data.Database.Get<MonsterDef>(id), data.Database,
                        stage.MonsterHpMultiplier, stage.MonsterAttackMultiplier));
                }

                var rules = new BattleRules { Lethal = false, WinOnBossDefeat = stage.MissionType == MissionType.BossHunt };
                var battle = new BattleSimulator(allies, enemies, data.Balance, new SeededRandom(seedBase + n), rules);
                if (battle.RunToEnd() == BattleOutcome.Victory)
                {
                    wins++;
                }
            }

            return (float)wins / BattlesPerCell;
        }

        [Test]
        public void Report_WinRateByStageAndLevel()
        {
            var stages = new List<StageDef>(data.Database.GetAll<StageDef>());
            stages.Sort((a, b) => a.StageNumber.CompareTo(b.StageNumber));

            var report = new StringBuilder();
            report.Append("[난이도 보고서] 무직 1성×3 + 2성×2, 칸마다 ").Append(BattlesPerCell).AppendLine("전 (승률 %)");
            report.Append("단계     ");
            foreach (var level in Levels)
            {
                report.Append($"Lv{level,-5}");
            }

            report.AppendLine();
            float stageOneAtLevelOne = 0f;
            foreach (var stage in stages)
            {
                report.Append($"{stage.StageNumber,2}단계{(stage.MissionType == MissionType.BossHunt ? "(보스)" : "      ")} ");
                foreach (var level in Levels)
                {
                    var rate = WinRate(stage, level, stage.StageNumber * 1000 + level * 100);
                    if (stage.StageNumber == 1 && level == 1)
                    {
                        stageOneAtLevelOne = rate;
                    }

                    report.Append($"{rate * 100f,4:0}%  ");
                }

                report.AppendLine();
            }

            TestContext.WriteLine(report.ToString());
            UnityEngine.Debug.Log(report.ToString());

            // 1단계부터 위험 단계이므로, 새 게임의 첫 전투(Lv1)는 대부분 이겨야 한다
            Assert.GreaterOrEqual(stageOneAtLevelOne, 0.7f, "1단계를 Lv1 파티로 70% 이상 이겨야 한다");
        }
    }
}
