using System;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;

namespace LastArk.Systems.Combat
{
    /// <summary>영웅·몬스터 데이터를 전투 유닛으로 바꾼다.</summary>
    public static class BattleUnitFactory
    {
        public static BattleUnit FromHero(HeroData hero, GameDatabase database, BalanceConfig balance)
        {
            var stats = StatCalculator.GetCurrentStats(hero);
            var derived = StatCalculator.Calculate(hero, balance);
            database.TryGet<JobDef>(hero.jobId, out var job);
            var hasCombat = job != null && job.HasCombatSettings;

            SkillDef skill = null;
            if (hasCombat && !string.IsNullOrEmpty(job.SkillId))
            {
                database.TryGet(job.SkillId, out skill);
            }

            var role = job != null ? job.Role : CombatRole.None;
            return new BattleUnit
            {
                IsHero = true,
                SourceId = hero.id,
                Name = hero.name,
                Role = role,
                Row = DefaultRow(role),
                MaxHp = derived.MaxHp,
                Hp = derived.MaxHp,
                PhysicalAttack = derived.PhysicalAttack,
                MagicAttack = derived.MagicAttack,
                PhysicalDefense = derived.PhysicalDefense,
                MagicDefense = derived.MagicDefense,
                AttackType = hasCombat ? job.DamageType : DamageType.Physical,
                AttackInterval = derived.AttackInterval,
                AttackRange = hasCombat ? job.AttackRange : balance.DefaultMeleeRange,
                MoveSpeed = balance.HeroBaseMoveSpeed * (1f + stats.agi * balance.MoveSpeedPerAgi),
                Accuracy = stats.sen,
                Evasion = stats.agi,
                CritChance = derived.CritChance,
                Skill = skill
            };
        }

        /// <summary>
        /// 몬스터 유닛. hpMultiplier·attackMultiplier는 단계별 강화 배율 (StageDef) — 보스는 자기 수치를 그대로 쓴다.
        /// </summary>
        public static BattleUnit FromMonster(MonsterDef monster, GameDatabase database,
            float hpMultiplier = 1f, float attackMultiplier = 1f)
        {
            SkillDef skill = null;
            SkillDef enrageSkill = null;
            if (database != null && !string.IsNullOrEmpty(monster.SkillId))
            {
                database.TryGet(monster.SkillId, out skill);
            }

            if (database != null && !string.IsNullOrEmpty(monster.EnrageSkillId))
            {
                database.TryGet(monster.EnrageSkillId, out enrageSkill);
            }

            if (monster.IsBoss)
            {
                hpMultiplier = 1f;
                attackMultiplier = 1f;
            }

            var hp = Math.Max(1, (int)Math.Round(monster.MaxHp * hpMultiplier));
            var attack = (int)Math.Round(monster.Attack * attackMultiplier);
            return new BattleUnit
            {
                EnrageHpRatio = monster.EnrageHpRatio,
                EnrageAttackMultiplier = monster.EnrageAttackMultiplier,
                EnrageIntervalMultiplier = monster.EnrageIntervalMultiplier,
                EnrageSkill = enrageSkill,
                IsHero = false,
                IsBoss = monster.IsBoss,
                SourceId = monster.Id,
                Name = monster.DisplayName,
                Role = monster.Role,
                Row = DefaultRow(monster.Role),
                MaxHp = hp,
                Hp = hp,
                PhysicalAttack = monster.DamageType == DamageType.Physical ? attack : 0,
                MagicAttack = monster.DamageType == DamageType.Magic ? attack : 0,
                PhysicalDefense = monster.PhysicalDefense,
                MagicDefense = monster.MagicDefense,
                AttackType = monster.DamageType,
                AttackInterval = monster.AttackInterval,
                AttackRange = monster.AttackRange,
                MoveSpeed = monster.MoveSpeed,
                Accuracy = monster.Accuracy,
                Evasion = monster.Evasion,
                CritChance = monster.CritChance,
                Skill = skill
            };
        }

        /// <summary>역할별 기본 진형: 탱커·근접·무직 = 전열, 원거리·마법·회복 = 후열.</summary>
        public static BattleRow DefaultRow(CombatRole role)
        {
            switch (role)
            {
                case CombatRole.Ranged:
                case CombatRole.Caster:
                case CombatRole.Healer:
                    return BattleRow.Back;
                default:
                    return BattleRow.Front;
            }
        }
    }
}
