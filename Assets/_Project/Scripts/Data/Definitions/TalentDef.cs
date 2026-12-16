using System.Collections.Generic;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 재능·특성. 소환 시에는 숨겨져 있고 전투 등으로 발견된다 (Phase 5 3단계).
    /// 2026-12-16 결정: 효과는 발견 전에도 적용된다 (발견 = 이름이 드러나는 것).
    /// 발견: 조건(discoveryTrigger, triggerThreshold)을 채울 때마다 discoveryChance 확률.
    /// 효과 값이 0인 항목은 효과 없음.
    /// </summary>
    [CreateAssetMenu(fileName = "Talent", menuName = "LastArk/Definitions/Talent (재능)")]
    public sealed class TalentDef : DefinitionBase
    {
        [Tooltip("긍정적인 재능이면 체크, 부정적인 특성이면 해제")]
        [SerializeField] private bool isPositive = true;

        [Tooltip("생성 확률 비중 (클수록 자주 나온다)")]
        [Min(0f)]
        [SerializeField] private float weight = 1f;

        [Header("발견 (Phase 5)")]
        [SerializeField] private TalentTrigger discoveryTrigger;

        [Tooltip("조건 기준값 (횟수, HP 비율, 레벨 등 — 조건 종류에 따라)")]
        [SerializeField] private float triggerThreshold;

        [Tooltip("조건을 채웠을 때 발견될 확률")]
        [Range(0f, 1f)] [SerializeField] private float discoveryChance = 0.3f;

        [Header("효과 (0 = 없음)")]
        [Tooltip("최대 HP 비율 (+0.1 = +10%)")]
        [SerializeField] private float maxHpRatio;

        [Tooltip("물리 공격력 비율")]
        [SerializeField] private float physicalAttackRatio;

        [Tooltip("마법 공격력 비율")]
        [SerializeField] private float magicAttackRatio;

        [Tooltip("치명타 확률 가감 (0.03 = 3%p)")]
        [SerializeField] private float critChanceBonus;

        [Tooltip("회피 가감")]
        [SerializeField] private int evasionBonus;

        [Tooltip("HP가 lowHpThreshold 이하일 때 공격력 비율")]
        [SerializeField] private float lowHpAttackRatio;
        [Range(0f, 1f)] [SerializeField] private float lowHpThreshold = 0.3f;

        [Tooltip("쓰러졌을 때 구조 시간 추가(초)")]
        [SerializeField] private float rescueTimeBonus;

        [Tooltip("이 영웅이 파티에 있으면 시작 지휘 포인트 추가")]
        [SerializeField] private int commandPointsBonus;

        [Tooltip("직업 적성 획득 비율 (+0.5 = +50%)")]
        [SerializeField] private float aptitudeRatio;

        [Tooltip("적성 보너스가 붙는 직업 (JobDef id)")]
        [SerializeField] private List<string> aptitudeJobIds = new List<string>();

        [Tooltip("이 레벨부터 능력치 성장 배율 (0 = 없음)")]
        [SerializeField] private int lateGrowthFromLevel;
        [SerializeField] private float lateGrowthMultiplier = 1f;

        public bool IsPositive => isPositive;
        public float Weight => weight;
        public TalentTrigger DiscoveryTrigger => discoveryTrigger;
        public float TriggerThreshold => triggerThreshold;
        public float DiscoveryChance => discoveryChance;
        public float MaxHpRatio => maxHpRatio;
        public float PhysicalAttackRatio => physicalAttackRatio;
        public float MagicAttackRatio => magicAttackRatio;
        public float CritChanceBonus => critChanceBonus;
        public int EvasionBonus => evasionBonus;
        public float LowHpAttackRatio => lowHpAttackRatio;
        public float LowHpThreshold => lowHpThreshold;
        public float RescueTimeBonus => rescueTimeBonus;
        public int CommandPointsBonus => commandPointsBonus;
        public float AptitudeRatio => aptitudeRatio;
        public IReadOnlyList<string> AptitudeJobIds => aptitudeJobIds;
        public int LateGrowthFromLevel => lateGrowthFromLevel;
        public float LateGrowthMultiplier => lateGrowthMultiplier;

#if UNITY_EDITOR
        public void EditorSetup(bool positive, float newWeight)
        {
            isPositive = positive;
            weight = newWeight;
        }

        public void EditorSetDiscovery(TalentTrigger trigger, float threshold, float chance = 0.3f)
        {
            discoveryTrigger = trigger;
            triggerThreshold = threshold;
            discoveryChance = chance;
        }

        public void EditorSetStatEffects(float hpRatio = 0f, float physicalRatio = 0f, float magicRatio = 0f,
            float critBonus = 0f, int evasion = 0)
        {
            maxHpRatio = hpRatio;
            physicalAttackRatio = physicalRatio;
            magicAttackRatio = magicRatio;
            critChanceBonus = critBonus;
            evasionBonus = evasion;
        }

        public void EditorSetBattleEffects(float lowHpRatio = 0f, float lowHpAt = 0.3f, float rescueBonus = 0f,
            int commandBonus = 0)
        {
            lowHpAttackRatio = lowHpRatio;
            lowHpThreshold = lowHpAt;
            rescueTimeBonus = rescueBonus;
            commandPointsBonus = commandBonus;
        }

        public void EditorSetGrowthEffects(float aptitude, IEnumerable<string> aptitudeJobs, int lateFromLevel = 0,
            float lateMultiplier = 1f)
        {
            aptitudeRatio = aptitude;
            aptitudeJobIds = new List<string>(aptitudeJobs);
            lateGrowthFromLevel = lateFromLevel;
            lateGrowthMultiplier = lateMultiplier;
        }
#endif
    }
}
