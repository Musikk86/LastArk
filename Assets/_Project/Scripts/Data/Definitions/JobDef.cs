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

        public CombatRole Role => role;
        public int Tier => tier;
        public float AttackRange => attackRange;
        public DamageType DamageType => damageType;
        public string SkillId => skillId;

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
#endif
    }
}
