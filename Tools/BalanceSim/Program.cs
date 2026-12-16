// 난이도 모의 전투 (Unity 없이 실행). StageDifficultyReportTests와 같은 조건으로 단계 × 레벨 승률표를 출력한다.
// 사용: powershell -File Tools\balance-sim.ps1 [칸마다 전투 수, 기본 20]
using System;
using System.Collections.Generic;
using System.Text;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Systems.Combat;
using LastArk.Systems.Heroes;
using UnityEngine;

namespace LastArk.Tools
{
    public static class Program
    {
        private static readonly int[] Levels = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            var battles = args.Length > 0 ? int.Parse(args[0]) : 20;
            // 두 번째 인자: 시드 묶음 번호 (같은 수치를 다른 무작위로 다시 확인할 때)
            var seedOffset = args.Length > 1 ? int.Parse(args[1]) * 100_000 : 0;

            var database = ScriptableObject.CreateInstance<GameDatabase>();
            database.EditorSetDefinitions(MvpDataSet.CreateAll());
            var balance = ScriptableObject.CreateInstance<BalanceConfig>();

            var stages = new List<StageDef>(database.GetAll<StageDef>());
            stages.Sort((a, b) => a.StageNumber.CompareTo(b.StageNumber));

            Console.WriteLine($"[난이도 모의 전투] 무직 1성×3 + 2성×2, 칸마다 {battles}전, 구조 없음 (승률 % / 평균 쓰러짐 수)");
            var header = new StringBuilder("단계        ");
            foreach (var level in Levels)
            {
                header.Append($"Lv{level,-9}");
            }

            Console.WriteLine(header);
            foreach (var stage in stages)
            {
                var line = new StringBuilder($"{stage.StageNumber,2}{(stage.MissionType == MissionType.BossHunt ? "(보스)" : "      ")}    ");
                foreach (var level in Levels)
                {
                    Run(database, balance, stage, level, battles, seedOffset + stage.StageNumber * 1000 + level * 100,
                        out var winRate, out var downed);
                    line.Append($"{winRate * 100f,4:0}%/{downed,4:0.0}  ");
                }

                Console.WriteLine(line);
            }

            return 0;
        }

        private static void Run(GameDatabase database, BalanceConfig balance, StageDef stage, int level, int count,
            int seedBase, out float winRate, out float averageDowned)
        {
            var wins = 0;
            var downedTotal = 0;
            for (var n = 0; n < count; n++)
            {
                var factory = new HeroFactory(database, balance, new SeededRandom(seedBase + n * 31));
                var allies = new List<BattleUnit>();
                for (var i = 0; i < 5; i++)
                {
                    var hero = factory.Create(i < 3 ? 1 : 2, 0);
                    hero.level = Math.Min(level, HeroLeveling.MaxLevel(hero, balance));
                    allies.Add(BattleUnitFactory.FromHero(hero, database, balance));
                }

                var enemies = new List<BattleUnit>();
                foreach (var id in stage.MonsterIds)
                {
                    enemies.Add(BattleUnitFactory.FromMonster(database.Get<MonsterDef>(id), database,
                        stage.MonsterHpMultiplier, stage.MonsterAttackMultiplier));
                }

                var rules = new BattleRules { Lethal = false, WinOnBossDefeat = stage.MissionType == MissionType.BossHunt };
                var battle = new BattleSimulator(allies, enemies, balance, new SeededRandom(seedBase + n), rules);
                if (battle.RunToEnd() == BattleOutcome.Victory)
                {
                    wins++;
                }

                foreach (var ally in allies)
                {
                    if (!ally.IsActive)
                    {
                        downedTotal++;
                    }
                }
            }

            winRate = (float)wins / count;
            averageDowned = (float)downedTotal / count;
        }
    }
}
