using UnityEngine;

namespace LastArk.Data.Definitions
{
    /// <summary>
    /// 몬스터. 영웅과 달리 능력치 7종 대신 전투 수치를 직접 정한다 (밸런스 조정이 쉽도록).
    /// AI는 영웅과 같은 UnitBrain을 쓴다 (역할: Melee = 근접 추적, Ranged = 원거리).
    /// </summary>
    [CreateAssetMenu(fileName = "Monster", menuName = "LastArk/Definitions/Monster (몬스터)")]
    public sealed class MonsterDef : DefinitionBase
    {
        [SerializeField] private CombatRole role = CombatRole.Melee;
        [SerializeField] private bool isBoss;

        [Header("전투 수치")]
        [Min(1)] [SerializeField] private int maxHp = 100;
        [Min(0)] [SerializeField] private int attack = 10;
        [SerializeField] private DamageType damageType;
        [Min(0)] [SerializeField] private int physicalDefense;
        [Min(0)] [SerializeField] private int magicDefense;

        [Tooltip("공격 간격(초)")]
        [Min(0.1f)] [SerializeField] private float attackInterval = 1.5f;

        [Min(0.5f)] [SerializeField] private float attackRange = 1.2f;
        [Min(0f)] [SerializeField] private float moveSpeed = 2.5f;

        [Tooltip("명중 (영웅의 감각 SEN에 해당)")]
        [Min(0)] [SerializeField] private int accuracy = 6;

        [Tooltip("회피 (영웅의 민첩 AGI에 해당)")]
        [Min(0)] [SerializeField] private int evasion = 6;

        [Range(0f, 1f)] [SerializeField] private float critChance = 0.05f;

        [Tooltip("스킬 (SkillDef id). 비워 두면 기본 공격만")]
        [SerializeField] private string skillId;

        public CombatRole Role => role;
        public bool IsBoss => isBoss;
        public int MaxHp => maxHp;
        public int Attack => attack;
        public DamageType DamageType => damageType;
        public int PhysicalDefense => physicalDefense;
        public int MagicDefense => magicDefense;
        public float AttackInterval => attackInterval;
        public float AttackRange => attackRange;
        public float MoveSpeed => moveSpeed;
        public int Accuracy => accuracy;
        public int Evasion => evasion;
        public float CritChance => critChance;
        public string SkillId => skillId;

#if UNITY_EDITOR
        public void EditorSetup(CombatRole newRole, int hp, int newAttack, DamageType type, int pDef, int mDef,
            float interval, float range, float speed, int newAccuracy, int newEvasion, float crit,
            bool boss = false, string skill = "")
        {
            role = newRole;
            maxHp = hp;
            attack = newAttack;
            damageType = type;
            physicalDefense = pDef;
            magicDefense = mDef;
            attackInterval = interval;
            attackRange = range;
            moveSpeed = speed;
            accuracy = newAccuracy;
            evasion = newEvasion;
            critChance = crit;
            isBoss = boss;
            skillId = skill;
        }
#endif
    }
}
