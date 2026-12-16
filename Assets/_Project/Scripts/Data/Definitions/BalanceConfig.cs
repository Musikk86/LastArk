using LastArk.Data.Runtime;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 밸런스 수치 모음. 코드에 숫자를 직접 쓰지 않고 여기서 관리한다.
    /// 값을 바꾸면 Docs/BALANCE.md도 함께 갱신한다.
    /// </summary>
    [CreateAssetMenu(fileName = "BalanceConfig", menuName = "LastArk/Balance Config")]
    public sealed class BalanceConfig : ScriptableObject
    {
        [Header("영웅 보유 한도 (= 거점 수용 인원)")]
        [Tooltip("거점 Lv1부터 순서대로. 기본값: 10, 20, 40, 70, 100, 150, 200")]
        [SerializeField] private int[] heroCapByBaseLevel = { 10, 20, 40, 70, 100, 150, 200 };

        [Tooltip("테스트용 덮어쓰기. 0이면 사용하지 않는다.")]
        [SerializeField] private int heroCapOverride;

        [Header("오프라인")]
        [Tooltip("오프라인 보상 최대 시간")]
        [SerializeField] private float offlineMaxHours = 12f;

        [Header("행동 기록")]
        [Tooltip("영웅별로 보관할 일반 기록 최대 개수 (중요 기록은 제외)")]
        [SerializeField] private int logMaxEntriesPerHero = 100;

        [Header("소환")]
        [Tooltip("사용할 소환 확률표 (SummonRateTable id). MVP: summon_mvp")]
        [SerializeField] private string activeSummonTableId = "summon_mvp";

        [Tooltip("영웅 1명 소환에 드는 소환석 개수")]
        [Min(0)]
        [SerializeField] private int summonStoneCost = 1;

        [Tooltip("여러 번 소환 버튼의 횟수")]
        [Min(1)]
        [SerializeField] private int multiSummonCount = 10;

        [Header("새 게임 시작 자원")]
        [SerializeField] private int startingSummonStones = 10;
        [SerializeField] private int startingGold = 0;

        [Header("은퇴 (C12)")]
        [Tooltip("단순 은퇴 보상: 승급석 = 태생 등급 × 이 값")]
        [Min(0)]
        [SerializeField] private int retireAscensionStonesPerBirthStar = 1;

        [Header("영웅 생성 - 잠재력 (F, E, D, C, B, A, S, SS, SSS 순서)")]
        [Tooltip("잠재력 등급별 생성 확률(%)")]
        [SerializeField] private float[] potentialRates = { 10f, 18f, 22f, 20f, 14f, 9f, 5f, 1.6f, 0.4f };

        [Tooltip("잠재력 등급별 성장률 배율")]
        [SerializeField] private float[] potentialGrowthMultipliers = { 0.6f, 0.75f, 0.9f, 1f, 1.15f, 1.3f, 1.5f, 1.75f, 2f };

        [Header("잠재력 공개 (2026-12-16 결정: 대략만 공개)")]
        [Tooltip("이 레벨에 도달하면 정확한 잠재력 등급이 공개된다")]
        [Min(1)]
        [SerializeField] private int potentialRevealLevel = 10;

        [Tooltip("이 등급 이상이면 '보통'으로 표시 (기본 C)")]
        [SerializeField] private Potential potentialBandMediumMin = Potential.C;

        [Tooltip("이 등급 이상이면 '높음'으로 표시 (기본 A)")]
        [SerializeField] private Potential potentialBandHighMin = Potential.A;

        [Header("영웅 생성 - 초기 능력치 (1성부터 순서대로)")]
        [Tooltip("태생 등급별 기본 능력치 7종 합계 최소값")]
        [SerializeField] private int[] baseStatTotalMin = { 35, 45, 55, 65, 75 };

        [Tooltip("태생 등급별 기본 능력치 7종 합계 최대값")]
        [SerializeField] private int[] baseStatTotalMax = { 45, 55, 65, 75, 85 };

        [Tooltip("잠재력 C 기준, 레벨 1당 능력치 1종의 평균 성장량")]
        [SerializeField] private float baseGrowthPerLevel = 1f;

        [Tooltip("능력치 분배·성장률에 섞는 무작위 폭 (0.15 = ±15%)")]
        [Range(0f, 0.5f)]
        [SerializeField] private float statRandomSpread = 0.15f;

        [Header("영웅 생성 - 기타")]
        [SerializeField] private int heroAgeMin = 16;
        [SerializeField] private int heroAgeMax = 45;

        [Tooltip("성격 개수별 확률: [1개, 2개, 3개]")]
        [SerializeField] private float[] personalityCountRates = { 60f, 35f, 5f };

        [Tooltip("재능 개수별 확률: [0개, 1개, 2개]")]
        [SerializeField] private float[] talentCountRates = { 40f, 45f, 15f };

        [Tooltip("소환 직후 충성도")]
        [Range(0, 100)]
        [SerializeField] private int initialLoyalty = 50;

        [Header("파생 능력치 공식 (Docs/BALANCE.md)")]
        [SerializeField] private float hpBase = 100f;
        [SerializeField] private float hpPerVit = 12f;
        [SerializeField] private float hpPerLevel = 8f;
        [SerializeField] private float physicalAttackPerStr = 2f;
        [SerializeField] private float magicAttackPerInt = 2.2f;
        [SerializeField] private float physicalDefensePerVit = 1f;
        [SerializeField] private float magicDefensePerWil = 1f;
        [Tooltip("기본 공격 간격(초)")]
        [SerializeField] private float baseAttackInterval = 1.5f;
        [Tooltip("AGI 1당 공격속도 증가 비율")]
        [SerializeField] private float attackSpeedPerAgi = 0.01f;
        [SerializeField] private float critChanceBase = 0.05f;
        [SerializeField] private float critChancePerLuk = 0.002f;
        [Tooltip("전투력 = HP×가중치 + 공격력×가중치 + 방어력×가중치")]
        [SerializeField] private float powerHpWeight = 0.1f;
        [SerializeField] private float powerAttackWeight = 1f;
        [SerializeField] private float powerDefenseWeight = 0.5f;

        [Header("전투 진행 (Phase 3)")]
        [Tooltip("전투 논리 1틱의 길이(초)")]
        [SerializeField] private float battleTickSeconds = 0.1f;

        [Tooltip("전투 제한 시간(초). 넘으면 시간 초과(패배)")]
        [SerializeField] private float battleTimeLimitSeconds = 180f;

        [Tooltip("스킬 첫 사용까지 대기 = 쿨타임 × 이 비율")]
        [Range(0f, 1f)]
        [SerializeField] private float skillInitialCooldownRatio = 0.5f;

        [Tooltip("회복 스킬은 HP 비율이 이 값 이하인 아군에게만 쓴다")]
        [Range(0f, 1f)]
        [SerializeField] private float healThreshold = 0.7f;

        [Tooltip("직업이 없거나 전투 설정이 없는 영웅의 기본 공격 사거리")]
        [SerializeField] private float defaultMeleeRange = 1.2f;

        [Tooltip("영웅 기본 이동 속도 (좌표 단위/초)")]
        [SerializeField] private float heroBaseMoveSpeed = 2.5f;

        [Tooltip("AGI 1당 이동 속도 증가 비율")]
        [SerializeField] private float moveSpeedPerAgi = 0.01f;

        [Header("생존 (Phase 3, C6·C7)")]
        [Tooltip("전투 불능 후 구조할 수 있는 시간(초). 넘기면 위험 전투에서 영구 사망")]
        [SerializeField] private float rescueTimeSeconds = 15f;

        [Tooltip("구조 명령 비용 (지휘 포인트)")]
        [SerializeField] private int rescueCommandCost = 2;

        [Tooltip("구조하러 간 영웅이 이 거리 안에 들어가면 구조 완료")]
        [SerializeField] private float rescueReachDistance = 1.2f;

        [Tooltip("전투 시작 지휘 포인트")]
        [SerializeField] private int commandPointsStart = 5;

        [Tooltip("지휘 포인트 최대치")]
        [SerializeField] private int commandPointsMax = 10;

        [Tooltip("지휘 포인트 1 회복에 걸리는 시간(초)")]
        [SerializeField] private float commandPointRegenSeconds = 10f;

        [Tooltip("중상 회복 시간(시간). 의무실 레벨 보정은 Phase 6")]
        [SerializeField] private float heavyInjuryHours = 6f;

        [Tooltip("경상 회복 시간(시간)")]
        [SerializeField] private float lightInjuryHours = 1f;

        public float RescueTimeSeconds => rescueTimeSeconds;
        public int RescueCommandCost => rescueCommandCost;
        public float RescueReachDistance => rescueReachDistance;
        public int CommandPointsStart => commandPointsStart;
        public int CommandPointsMax => commandPointsMax;
        public float CommandPointRegenSeconds => commandPointRegenSeconds;
        public float HeavyInjuryHours => heavyInjuryHours;
        public float LightInjuryHours => lightInjuryHours;

        [Header("성장 (Phase 4 1단계: 경험치·레벨업)")]
        [Tooltip("현재 등급별 최대 레벨 (1성부터 순서대로)")]
        [SerializeField] private int[] maxLevelByStar = { 10, 20, 30, 40, 50, 70, 100 };

        [Tooltip("레벨 n → n+1 필요 경험치 = 기본 × n^지수 (반올림)")]
        [SerializeField] private float expCurveBase = 50f;
        [SerializeField] private float expCurveExponent = 1.6f;

        [Tooltip("승리하지 못했을 때(전멸·시간 초과·후퇴) 살아남은 영웅이 받는 경험치 비율")]
        [Range(0f, 1f)] [SerializeField] private float nonVictoryExpRatio = 0.25f;

        [Header("보상 (Phase 4 1단계)")]
        [Tooltip("이미 클리어한 단계를 다시 이겼을 때 소환석 1개가 나올 확률")]
        [Range(0f, 1f)] [SerializeField] private float repeatClearSummonStoneChance = 0.1f;

        [Header("무직 전투 방식·전직 (Phase 5 1단계)")]
        [Tooltip("무직의 원거리·마법·치유 방식 공격력 배율 (약한 흉내)")]
        [Range(0f, 1f)] [SerializeField] private float noviceStylePowerRatio = 0.5f;

        [Tooltip("무직의 원거리·마법·치유 방식 사거리")]
        [SerializeField] private float noviceRangedRange = 5f;

        [Tooltip("무직 치유 방식이 쓰는 스킬 (SkillDef id)")]
        [SerializeField] private string noviceHealSkillId = "skill_novice_heal";

        [Tooltip("전투 한 번에 직업 하나에 쌓을 수 있는 적성 최대치")]
        [Min(0)] [SerializeField] private int aptitudeMaxPerBattle = 30;

        [Header("재능 (Phase 5)")]
        [Tooltip("조건을 채우지 못해도 전투 한 번마다 숨은 재능 하나하나가 드러날 확률 (우연한 발견)")]
        [Range(0f, 1f)] [SerializeField] private float talentRandomDiscoveryChance = 0.02f;

        [Tooltip("희망 직업으로 전직하면 충성도 변화 (C2)")]
        [SerializeField] private int desiredJobChangeLoyalty = 10;

        [Tooltip("희망하지 않은 직업으로 전직하면 충성도 변화 (C2)")]
        [SerializeField] private int undesiredJobChangeLoyalty = -15;

        [Tooltip("이 성격이면 희망 외 전직의 충성도 변화를 아래 값으로 바꾼다 (충직함)")]
        [SerializeField] private string loyalPersonalityId = "pers_loyal";
        [SerializeField] private int loyalUndesiredJobChangeLoyalty = -5;

        [Tooltip("이 성격이면 희망 외 전직의 충성도 변화를 아래 값으로 바꾼다 (반항적)")]
        [SerializeField] private string rebelliousPersonalityId = "pers_rebellious";
        [SerializeField] private int rebelliousUndesiredJobChangeLoyalty = -25;

        [Header("승급 (Phase 5 2단계) — 비용은 태생과 무관, 현재 등급 기준 (C4)")]
        [Tooltip("MVP에서 승급으로 오를 수 있는 최고 등급")]
        [Range(1, 7)] [SerializeField] private int ascensionMaxStar = 4;

        [Tooltip("현재 등급별 승급석 비용 (1→2, 2→3, 3→4, …)")]
        [SerializeField] private int[] ascensionStoneCost = { 2, 4, 8, 12, 16, 20 };

        [Tooltip("현재 등급별 골드 비용 (1→2, 2→3, 3→4, …)")]
        [SerializeField] private int[] ascensionGoldCost = { 300, 800, 2000, 4000, 7000, 10000 };

        [Tooltip("이 등급 이상에서 승급하려면 1차 직업이 있어야 한다 (2 = 2→3성부터, 무직은 2성까지)")]
        [Min(1)] [SerializeField] private int ascensionJobRequiredFromStar = 2;

        public int AscensionMaxStar => ascensionMaxStar;
        public int AscensionJobRequiredFromStar => ascensionJobRequiredFromStar;

        public int AscensionStoneCost(int currentStar)
        {
            return ascensionStoneCost[Mathf.Clamp(currentStar - 1, 0, ascensionStoneCost.Length - 1)];
        }

        public int AscensionGoldCost(int currentStar)
        {
            return ascensionGoldCost[Mathf.Clamp(currentStar - 1, 0, ascensionGoldCost.Length - 1)];
        }

        public float NoviceStylePowerRatio => noviceStylePowerRatio;
        public float NoviceRangedRange => noviceRangedRange;
        public string NoviceHealSkillId => noviceHealSkillId;
        public int AptitudeMaxPerBattle => aptitudeMaxPerBattle;
        public float TalentRandomDiscoveryChance => talentRandomDiscoveryChance;
        public int DesiredJobChangeLoyalty => desiredJobChangeLoyalty;
        public int UndesiredJobChangeLoyalty => undesiredJobChangeLoyalty;
        public string LoyalPersonalityId => loyalPersonalityId;
        public int LoyalUndesiredJobChangeLoyalty => loyalUndesiredJobChangeLoyalty;
        public string RebelliousPersonalityId => rebelliousPersonalityId;
        public int RebelliousUndesiredJobChangeLoyalty => rebelliousUndesiredJobChangeLoyalty;

        public int[] MaxLevelByStar => maxLevelByStar;
        public float ExpCurveBase => expCurveBase;
        public float ExpCurveExponent => expCurveExponent;
        public float NonVictoryExpRatio => nonVictoryExpRatio;
        public float RepeatClearSummonStoneChance => repeatClearSummonStoneChance;

        [Header("피해 공식 (Phase 3)")]
        [Tooltip("명중률 = 기본 + (명중 − 회피) × 계수, 최소~최대로 제한")]
        [SerializeField] private float hitChanceBase = 0.9f;
        [SerializeField] private float hitChancePerPoint = 0.005f;
        [SerializeField] private float hitChanceMin = 0.6f;
        [SerializeField] private float hitChanceMax = 0.99f;

        [Tooltip("받는 피해 = 공격력 × 상수 / (상수 + 방어력)")]
        [SerializeField] private float defenseConstant = 100f;

        [Tooltip("치명타 피해 배율")]
        [SerializeField] private float critDamageMultiplier = 1.5f;

        [Tooltip("피해 무작위 폭 (0.05 = ±5%)")]
        [Range(0f, 0.5f)]
        [SerializeField] private float damageVariance = 0.05f;

        public float BattleTickSeconds => battleTickSeconds;
        public float BattleTimeLimitSeconds => battleTimeLimitSeconds;
        public float SkillInitialCooldownRatio => skillInitialCooldownRatio;
        public float HealThreshold => healThreshold;
        public float DefaultMeleeRange => defaultMeleeRange;
        public float HeroBaseMoveSpeed => heroBaseMoveSpeed;
        public float MoveSpeedPerAgi => moveSpeedPerAgi;
        public float HitChanceBase => hitChanceBase;
        public float HitChancePerPoint => hitChancePerPoint;
        public float HitChanceMin => hitChanceMin;
        public float HitChanceMax => hitChanceMax;
        public float DefenseConstant => defenseConstant;
        public float CritDamageMultiplier => critDamageMultiplier;
        public float DamageVariance => damageVariance;

#if UNITY_EDITOR
        /// <summary>테스트 전용: 피해 무작위 폭을 바꾼다 (0이면 항상 같은 피해).</summary>
        public void EditorSetDamageVariance(float value)
        {
            damageVariance = value;
        }
#endif

        public float OfflineMaxHours => offlineMaxHours;
        public int LogMaxEntriesPerHero => logMaxEntriesPerHero;

        public string ActiveSummonTableId => activeSummonTableId;
        public int SummonStoneCost => summonStoneCost;
        public int MultiSummonCount => multiSummonCount;
        public int StartingSummonStones => startingSummonStones;
        public int StartingGold => startingGold;
        public int RetireAscensionStonesPerBirthStar => retireAscensionStonesPerBirthStar;

        public int PotentialRevealLevel => potentialRevealLevel;
        public Potential PotentialBandMediumMin => potentialBandMediumMin;
        public Potential PotentialBandHighMin => potentialBandHighMin;

        public float[] PotentialRates => potentialRates;
        public float BaseGrowthPerLevel => baseGrowthPerLevel;
        public float StatRandomSpread => statRandomSpread;
        public int HeroAgeMin => heroAgeMin;
        public int HeroAgeMax => heroAgeMax;
        public float[] PersonalityCountRates => personalityCountRates;
        public float[] TalentCountRates => talentCountRates;
        public int InitialLoyalty => initialLoyalty;

        public float HpBase => hpBase;
        public float HpPerVit => hpPerVit;
        public float HpPerLevel => hpPerLevel;
        public float PhysicalAttackPerStr => physicalAttackPerStr;
        public float MagicAttackPerInt => magicAttackPerInt;
        public float PhysicalDefensePerVit => physicalDefensePerVit;
        public float MagicDefensePerWil => magicDefensePerWil;
        public float BaseAttackInterval => baseAttackInterval;
        public float AttackSpeedPerAgi => attackSpeedPerAgi;
        public float CritChanceBase => critChanceBase;
        public float CritChancePerLuk => critChancePerLuk;
        public float PowerHpWeight => powerHpWeight;
        public float PowerAttackWeight => powerAttackWeight;
        public float PowerDefenseWeight => powerDefenseWeight;

        public float GetPotentialGrowthMultiplier(int potentialIndex)
        {
            return potentialGrowthMultipliers[Mathf.Clamp(potentialIndex, 0, potentialGrowthMultipliers.Length - 1)];
        }

        /// <summary>태생 등급(1~5)의 기본 능력치 합계 범위.</summary>
        public void GetBaseStatTotalRange(int birthStar, out int min, out int max)
        {
            var index = Mathf.Clamp(birthStar - 1, 0, baseStatTotalMin.Length - 1);
            min = baseStatTotalMin[index];
            max = baseStatTotalMax[Mathf.Clamp(index, 0, baseStatTotalMax.Length - 1)];
        }

        /// <summary>거점 레벨에 따른 영웅 보유 한도.</summary>
        public int GetHeroCap(int baseLevel)
        {
            if (heroCapOverride > 0)
            {
                return heroCapOverride;
            }

            if (heroCapByBaseLevel == null || heroCapByBaseLevel.Length == 0)
            {
                return 0;
            }

            var index = Mathf.Clamp(baseLevel - 1, 0, heroCapByBaseLevel.Length - 1);
            return heroCapByBaseLevel[index];
        }

        /// <summary>테스트 코드 전용: 덮어쓰기 값을 설정한다.</summary>
        public void SetHeroCapOverrideForTests(int value)
        {
            heroCapOverride = value;
        }
    }
}
