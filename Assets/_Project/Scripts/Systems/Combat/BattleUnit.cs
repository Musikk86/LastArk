using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using UnityEngine;

namespace LastArk.Systems.Combat
{
    /// <summary>
    /// 전투 중인 유닛 하나 (영웅 또는 몬스터). 전투가 시작될 때 만들어지고 끝나면 버려진다.
    /// 저장하지 않는다 — 전투 결과만 HeroData에 반영한다 (Phase 3 2단계).
    /// </summary>
    public sealed class BattleUnit
    {
        // 식별
        public int Index;            // 시뮬레이터 안 번호 (이벤트에서 사용)
        public BattleTeam Team;
        public bool IsHero;
        public bool IsBoss;
        public string SourceId;      // 영웅 id 또는 MonsterDef id
        public string Name;
        public CombatRole Role;
        public BattleRow Row;

        /// <summary>무직 영웅이면 true — Style(전투 방식)대로 싸우고 행동 횟수로 직업 적성을 쌓는다 (Phase 5).</summary>
        public bool IsNovice;
        public FightStyle Style;

        // 전투 수치 (전투 시작 시 계산해 고정)
        public int MaxHp;
        public int Hp;
        public int PhysicalAttack;
        public int MagicAttack;
        public int PhysicalDefense;
        public int MagicDefense;
        public DamageType AttackType;
        public float AttackInterval;
        public float AttackRange;
        public float MoveSpeed;
        public int Accuracy;
        public int Evasion;
        public float CritChance;
        public SkillDef Skill;

        // 재능 효과 (Phase 5 3단계, 0 = 없음)
        public float LowHpAttackRatio;   // HP 비율이 LowHpThreshold 이하일 때 공격력 배율 + 이 값 (불굴)
        public float LowHpThreshold;
        public float RescueTimeBonus;    // 구조 시간 추가(초) (생존 본능)
        public int CommandPointsBonus;   // 시작 지휘 포인트 추가 (타고난 지휘관)

        // 보스 페이즈 (EnrageHpRatio 0 = 없음)
        public float EnrageHpRatio;
        public float EnrageAttackMultiplier = 1f;
        public float EnrageIntervalMultiplier = 1f;
        public SkillDef EnrageSkill;
        public bool Enraged;

        // 진행 상태
        public UnitState State = UnitState.Active;
        public Vector2 Position;
        public BattleUnit Target;
        public BattleUnit TauntedBy;
        public float TauntRemaining;
        public float AttackCooldown;
        public float SkillCooldown;
        public float DownedAtTime;

        // 구조
        public BattleUnit RescueTarget;  // 이 유닛이 구조하러 가는 대상
        public BattleUnit RescuedBy;     // 이 유닛을 구조하러 오는 아군

        // 기록 (결과 화면·행동 기록용)
        public int DamageDealt;
        public int DamageTaken;
        public int HealingDone;
        public int Kills;

        // 행동 횟수 (직업 적성용)
        public int HitsLanded;
        public int HitsReceived;
        public int HealsDone;

        // 재능 발견용 기록 (Phase 5 3단계)
        public int Misses;               // 자기 공격이 빗나간 횟수
        public int Evasions;             // 적의 공격을 피한 횟수
        public float LowestHpRatio = 1f; // 전투 중 가장 낮았던 HP 비율 (쓰러지기 전)
        public bool WasDowned;

        public bool IsActive => State == UnitState.Active;

        public float HpRatio => MaxHp > 0 ? (float)Hp / MaxHp : 0f;

        public int AttackPower => AttackType == DamageType.Magic ? MagicAttack : PhysicalAttack;

        public int DefenseAgainst(DamageType type)
        {
            return type == DamageType.Magic ? MagicDefense : PhysicalDefense;
        }

        public int PowerFor(DamageType type)
        {
            return type == DamageType.Magic ? MagicAttack : PhysicalAttack;
        }
    }
}
