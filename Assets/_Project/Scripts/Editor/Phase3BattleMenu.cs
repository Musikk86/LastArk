using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Systems.Combat;
using LastArk.Systems.Heroes;
using UnityEditor;
using UnityEngine;

namespace LastArk.EditorTools
{
    /// <summary>
    /// 메뉴 LastArk > 테스트 > 모의 전투 100회
    /// 실제 데이터(GameData 에셋)로 "1차 직업 5인 파티(레벨 1) vs 1단계 몬스터 5마리"를 100번 돌려
    /// 승률·평균 전투 시간·평균 생존자를 Console에 출력한다. 밸런스 조정 확인용.
    /// </summary>
    public static class Phase3BattleMenu
    {
        private const int Battles = 100;
        private const string DatabasePath = "Assets/_Project/GameData/GameDatabase.asset";
        private const string BalancePath = "Assets/_Project/GameData/Balance/BalanceConfig.asset";

        private static readonly string[] PartyJobs =
            { "job_shield_knight", "job_swordsman", "job_archer", "job_mage", "job_cleric" };

        private static readonly string[] StageOneMonsters =
            { "mon_ash_ghoul", "mon_ash_ghoul", "mon_ash_wolf", "mon_ash_wolf", "mon_ash_archer" };

        [MenuItem("LastArk/테스트/모의 전투 100회", priority = 101)]
        public static void RunMockBattles()
        {
            var database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            var balance = AssetDatabase.LoadAssetAtPath<BalanceConfig>(BalancePath);
            if (database == null || balance == null || !database.TryGet<MonsterDef>(StageOneMonsters[0], out _))
            {
                Debug.LogError("[LastArk] 전투 데이터가 없습니다. 먼저 LastArk > MVP 데이터 생성을 해 주세요.");
                return;
            }

            var wins = 0;
            var defeats = 0;
            var timeouts = 0;
            var totalTime = 0f;
            var totalSurvivors = 0;
            var watch = System.Diagnostics.Stopwatch.StartNew();

            for (var seed = 1; seed <= Battles; seed++)
            {
                var random = new SeededRandom(seed);
                var factory = new HeroFactory(database, balance, random);
                var allies = new List<BattleUnit>();
                for (var i = 0; i < PartyJobs.Length; i++)
                {
                    var hero = factory.Create(1 + i % 2, 0); // 1성·2성 섞어서
                    hero.jobId = PartyJobs[i];
                    allies.Add(BattleUnitFactory.FromHero(hero, database, balance));
                }

                var enemies = new List<BattleUnit>();
                foreach (var id in StageOneMonsters)
                {
                    enemies.Add(BattleUnitFactory.FromMonster(database.Get<MonsterDef>(id), database));
                }

                var sim = new BattleSimulator(allies, enemies, balance, random);
                switch (sim.RunToEnd())
                {
                    case BattleOutcome.Victory: wins++; break;
                    case BattleOutcome.Defeat: defeats++; break;
                    default: timeouts++; break;
                }

                totalTime += sim.Time;
                foreach (var ally in sim.Allies)
                {
                    if (ally.IsActive)
                    {
                        totalSurvivors++;
                    }
                }
            }

            Debug.Log($"[LastArk] 모의 전투 {Battles}회 (1차 직업 5인 Lv1 vs 1단계 몬스터 5마리): " +
                      $"승리 {wins} / 패배 {defeats} / 시간 초과 {timeouts}, " +
                      $"평균 {totalTime / Battles:0.0}초, 평균 생존 {totalSurvivors / (float)Battles:0.0}명, " +
                      $"계산 시간 {watch.ElapsedMilliseconds}ms");
        }
    }
}
