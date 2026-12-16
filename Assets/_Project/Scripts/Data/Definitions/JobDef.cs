using LastArk.Data.Runtime;
using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 직업. 구조: 무직 → 1차 직업(검사·방패기사·궁수·마법사·성직자) → 상위 직업 (C1).
    /// 전직 조건은 이후 단계에서 추가한다.
    /// </summary>
    [CreateAssetMenu(fileName = "Job", menuName = "LastArk/Definitions/Job (직업)")]
    public sealed class JobDef : DefinitionBase
    {
        public const string NoneId = "job_none";

        [Tooltip("전투 역할")]
        [SerializeField] private CombatRole role;

        [Tooltip("직업 단계: 0 = 무직, 1 = 1차, 2 이상 = 상위 직업")]
        [Min(0)]
        [SerializeField] private int tier;

        [Header("전투 (Phase 3)")]
        [Tooltip("기본 공격 사거리 (근접 1.2, 원거리 5~6)")]
        [Min(0f)]
        [SerializeField] private float attackRange;

        [Tooltip("기본 공격 피해 종류")]
        [SerializeField] private DamageType damageType;

        [Tooltip("직업 스킬 (SkillDef id). 비워 두면 기본 공격만")]
        [SerializeField] private string skillId;

        [Header("전직 적성 (Phase 5) — 무직이 이 전투 방식으로 이 행동을 하면 적성이 쌓인다")]
        [Tooltip("적성이 쌓이는 무직 전투 방식")]
        [SerializeField] private FightStyle aptitudeStyle;

        [Tooltip("적성이 쌓이는 행동. None이면 적성으로 전직할 수 없다")]
        [SerializeField] private AptitudeMetric aptitudeMetric;

        [Tooltip("행동 1회당 적성 점수")]
        [Min(0f)]
        [SerializeField] private float aptitudePerAction = 1f;

        [Tooltip("전직에 필요한 적성 점수")]
        [Min(0)]
        [SerializeField] private int aptitudeRequired = 150;

        public CombatRole Role => role;
        public int Tier => tier;
        public float AttackRange => attackRange;
        public DamageType DamageType => damageType;
        public string SkillId => skillId;
        public FightStyle AptitudeStyle => aptitudeStyle;
        public AptitudeMetric AptitudeMetric => aptitudeMetric;
        public float AptitudePerAction => aptitudePerAction;
        public int AptitudeRequired => aptitudeRequired;

        /// <summary>무직이 전투 경험(적성)으로 전직할 수 있는 직업인가.</summary>
        public bool UsesAptitude => tier == 1 && aptitudeMetric != AptitudeMetric.None;

        /// <summary>전투 설정이 채워져 있는지 (Phase 2에 만든 에셋은 비어 있다).</summary>
        public bool HasCombatSettings => attackRange > 0f;

#if UNITY_EDITOR
        public void EditorSetup(CombatRole newRole, int newTier)
        {
            role = newRole;
            tier = newTier;
        }

        public void EditorSetupCombat(float range, DamageType type, string skill)
        {
            attackRange = range;
            damageType = type;
            skillId = skill;
        }

        public void EditorSetupAptitude(FightStyle style, AptitudeMetric metric, float perAction, int required)
        {
            aptitudeStyle = style;
            aptitudeMetric = metric;
            aptitudePerAction = perAction;
            aptitudeRequired = required;
        }
#endif
    }
}
