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
