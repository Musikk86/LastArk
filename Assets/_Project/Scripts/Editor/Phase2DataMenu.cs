using System.Collections.Generic;
using System.Text;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using UnityEditor;
using UnityEngine;

namespace LastArk.EditorTools
{
    /// <summary>
    /// Phase 2 에디터 메뉴
    /// - LastArk > MVP 데이터 생성   : MVP 기본 데이터(출신·직업·성격·재능·이름표·소환 확률·스킬·몬스터) 에셋 생성
    ///                                 이미 있는 파일은 덮어쓰지 않고, 새로 생긴 항목(예: 직업의 전투 설정)만 채운다
    /// - LastArk > 데이터베이스 갱신   : GameData 폴더의 모든 정의 데이터를 GameDatabase에 등록
    /// - LastArk > 테스트 > 영웅 10명 생성해 Console 출력
    /// </summary>
    public static class Phase2DataMenu
    {
        private const string GameDataRoot = "Assets/_Project/GameData";
        private const string DatabasePath = GameDataRoot + "/GameDatabase.asset";
        private const string BalancePath = GameDataRoot + "/Balance/BalanceConfig.asset";

        [MenuItem("LastArk/MVP 데이터 생성", priority = 1)]
        public static void CreateMvpData()
        {
            var created = 0;
            var skipped = 0;
            var filled = 0;

            foreach (var definition in MvpDataSet.CreateAll())
            {
                var folder = GameDataRoot + "/" + FolderFor(definition);
                EnsureFolder(folder);
                var path = $"{folder}/{definition.Id}.asset";

                // 이미 있는 파일은 덮어쓰지 않는다 (Inspector에서 고친 값 보호)
                var existing = AssetDatabase.LoadAssetAtPath<DefinitionBase>(path);
                if (existing != null)
                {
                    if (FillMissingFields(existing, definition))
                    {
                        filled++;
                    }

                    Object.DestroyImmediate(definition);
                    skipped++;
                    continue;
                }

                AssetDatabase.CreateAsset(definition, path);
                created++;
            }

            AssetDatabase.SaveAssets();
            RefreshDatabase();
            Debug.Log($"[LastArk] MVP 데이터 생성 완료: 새로 만든 파일 {created}개, 이미 있어서 건너뜀 {skipped}개 (그중 빈 항목 채움 {filled}개)");
        }

        /// <summary>예전 단계에서 만든 에셋에 나중에 추가된 필드가 비어 있으면 MVP 기본값으로 채운다.</summary>
        private static bool FillMissingFields(DefinitionBase existing, DefinitionBase defaults)
        {
            if (existing is JobDef job && defaults is JobDef jobDefaults && !job.HasCombatSettings)
            {
                job.EditorSetupCombat(jobDefaults.AttackRange, jobDefaults.DamageType, jobDefaults.SkillId);
                EditorUtility.SetDirty(job);
                return true;
            }

            // 단계·몬스터·직업·스킬은 개발 중 코드(MvpDataSet)가 기준: 내용이 다르면 코드 값으로 덮어쓴다
            // (위험 여부·몬스터 구성·배율·보상·몬스터 수치·직업 적성 — 난이도 조정은 Tools\balance-sim.ps1로 한 뒤 코드에 반영)
            if ((existing is StageDef && defaults is StageDef || existing is MonsterDef && defaults is MonsterDef ||
                 existing is JobDef && defaults is JobDef || existing is SkillDef && defaults is SkillDef ||
                 existing is TalentDef && defaults is TalentDef) &&
                EditorJsonUtility.ToJson(existing) != EditorJsonUtility.ToJson(defaults))
            {
                var assetName = existing.name;
                EditorUtility.CopySerialized(defaults, existing);
                existing.name = assetName;
                EditorUtility.SetDirty(existing);
                return true;
            }

            return false;
        }

        [MenuItem("LastArk/데이터베이스 갱신", priority = 2)]
        public static void RefreshDatabase()
        {
            var database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (database == null)
            {
                Debug.LogError("[LastArk] GameDatabase가 없습니다. 먼저 LastArk > Phase 1 설정 실행을 해 주세요.");
                return;
            }

            var definitions = new List<DefinitionBase>();
            var seenIds = new HashSet<string>();
            foreach (var guid in AssetDatabase.FindAssets("t:DefinitionBase", new[] { GameDataRoot }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var definition = AssetDatabase.LoadAssetAtPath<DefinitionBase>(path);
                if (definition == null)
                {
                    continue;
                }

                if (string.IsNullOrEmpty(definition.Id))
                {
                    Debug.LogWarning($"[LastArk] id가 비어 있어 등록하지 않았습니다: {path}");
                    continue;
                }

                if (!seenIds.Add(definition.Id))
                {
                    Debug.LogError($"[LastArk] id 중복으로 등록하지 않았습니다: '{definition.Id}' ({path})");
                    continue;
                }

                definitions.Add(definition);
            }

            definitions.Sort((a, b) =>
            {
                var byType = string.CompareOrdinal(a.GetType().Name, b.GetType().Name);
                return byType != 0 ? byType : string.CompareOrdinal(a.Id, b.Id);
            });

            database.EditorSetDefinitions(definitions);
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            Debug.Log($"[LastArk] 데이터베이스 갱신 완료: 정의 데이터 {definitions.Count}개 등록");
        }

        [MenuItem("LastArk/테스트/영웅 10명 생성해 Console 출력", priority = 100)]
        public static void PrintSampleHeroes()
        {
            var database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            var balance = AssetDatabase.LoadAssetAtPath<BalanceConfig>(BalancePath);
            if (database == null || balance == null || !database.TryGet<SummonRateTable>("summon_mvp", out var rates))
            {
                Debug.LogError("[LastArk] 데이터가 없습니다. 먼저 LastArk > MVP 데이터 생성을 해 주세요.");
                return;
            }

            var random = new SeededRandom();
            var factory = new HeroFactory(database, balance, random);
            var now = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            for (var i = 0; i < 10; i++)
            {
                var star = WeightedRandom.PickIndex(random, rates.StarRates) + 1;
                var hero = factory.Create(star, now);
                Debug.Log(Describe(hero, database, balance));
            }
        }

        private static string Describe(HeroData hero, GameDatabase database, BalanceConfig balance)
        {
            var derived = StatCalculator.Calculate(hero, balance);
            var text = new StringBuilder();
            text.Append($"[영웅] {new string('★', hero.birthStar)} {hero.name} ({(hero.gender == Gender.Male ? "남" : "여")}, {hero.age}세)");
            text.Append($" / 출신: {NameOf<OriginDef>(database, hero.originId)}, {hero.originCountry}");
            text.Append($" / 직업: {NameOf<JobDef>(database, hero.jobId)} / 잠재력: {hero.potential}");
            text.Append($"\n  능력치 근{hero.baseStats.str} 민{hero.baseStats.agi} 체{hero.baseStats.vit} 지{hero.baseStats.intel} 감{hero.baseStats.sen} 정{hero.baseStats.wil} 운{hero.baseStats.luk} (합 {hero.baseStats.GetTotal()})");
            text.Append($" / HP {derived.MaxHp}, 전투력 {derived.Power}");
            text.Append("\n  성격: ").Append(JoinNames<PersonalityDef>(database, hero.personalityIds));
            var talentIds = new List<string>();
            foreach (var talent in hero.talents)
            {
                talentIds.Add(talent.talentId);
            }

            text.Append(" / 숨겨진 재능: ").Append(talentIds.Count == 0 ? "없음" : JoinNames<TalentDef>(database, talentIds));
            text.Append(" / 희망 직업: ").Append(JoinNames<JobDef>(database, hero.desiredJobIds));
            return text.ToString();
        }

        private static string NameOf<T>(GameDatabase database, string id) where T : DefinitionBase
        {
            return database.TryGet<T>(id, out var definition) ? definition.DisplayName : id;
        }

        private static string JoinNames<T>(GameDatabase database, List<string> ids) where T : DefinitionBase
        {
            var names = new List<string>();
            foreach (var id in ids)
            {
                names.Add(NameOf<T>(database, id));
            }

            return string.Join(", ", names);
        }

        private static string FolderFor(DefinitionBase definition)
        {
            switch (definition)
            {
                case OriginDef _: return "Origins";
                case JobDef _: return "Jobs";
                case PersonalityDef _: return "Personalities";
                case TalentDef _: return "Talents";
                case NameTableDef _: return "Names";
                case SummonRateTable _: return "Summon";
                case SkillDef _: return "Skills";
                case MonsterDef _: return "Monsters";
                case StageDef _: return "Stages";
                default: return "Misc";
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = path.Substring(0, path.LastIndexOf('/'));
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(path.LastIndexOf('/') + 1));
        }
    }
}
