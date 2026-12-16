#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// MVP 기본 데이터 묶음 (에디터 전용).
    /// - 에디터 메뉴 "LastArk > MVP 데이터 생성"이 이것으로 에셋 파일을 만든다.
    /// - 자동 테스트도 같은 데이터를 메모리에 만들어 사용한다.
    /// 에셋이 만들어진 뒤에는 Inspector에서 값을 고치면 되고, 이 파일은 "처음 값"의 기록이다.
    /// </summary>
    public static class MvpDataSet
    {
        public static List<DefinitionBase> CreateAll()
        {
            var all = new List<DefinitionBase>();
            all.AddRange(CreateJobs());
            all.AddRange(CreateOrigins());
            all.AddRange(CreatePersonalities());
            all.AddRange(CreateTalents());
            all.AddRange(CreateNameTables());
            all.AddRange(CreateSummonRateTables());
            all.AddRange(CreateSkills());
            all.AddRange(CreateMonsters());
            all.AddRange(CreateStages());
            return all;
        }

        public static List<StageDef> CreateStages()
        {
            // 2026-12-16 결정: 1~10단계 모두 위험 단계 (최초 클리어 전 영구 사망). 3~10단계는 Phase 4 2단계에서 추가
            // 보상: 경험치(영웅당)·골드는 승리마다, 최초 클리어 골드·소환석은 한 번만 (Docs/BALANCE.md)
            var outskirts = Stage("stage_01", "잿빛 들판 외곽", "안개가 옅은 방주 근처. 첫 정찰이지만 방심하면 돌아오지 못한다.");
            outskirts.EditorSetup(1, true, 5, "mon_ash_ghoul", "mon_ash_wolf", "mon_ash_wolf", "mon_ash_archer");
            outskirts.EditorSetRewards(60, 20, 50, 2);

            var depths = Stage("stage_02", "잿빛 들판 심부", "짙은 안개 속. 쓰러진 동료를 구하지 못하면 돌아오지 못한다.");
            depths.EditorSetup(2, true, 5, "mon_ash_ghoul", "mon_ash_ghoul", "mon_ash_wolf", "mon_ash_wolf",
                "mon_ash_archer");
            depths.EditorSetRewards(90, 30, 60, 2);

            return new List<StageDef> { outskirts, depths };
        }

        public static List<JobDef> CreateJobs()
        {
            // 전투: 사거리 (근접 1.2 / 원거리 5~6), 기본 공격 종류, 직업 스킬
            return new List<JobDef>
            {
                Job(JobDef.NoneId, "무직", "아직 직업이 없다. 훈련과 경험으로 직업을 얻는다.", CombatRole.None, 0,
                    1.2f, DamageType.Physical, ""),
                Job("job_swordsman", "검사", "검을 다루는 근접 전투 직업.", CombatRole.Melee, 1,
                    1.2f, DamageType.Physical, "skill_power_strike"),
                Job("job_shield_knight", "방패기사", "방패로 동료를 지키며 적의 공격을 받아낸다.", CombatRole.Tank, 1,
                    1.2f, DamageType.Physical, "skill_taunt"),
                Job("job_archer", "궁수", "활로 멀리서 적을 공격한다.", CombatRole.Ranged, 1,
                    6f, DamageType.Physical, "skill_aimed_shot"),
                Job("job_mage", "마법사", "마력으로 강력한 원거리 공격을 한다.", CombatRole.Caster, 1,
                    5.5f, DamageType.Magic, "skill_fireball"),
                Job("job_cleric", "성직자", "동료를 치유하고 보호한다.", CombatRole.Healer, 1,
                    5f, DamageType.Magic, "skill_heal")
            };
        }

        public static List<SkillDef> CreateSkills()
        {
            return new List<SkillDef>
            {
                Skill("skill_power_strike", "강타", "힘을 실어 적 하나를 강하게 벤다.",
                    SkillEffect.Damage, SkillTarget.CurrentEnemy, DamageType.Physical, 6f, 1.2f, 2f),
                Skill("skill_taunt", "도발", "주변 적의 시선을 끌어 일정 시간 자신만 공격하게 한다.",
                    SkillEffect.Taunt, SkillTarget.Self, DamageType.Physical, 10f, 0f, 0f, 3f, 4f),
                Skill("skill_aimed_shot", "조준 사격", "가장 약해진 적을 노려 쏜다.",
                    SkillEffect.Damage, SkillTarget.EnemyLowestHp, DamageType.Physical, 7f, 6f, 2.2f),
                Skill("skill_fireball", "화염구", "불덩이를 던져 대상 주변의 적까지 태운다.",
                    SkillEffect.Damage, SkillTarget.CurrentEnemy, DamageType.Magic, 8f, 5.5f, 1.6f, 1.5f),
                Skill("skill_heal", "치유", "가장 다친 동료의 상처를 치료한다.",
                    SkillEffect.Heal, SkillTarget.AllyLowestHpRatio, DamageType.Magic, 5f, 5f, 2f)
            };
        }

        public static List<MonsterDef> CreateMonsters()
        {
            // 잿빛 안개에 삼켜진 세계의 괴물들 (독자 설정). 수치는 1단계 기준 초안 — BALANCE.md
            var ghoul = Monster("mon_ash_ghoul", "잿빛 구울", "안개 속을 떠도는 굶주린 시체. 느리지만 질기다.");
            ghoul.EditorSetup(CombatRole.Melee, 160, 14, DamageType.Physical, 4, 2, 1.6f, 1.2f, 2.2f, 6, 4, 0.05f);

            var wolf = Monster("mon_ash_wolf", "잿빛 늑대", "재를 뒤집어쓴 늑대. 빠르게 달려들어 물어뜯는다.");
            wolf.EditorSetup(CombatRole.Melee, 110, 11, DamageType.Physical, 2, 2, 1.1f, 1.2f, 3.2f, 8, 12, 0.08f);

            var archer = Monster("mon_ash_archer", "잿빛 궁병", "안개에 잠식된 옛 병사. 멀리서 활을 쏜다.");
            archer.EditorSetup(CombatRole.Ranged, 100, 12, DamageType.Physical, 2, 3, 1.8f, 6f, 2f, 8, 6, 0.05f);

            return new List<MonsterDef> { ghoul, wolf, archer };
        }

        public static List<OriginDef> CreateOrigins()
        {
            // 능력치 비중 순서: 근력, 민첩, 체력, 지능, 감각, 정신, 행운
            return new List<OriginDef>
            {
                Origin("origin_farmer", "농부", "땅을 일구며 살아온 평범한 농부.", 1,
                    new StatWeights(1.3f, 0.9f, 1.4f, 0.7f, 1.0f, 1.1f, 0.9f), null,
                    "job_shield_knight", "job_cleric"),
                Origin("origin_miner", "광부", "어두운 갱도에서 곡괭이를 휘두르던 광부.", 1,
                    new StatWeights(1.5f, 0.8f, 1.4f, 0.6f, 1.0f, 1.1f, 0.8f), null,
                    "job_swordsman", "job_shield_knight"),
                Origin("origin_beggar", "거지", "거리에서 눈치와 운으로 살아남은 떠돌이.", 1,
                    new StatWeights(0.8f, 1.3f, 0.9f, 0.9f, 1.3f, 1.0f, 1.4f), null,
                    "job_archer", "job_swordsman"),
                Origin("origin_hunter", "사냥꾼", "숲에서 짐승을 쫓던 사냥꾼.", 2,
                    new StatWeights(1.0f, 1.4f, 1.0f, 0.7f, 1.5f, 0.9f, 1.0f), null,
                    "job_archer"),
                Origin("origin_guard", "경비병", "성문을 지키던 병사.", 2,
                    new StatWeights(1.3f, 1.0f, 1.4f, 0.7f, 1.1f, 1.1f, 0.8f), null,
                    "job_shield_knight", "job_swordsman"),
                Origin("origin_apprentice", "견습 마법사", "마탑에서 수련하던 견습생.", 2,
                    new StatWeights(0.7f, 0.9f, 0.8f, 1.6f, 1.1f, 1.3f, 1.0f), null,
                    "job_mage", "job_cleric"),
                Origin("origin_mercenary", "용병", "돈을 받고 전장을 떠돌던 용병.", 3,
                    new StatWeights(1.4f, 1.2f, 1.2f, 0.7f, 1.1f, 0.9f, 1.0f), "job_swordsman",
                    "job_swordsman", "job_archer"),
                Origin("origin_knight", "기사", "영주에게 충성을 맹세했던 기사.", 3,
                    new StatWeights(1.3f, 0.9f, 1.5f, 0.8f, 1.0f, 1.3f, 0.7f), "job_shield_knight",
                    "job_shield_knight", "job_swordsman"),
                Origin("origin_wizard", "마법사", "정식으로 마법을 익힌 마법사.", 3,
                    new StatWeights(0.6f, 0.9f, 0.8f, 1.7f, 1.1f, 1.3f, 1.0f), "job_mage",
                    "job_mage")
            };
        }

        public static List<PersonalityDef> CreatePersonalities()
        {
            return new List<PersonalityDef>
            {
                Personality("pers_diligent", "성실함", "시키지 않아도 스스로 추가 훈련을 한다.", "pers_lazy"),
                Personality("pers_lazy", "게으름", "훈련을 피하고 휴식을 좋아한다.", "pers_diligent"),
                Personality("pers_aggressive", "호전적", "대련을 신청하고 전투에 적극적이다."),
                Personality("pers_loyal", "충직함", "관리자의 명령을 잘 따른다.", "pers_rebellious"),
                Personality("pers_rebellious", "반항적", "마음에 들지 않는 명령은 거부할 수 있다.", "pers_loyal")
            };
        }

        public static List<TalentDef> CreateTalents()
        {
            return new List<TalentDef>
            {
                Talent("talent_sword_genius", "검술의 천재", "검술 숙련도를 더 빨리 얻는다.", true, 1f),
                Talent("talent_born_commander", "타고난 지휘관", "파티 전체의 전투 효율이 오른다.", true, 0.6f),
                Talent("talent_mana_affinity", "마력 친화", "마법을 더 빨리 배운다.", true, 1f),
                Talent("talent_indomitable", "불굴", "쓰러지기 직전에 전투 능력이 오른다.", true, 0.8f),
                Talent("talent_absolute_sense", "절대감각", "함정과 기습을 알아챈다.", true, 0.7f),
                Talent("talent_smith_hands", "대장장이의 손", "만드는 장비의 품질이 좋아진다.", true, 1f),
                Talent("talent_survival_instinct", "생존 본능", "치명적인 상황에서 살아남을 확률이 오른다.", true, 0.8f),
                Talent("talent_late_bloomer", "대기만성", "일정 레벨 이후 성장률이 크게 오른다.", true, 0.7f),
                Talent("talent_frail", "허약 체질", "체력이 잘 오르지 않는다.", false, 1f),
                Talent("talent_unlucky", "불운", "좀처럼 운이 따르지 않는다.", false, 1f)
            };
        }

        public static List<NameTableDef> CreateNameTables()
        {
            var valmora = ScriptableObject.CreateInstance<NameTableDef>();
            valmora.name = "names_valmora";
            valmora.EditorSetBasics("names_valmora", "발모라 대륙", "기사와 왕국의 땅. 원인 모를 잿빛 안개에 삼켜졌다.");
            valmora.EditorSetup(false,
                new[] { "아스텔 왕국", "로덴 공국", "카르세 자유도시" },
                new[] { "에런", "카일", "루벤", "다리엔", "토마스", "벨릭", "오스윈", "하랄", "레온", "시몬" },
                new[] { "엘리스", "마렌", "세라", "리아나", "이벳", "노라", "카트린", "헬가", "로웨나", "미라" },
                new[] { "그레이", "하트윈", "블랙우드", "스톤", "애시퍼드", "몰튼", "브라이스", "윈터" });

            var cheongun = ScriptableObject.CreateInstance<NameTableDef>();
            cheongun.name = "names_cheongun";
            cheongun.EditorSetBasics("names_cheongun", "청운 대륙", "무인과 도사의 땅. 하늘이 갈라지며 무너졌다.");
            cheongun.EditorSetup(true,
                new[] { "청운국", "화련국", "북진국" },
                new[] { "진혁", "무영", "서진", "태오", "한결", "도윤", "이현", "강후" },
                new[] { "연화", "수아", "설린", "하윤", "미령", "서하", "은비", "가람" },
                new[] { "백", "한", "서", "진", "연", "강", "윤", "류" });

            return new List<NameTableDef> { valmora, cheongun };
        }

        public static List<SummonRateTable> CreateSummonRateTables()
        {
            var mvp = ScriptableObject.CreateInstance<SummonRateTable>();
            mvp.name = "summon_mvp";
            mvp.EditorSetBasics("summon_mvp", "MVP 소환 확률", "1성 55% / 2성 33% / 3성 12% (C5)");
            mvp.EditorSetup(55f, 33f, 12f);

            var standard = ScriptableObject.CreateInstance<SummonRateTable>();
            standard.name = "summon_standard";
            standard.EditorSetBasics("summon_standard", "정식 소환 확률", "1성 50% / 2성 30% / 3성 15% / 4성 4% / 5성 1%");
            standard.EditorSetup(50f, 30f, 15f, 4f, 1f);

            return new List<SummonRateTable> { mvp, standard };
        }

        private static JobDef Job(string id, string displayName, string description, CombatRole role, int tier,
            float attackRange, DamageType damageType, string skillId)
        {
            var job = ScriptableObject.CreateInstance<JobDef>();
            job.name = id;
            job.EditorSetBasics(id, displayName, description);
            job.EditorSetup(role, tier);
            job.EditorSetupCombat(attackRange, damageType, skillId);
            return job;
        }

        private static SkillDef Skill(string id, string displayName, string description, SkillEffect effect,
            SkillTarget target, DamageType damageType, float cooldown, float range, float power,
            float areaRadius = 0f, float duration = 0f)
        {
            var skill = ScriptableObject.CreateInstance<SkillDef>();
            skill.name = id;
            skill.EditorSetBasics(id, displayName, description);
            skill.EditorSetup(effect, target, damageType, cooldown, range, power, areaRadius, duration);
            return skill;
        }

        private static MonsterDef Monster(string id, string displayName, string description)
        {
            var monster = ScriptableObject.CreateInstance<MonsterDef>();
            monster.name = id;
            monster.EditorSetBasics(id, displayName, description);
            return monster;
        }

        private static StageDef Stage(string id, string displayName, string description)
        {
            var stage = ScriptableObject.CreateInstance<StageDef>();
            stage.name = id;
            stage.EditorSetBasics(id, displayName, description);
            return stage;
        }

        private static OriginDef Origin(string id, string displayName, string description, int star,
            StatWeights weights, string startingJob, params string[] preferredJobs)
        {
            var origin = ScriptableObject.CreateInstance<OriginDef>();
            origin.name = id;
            origin.EditorSetBasics(id, displayName, description);
            origin.EditorSetup(star, weights, startingJob, preferredJobs);
            return origin;
        }

        private static PersonalityDef Personality(string id, string displayName, string description,
            params string[] exclusiveWith)
        {
            var personality = ScriptableObject.CreateInstance<PersonalityDef>();
            personality.name = id;
            personality.EditorSetBasics(id, displayName, description);
            personality.EditorSetup(1f, exclusiveWith);
            return personality;
        }

        private static TalentDef Talent(string id, string displayName, string description, bool positive,
            float weight)
        {
            var talent = ScriptableObject.CreateInstance<TalentDef>();
            talent.name = id;
            talent.EditorSetBasics(id, displayName, description);
            talent.EditorSetup(positive, weight);
            return talent;
        }
    }
}
#endif
