using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 스킬. MVP는 직업당 1개 (ROADMAP Phase 3). 자동 전투 중 쿨타임마다 AI가 사용한다.
    /// </summary>
    [CreateAssetMenu(fileName = "Skill", menuName = "LastArk/Definitions/Skill (스킬)")]
    public sealed class SkillDef : DefinitionBase
    {
        [SerializeField] private SkillEffect effect;
        [SerializeField] private SkillTarget target;
        [SerializeField] private DamageType damageType;

        [Tooltip("재사용 대기 시간(초)")]
        [Min(0.1f)]
        [SerializeField] private float cooldown = 6f;

        [Tooltip("사거리 (전투 좌표 단위, 근접 기본 공격 = 1.2)")]
        [Min(0f)]
        [SerializeField] private float range = 1.2f;

        [Tooltip("위력 배율. 피해: 공격력 × 배율 / 회복: 마법 공격력 × 배율")]
        [Min(0f)]
        [SerializeField] private float power = 1f;

        [Tooltip("범위 반경. 0이면 단일 대상. 도발은 시전자 주변 반경")]
        [Min(0f)]
        [SerializeField] private float areaRadius;

        [Tooltip("지속 시간(초). 도발 등에 사용")]
        [Min(0f)]
        [SerializeField] private float duration;

        public SkillEffect Effect => effect;
        public SkillTarget Target => target;
        public DamageType DamageType => damageType;
        public float Cooldown => cooldown;
        public float Range => range;
        public float Power => power;
        public float AreaRadius => areaRadius;
        public float Duration => duration;

#if UNITY_EDITOR
        public void EditorSetup(SkillEffect newEffect, SkillTarget newTarget, DamageType newDamageType,
            float newCooldown, float newRange, float newPower, float newAreaRadius = 0f, float newDuration = 0f)
        {
            effect = newEffect;
            target = newTarget;
            damageType = newDamageType;
            cooldown = newCooldown;
            range = newRange;
            power = newPower;
            areaRadius = newAreaRadius;
            duration = newDuration;
        }
#endif
    }
}
