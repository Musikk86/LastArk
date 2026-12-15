using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 직업. 구조: 무직 → 1차 직업(검사·방패기사·궁수·마법사·성직자) → 상위 직업 (C1).
    /// 전직 조건과 스킬은 이후 단계에서 추가한다.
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

        public CombatRole Role => role;
        public int Tier => tier;

#if UNITY_EDITOR
        public void EditorSetup(CombatRole newRole, int newTier)
        {
            role = newRole;
            tier = newTier;
        }
#endif
    }
}
