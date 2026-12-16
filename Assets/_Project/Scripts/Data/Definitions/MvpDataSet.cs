#if UNITY_EDITOR
using System.Collections.Generic;
using LastArk.Data.Runtime;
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
            depths.EditorSetMission(MissionType.Annihilation, 1.15f, 1.1f);
            depths.EditorSetRewards(90, 30, 60, 2);

            // 1~10단계 지역: 몰락한 왕국 (보스 5단계 몰락한 근위대장, 10단계 타락한 기사왕)
            // 몬스터 강화 배율(체력·공격력)은 보스에게는 적용하지 않는다. 수치는 Phase 4 3단계에서 모의 전투로 조정
            var village = Stage("stage_03", "버려진 마을 어귀", "주민이 사라진 마을. 주술사가 괴물들의 상처를 아물게 한다.");
            village.EditorSetup(3, true, 5, "mon_ash_ghoul", "mon_ash_ghoul", "mon_ash_wolf", "mon_ash_archer",
                "mon_ash_shaman");
            village.EditorSetMission(MissionType.Annihilation, 1.35f, 1.25f);
            village.EditorSetRewards(130, 40, 80, 2);

            var square = Stage("stage_04", "버려진 마을 광장", "녹슨 갑옷의 망령이 광장을 지킨다. 마녀의 불길을 조심하라.");
            square.EditorSetup(4, true, 5, "mon_ash_knight", "mon_ash_ghoul", "mon_ash_wolf", "mon_ash_wolf",
                "mon_ash_hexer");
            square.EditorSetMission(MissionType.Annihilation, 1.25f, 1.2f);
            square.EditorSetRewards(180, 50, 100, 3);

            var gate = Stage("stage_05", "무너진 성문", "[보스] 왕국의 마지막 성문. 근위대장은 죽어서도 문을 지킨다. 대장을 쓰러뜨리면 승리.");
            gate.EditorSetup(5, true, 5, "mon_boss_captain", "mon_ash_ghoul", "mon_ash_ghoul", "mon_ash_archer");
            gate.EditorSetMission(MissionType.BossHunt, 1.3f, 1.25f);
            gate.EditorSetRewards(260, 80, 150, 5);
            gate.EditorSetAscensionStones(5, 0.35f); // 승급석은 보스 단계에서만 (Phase 5 2단계)

            var streets = Stage("stage_06", "잿빛 시가지", "무너진 상점가. 골목마다 무언가가 숨어 있다.");
            streets.EditorSetup(6, true, 5, "mon_ash_knight", "mon_ash_ghoul", "mon_ash_ghoul", "mon_ash_archer",
                "mon_ash_hexer");
            streets.EditorSetMission(MissionType.Annihilation, 1.85f, 1.7f);
            streets.EditorSetRewards(330, 90, 150, 3);

            var cathedral = Stage("stage_07", "무너진 대성당", "기도 대신 저주가 울려 퍼지는 곳.");
            cathedral.EditorSetup(7, true, 5, "mon_ash_knight", "mon_ash_knight", "mon_ash_wolf", "mon_ash_shaman",
                "mon_ash_hexer");
            cathedral.EditorSetMission(MissionType.Annihilation, 1.85f, 1.7f);
            cathedral.EditorSetRewards(420, 100, 180, 3);

            var wall = Stage("stage_08", "왕성 외벽", "성벽 위에서 화살이 쏟아진다.");
            wall.EditorSetup(8, true, 5, "mon_ash_knight", "mon_ash_ghoul", "mon_ash_ghoul", "mon_ash_archer",
                "mon_ash_archer", "mon_ash_shaman");
            wall.EditorSetMission(MissionType.Annihilation, 2f, 1.8f);
            wall.EditorSetRewards(520, 120, 200, 3);

            var corridor = Stage("stage_09", "왕성 회랑", "옥좌로 이어지는 긴 회랑. 왕의 마지막 기사들이 길을 막는다.");
            corridor.EditorSetup(9, true, 5, "mon_ash_knight", "mon_ash_knight", "mon_ash_wolf", "mon_ash_wolf",
                "mon_ash_hexer", "mon_ash_shaman");
            corridor.EditorSetMission(MissionType.Annihilation, 1.9f, 1.8f);
            corridor.EditorSetRewards(630, 140, 220, 3);

            var throne = Stage("stage_10", "옥좌의 방", "[보스] 안개의 근원 중 하나. 타락한 기사왕을 쓰러뜨리면 승리.");
            throne.EditorSetup(10, true, 5, "mon_boss_fallen_king", "mon_ash_knight", "mon_ash_knight", "mon_ash_shaman");
            throne.EditorSetMission(MissionType.BossHunt, 1.35f, 1.35f);
            throne.EditorSetRewards(800, 200, 300, 5);
            throne.EditorSetAscensionStones(8, 0.35f);

            return new List<StageDef> { outskirts, depths, village, square, gate, streets, cathedral, wall, corridor, throne };
        }

        public static List<JobDef> CreateJobs()
        {
            // 전투: 사거리 (근접 1.2 / 원거리 5~6), 기본 공격 종류, 직업 스킬
            // 전직 적성 (Phase 5): 무직이 고른 전투 방식으로 한 행동 횟수 × 점수, 필요 점수가 차면 전직 가능
            var swordsman = Job("job_swordsman", "검사", "검을 다루는 근접 전투 직업.", CombatRole.Melee, 1,
                1.2f, DamageType.Physical, "skill_power_strike");
            // 근접은 다가가는 시간이 있어 명중 횟수가 적다(전투당 약 8회) → 1회 2점. 나머지는 전투당 약 15~20점 → 승리 8~10번이면 전직
            swordsman.EditorSetupAptitude(FightStyle.Melee, AptitudeMetric.HitsLanded, 2f, 150);

            var shieldKnight = Job("job_shield_knight", "방패기사", "방패로 동료를 지키며 적의 공격을 받아낸다.", CombatRole.Tank, 1,
                1.2f, DamageType.Physical, "skill_taunt");
            shieldKnight.EditorSetupAptitude(FightStyle.Melee, AptitudeMetric.HitsReceived, 1f, 150);

            var archer = Job("job_archer", "궁수", "활로 멀리서 적을 공격한다.", CombatRole.Ranged, 1,
                6f, DamageType.Physical, "skill_aimed_shot");
            archer.EditorSetupAptitude(FightStyle.Ranged, AptitudeMetric.HitsLanded, 1f, 150);

            var mage = Job("job_mage", "마법사", "마력으로 강력한 원거리 공격을 한다.", CombatRole.Caster, 1,
                5.5f, DamageType.Magic, "skill_fireball");
            mage.EditorSetupAptitude(FightStyle.Magic, AptitudeMetric.HitsLanded, 1f, 150);

            var cleric = Job("job_cleric", "성직자", "동료를 치유하고 보호한다.", CombatRole.Healer, 1,
                5f, DamageType.Magic, "skill_heal");
            cleric.EditorSetupAptitude(FightStyle.Heal, AptitudeMetric.Heals, 4f, 150);

            return new List<JobDef>
            {
                Job(JobDef.NoneId, "무직", "아직 직업이 없다. 훈련과 경험으로 직업을 얻는다.", CombatRole.None, 0,
                    1.2f, DamageType.Physical, ""),
                swordsman, shieldKnight, archer, mage, cleric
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
                    SkillEffect.Heal, SkillTarget.AllyLowestHpRatio, DamageType.Magic, 5f, 5f, 2f),

                // 무직 "치유" 전투 방식 (Phase 5). 마법 공격력이 절반으로 줄어든 상태에서 쓰므로 성직자의 절반쯤 효과
                Skill("skill_novice_heal", "응급 처치", "서툰 솜씨로 다친 동료의 상처를 싸맨다.",
                    SkillEffect.Heal, SkillTarget.AllyLowestHpRatio, DamageType.Magic, 6f, 5f, 2f),

                // 몬스터 스킬
                Skill("skill_crushing_blow", "분쇄 일격", "녹슨 철퇴로 내리쳐 큰 피해를 준다.",
                    SkillEffect.Damage, SkillTarget.CurrentEnemy, DamageType.Physical, 8f, 1.2f, 1.8f),
                Skill("skill_ash_mend", "잿빛 봉합", "재를 엮어 동료 괴물의 상처를 메운다.",
                    SkillEffect.Heal, SkillTarget.AllyLowestHpRatio, DamageType.Magic, 7f, 5f, 2f),
                Skill("skill_ash_burst", "잿불 폭발", "잿불을 터뜨려 대상 주변을 함께 태운다.",
                    SkillEffect.Damage, SkillTarget.CurrentEnemy, DamageType.Magic, 9f, 5.5f, 1.4f, 1.5f),
                Skill("skill_cleave", "휩쓸기", "큰 무기를 휘둘러 앞의 적들을 한꺼번에 벤다.",
                    SkillEffect.Damage, SkillTarget.CurrentEnemy, DamageType.Physical, 7f, 1.5f, 1.5f, 2f),
                Skill("skill_kings_wrath", "왕의 분노", "분노한 기사왕이 검을 내리꽂아 주변을 휩쓴다.",
                    SkillEffect.Damage, SkillTarget.CurrentEnemy, DamageType.Physical, 6f, 1.5f, 1.8f, 3f)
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

            // Phase 4: 3~10단계용 (단계 배율로 강해진다)
            var knight = Monster("mon_ash_knight", "녹슨 망령 기사", "왕국을 지키던 기사의 망령. 단단하고 묵직하다.");
            knight.EditorSetup(CombatRole.Tank, 260, 13, DamageType.Physical, 10, 2, 1.8f, 1.2f, 2f, 7, 3, 0.05f,
                false, "skill_crushing_blow");

            var shaman = Monster("mon_ash_shaman", "잿빛 주술사", "재를 엮어 동료 괴물을 치료한다. 먼저 노려야 한다.");
            shaman.EditorSetup(CombatRole.Healer, 110, 10, DamageType.Magic, 2, 6, 1.8f, 5f, 2f, 8, 6, 0.05f,
                false, "skill_ash_mend");

            var hexer = Monster("mon_ash_hexer", "잿불 마녀", "멀리서 잿불을 터뜨려 여럿을 함께 태운다.");
            hexer.EditorSetup(CombatRole.Caster, 90, 14, DamageType.Magic, 1, 5, 2f, 5.5f, 2f, 8, 5, 0.05f,
                false, "skill_ash_burst");

            // 보스 (단계 배율 미적용). HP 50% 아래로 내려가면 분노
            var captain = Monster("mon_boss_captain", "몰락한 근위대장", "죽어서도 성문을 지키는 근위대장. 분노하면 더 빠르고 거칠어진다.");
            captain.EditorSetup(CombatRole.Melee, 1100, 21, DamageType.Physical, 8, 4, 1.6f, 1.4f, 2.4f, 10, 4, 0.08f,
                true, "skill_cleave");
            captain.EditorSetupEnrage(0.5f, 1.3f, 0.8f);

            var king = Monster("mon_boss_fallen_king", "타락한 기사왕", "안개에 삼켜진 왕. 분노하면 주변 모두를 휩쓰는 일격을 쓴다.");
            king.EditorSetup(CombatRole.Melee, 1600, 22, DamageType.Physical, 14, 8, 1.5f, 1.5f, 2.5f, 12, 5, 0.1f,
                true, "skill_cleave");
            king.EditorSetupEnrage(0.5f, 1.4f, 0.75f, "skill_kings_wrath");

            return new List<MonsterDef> { ghoul, wolf, archer, knight, shaman, hexer, captain, king };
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
            // Phase 5 3단계: 발견 조건(전투 한 번 기준, 채울 때마다 30%) + 효과(발견 전에도 적용). BALANCE.md "재능"
            var swordGenius = Talent("talent_sword_genius", "검술의 천재", "검을 익히는 속도가 남다르다. 물리 공격력 +10%, 검사 적성 +50%.", true, 1f);
            swordGenius.EditorSetDiscovery(TalentTrigger.MeleeHits, 10);
            swordGenius.EditorSetStatEffects(physicalRatio: 0.1f);
            swordGenius.EditorSetGrowthEffects(0.5f, new[] { "job_swordsman" });

            var commander = Talent("talent_born_commander", "타고난 지휘관", "위기에서 동료를 움직이는 법을 안다. 파티 시작 지휘 포인트 +1.", true, 0.6f);
            commander.EditorSetDiscovery(TalentTrigger.PartyRescue, 1);
            commander.EditorSetBattleEffects(commandBonus: 1);

            var mana = Talent("talent_mana_affinity", "마력 친화", "마력이 몸에 잘 스며든다. 마법 공격력 +10%, 마법사·성직자 적성 +50%.", true, 1f);
            mana.EditorSetDiscovery(TalentTrigger.MagicActions, 10);
            mana.EditorSetStatEffects(magicRatio: 0.1f);
            mana.EditorSetGrowthEffects(0.5f, new[] { "job_mage", "job_cleric" });

            var indomitable = Talent("talent_indomitable", "불굴", "쓰러지기 직전에 더 강해진다. HP 30% 이하에서 공격력 +30%.", true, 0.8f);
            indomitable.EditorSetDiscovery(TalentTrigger.SurvivedLowHp, 0.5f);
            indomitable.EditorSetBattleEffects(0.3f, 0.3f);

            var sense = Talent("talent_absolute_sense", "절대감각", "공격과 기습을 먼저 알아챈다. 회피 +10.", true, 0.7f);
            sense.EditorSetDiscovery(TalentTrigger.Evasions, 3);
            sense.EditorSetStatEffects(evasion: 10);

            // 장비가 생기는 Phase 6에서 효과·발견 조건을 정한다
            var smith = Talent("talent_smith_hands", "대장장이의 손", "만드는 장비의 품질이 좋아진다.", true, 1f);

            var survival = Talent("talent_survival_instinct", "생존 본능", "쓰러져도 쉽게 숨이 끊어지지 않는다. 구조 시간 +5초.", true, 0.8f);
            survival.EditorSetDiscovery(TalentTrigger.WasRescued, 1);
            survival.EditorSetBattleEffects(rescueBonus: 5f);

            var lateBloomer = Talent("talent_late_bloomer", "대기만성", "늦게 피는 꽃. Lv15부터 능력치 성장 ×1.5.", true, 0.7f);
            lateBloomer.EditorSetDiscovery(TalentTrigger.ReachedLevel, 15);
            lateBloomer.EditorSetGrowthEffects(0f, new string[0], 15, 1.5f);

            var frail = Talent("talent_frail", "허약 체질", "몸이 약해 쉽게 쓰러진다. 최대 HP −10%.", false, 1f);
            frail.EditorSetDiscovery(TalentTrigger.Downed, 1);
            frail.EditorSetStatEffects(-0.1f);

            var unlucky = Talent("talent_unlucky", "불운", "좀처럼 운이 따르지 않는다. 치명타 확률 −3%p.", false, 1f);
            unlucky.EditorSetDiscovery(TalentTrigger.Misses, 2);
            unlucky.EditorSetStatEffects(critBonus: -0.03f);

            return new List<TalentDef>
            {
                swordGenius, commander, mana, indomitable, sense, smith, survival, lateBloomer, frail, unlucky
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
