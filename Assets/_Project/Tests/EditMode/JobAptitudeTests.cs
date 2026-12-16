using System.Collections.Generic;
using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Combat;
using LastArk.Systems.Expedition;
using LastArk.Systems.Heroes;
using LastArk.Systems.Survival;
using NUnit.Framework;

namespace LastArk.Tests
{
    /// <summary>Phase 5 1단계: 무직 전투 방식, 직업 적성, 1차 전직.</summary>
    public sealed class JobAptitudeTests
    {
        private const long Now = 1_800_000_000;
        private TestGameData data;
        private SaveData save;
        private ExpeditionService expedition;
        private HeroFactory factory;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
            save = SaveData.CreateNew(Now);
            var survival = new SurvivalService(data.Balance, new FakeClock(Now + 100), save);
            expedition = new ExpeditionService(data.Database, data.Balance, new SeededRandom(1), save, survival);
            factory = new HeroFactory(data.Database, data.Balance, new SeededRandom(7));
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private HeroData NewNovice(FightStyle style)
        {
            var hero = factory.Create(1, Now); // 1성은 무직으로 시작
            hero.fightStyle = style;
            save.heroes.Add(hero);
            return hero;
        }

        [Test]
        public void NoviceStyles_ChangeRangeRoleAndPower()
        {
            var hero = NewNovice(FightStyle.Melee);
            var melee = BattleUnitFactory.FromHero(hero, data.Database, data.Balance);
            Assert.IsTrue(melee.IsNovice);
            Assert.AreEqual(data.Balance.DefaultMeleeRange, melee.AttackRange);
            Assert.AreEqual(BattleRow.Front, melee.Row);

            hero.fightStyle = FightStyle.Ranged;
            var ranged = BattleUnitFactory.FromHero(hero, data.Database, data.Balance);
            Assert.AreEqual(data.Balance.NoviceRangedRange, ranged.AttackRange);
            Assert.AreEqual(DamageType.Physical, ranged.AttackType);
            Assert.AreEqual(BattleRow.Back, ranged.Row);
            Assert.Less(ranged.PhysicalAttack, melee.PhysicalAttack, "약한 흉내: 공격력이 줄어든다");

            hero.fightStyle = FightStyle.Magic;
            var magic = BattleUnitFactory.FromHero(hero, data.Database, data.Balance);
            Assert.AreEqual(DamageType.Magic, magic.AttackType);
            Assert.AreEqual(CombatRole.Caster, magic.Role);

            hero.fightStyle = FightStyle.Heal;
            var heal = BattleUnitFactory.FromHero(hero, data.Database, data.Balance);
            Assert.IsNotNull(heal.Skill);
            Assert.AreEqual(SkillEffect.Heal, heal.Skill.Effect);
            Assert.AreEqual(BattleRow.Back, expedition.DefaultRowFor(hero));
        }

        [Test]
        public void HeroWithJob_IgnoresFightStyle()
        {
            var hero = NewNovice(FightStyle.Heal);
            hero.jobId = "job_mage";
            var unit = BattleUnitFactory.FromHero(hero, data.Database, data.Balance);

            Assert.IsFalse(unit.IsNovice);
            Assert.AreEqual(data.Database.Get<JobDef>("job_mage").AttackRange, unit.AttackRange);
            Assert.AreEqual("skill_fireball", unit.Skill.Id);
        }

        [Test]
        public void Award_MeleeSplitsIntoSwordsmanAndShieldKnight()
        {
            var hero = NewNovice(FightStyle.Melee);
            var gains = JobAptitude.Award(hero, FightStyle.Melee, 5, 12, 3, 1f, data.Database, data.Balance);

            var sword = data.Database.Get<JobDef>("job_swordsman");
            Assert.AreEqual(2, gains.Count, "근접 = 검사(명중) + 방패기사(피격)");
            Assert.AreEqual((int)(5 * sword.AptitudePerAction), JobAptitude.Get(hero, "job_swordsman"));
            Assert.AreEqual(12, JobAptitude.Get(hero, "job_shield_knight"));
            Assert.AreEqual(0, JobAptitude.Get(hero, "job_cleric"), "근접 방식의 치유 횟수는 성직자 적성이 아니다");
            Assert.AreEqual(0, JobAptitude.Get(hero, "job_archer"));
        }

        [Test]
        public void Award_CappedPerBattle_ScaledByRatio_ZeroOnRetreat()
        {
            var hero = NewNovice(FightStyle.Ranged);
            JobAptitude.Award(hero, FightStyle.Ranged, 500, 0, 0, 1f, data.Database, data.Balance);
            Assert.AreEqual(data.Balance.AptitudeMaxPerBattle, JobAptitude.Get(hero, "job_archer"));

            JobAptitude.Award(hero, FightStyle.Ranged, 20, 0, 0, 0.25f, data.Database, data.Balance);
            Assert.AreEqual(data.Balance.AptitudeMaxPerBattle + 5, JobAptitude.Get(hero, "job_archer"));

            var none = JobAptitude.Award(hero, FightStyle.Ranged, 20, 0, 0, 0f, data.Database, data.Balance);
            Assert.AreEqual(0, none.Count);
        }

        [Test]
        public void Award_FlagsFirstTimeEligible()
        {
            var hero = NewNovice(FightStyle.Magic);
            var required = data.Database.Get<JobDef>("job_mage").AptitudeRequired;
            hero.jobAptitude["job_mage"] = required - 1;

            var gains = JobAptitude.Award(hero, FightStyle.Magic, 3, 0, 0, 1f, data.Database, data.Balance);
            Assert.IsTrue(gains[0].BecameEligible);

            var again = JobAptitude.Award(hero, FightStyle.Magic, 3, 0, 0, 1f, data.Database, data.Balance);
            Assert.IsFalse(again[0].BecameEligible, "알림은 처음 한 번만");
        }

        [Test]
        public void Expedition_VictoryGivesAptitude_RetreatGivesNone()
        {
            var hero = NewNovice(FightStyle.Ranged);
            var stage = data.Database.Get<StageDef>("stage_01");
            var party = new List<PartySlot> { new PartySlot(hero.id, BattleRow.Back) };

            expedition.Start(stage, party, out var session);
            session.Battle.Allies[0].HitsLanded = 12;
            foreach (var enemy in session.Battle.Enemies)
            {
                enemy.Hp = 0;
                enemy.State = UnitState.Dead;
            }

            session.Battle.Step();
            var result = expedition.Finish(session);
            Assert.AreEqual(12, JobAptitude.Get(hero, "job_archer"));
            Assert.AreEqual(1, result.Rewards.Heroes[0].Aptitude.Count);

            expedition.Start(stage, party, out var retreat);
            retreat.Battle.Allies[0].HitsLanded = 12;
            retreat.Battle.Retreat();
            expedition.Finish(retreat);
            Assert.AreEqual(12, JobAptitude.Get(hero, "job_archer"), "후퇴는 보상·적성 없음");
        }

        [Test]
        public void JobChange_NeedsAptitude_ChangesJobAndLoyalty()
        {
            var hero = NewNovice(FightStyle.Melee);
            hero.desiredJobIds.Clear();
            hero.desiredJobIds.Add("job_swordsman");
            hero.personalityIds.Clear();
            hero.condition.loyalty = 50;

            Assert.AreEqual(JobChangeStatus.NotEnoughAptitude,
                JobChangeService.Check(hero, "job_swordsman", data.Database));
            Assert.AreEqual(JobChangeStatus.InvalidJob, JobChangeService.Check(hero, JobDef.NoneId, data.Database));

            hero.jobAptitude["job_swordsman"] = 150;
            Assert.AreEqual(JobChangeStatus.Ok,
                JobChangeService.Change(hero, "job_swordsman", data.Database, data.Balance, out var loyalty));
            Assert.AreEqual("job_swordsman", hero.jobId);
            Assert.AreEqual(data.Balance.DesiredJobChangeLoyalty, loyalty);
            Assert.AreEqual(50 + loyalty, hero.condition.loyalty);

            hero.jobAptitude["job_shield_knight"] = 150;
            Assert.AreEqual(JobChangeStatus.AlreadyHasJob,
                JobChangeService.Check(hero, "job_shield_knight", data.Database), "1차 직업은 하나만");
        }

        [Test]
        public void JobChange_UndesiredJob_LowersLoyalty_ByPersonality()
        {
            var hero = NewNovice(FightStyle.Heal);
            hero.desiredJobIds.Clear();
            hero.personalityIds.Clear();
            hero.jobAptitude["job_cleric"] = 150;
            Assert.AreEqual(data.Balance.UndesiredJobChangeLoyalty,
                JobChangeService.LoyaltyChange(hero, "job_cleric", data.Balance));

            hero.personalityIds.Add(data.Balance.RebelliousPersonalityId);
            Assert.AreEqual(data.Balance.RebelliousUndesiredJobChangeLoyalty,
                JobChangeService.LoyaltyChange(hero, "job_cleric", data.Balance));

            hero.condition.loyalty = 10;
            JobChangeService.Change(hero, "job_cleric", data.Database, data.Balance, out _);
            Assert.AreEqual(0, hero.condition.loyalty, "충성도는 0 아래로 내려가지 않는다");
        }

        [Test]
        public void JobChange_InjuredHero_Unavailable()
        {
            var hero = NewNovice(FightStyle.Melee);
            hero.jobAptitude["job_swordsman"] = 150;
            hero.injury.severity = InjurySeverity.Light;
            hero.injury.recoverAtUtc = Now + 3600;

            Assert.AreEqual(JobChangeStatus.HeroUnavailable,
                JobChangeService.Check(hero, "job_swordsman", data.Database));
        }

        [Test]
        public void SaveRoundTrip_KeepsStyleAndAptitude()
        {
            var hero = NewNovice(FightStyle.Magic);
            hero.jobAptitude["job_mage"] = 42;
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(save);
            var loaded = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveData>(json);
            var copy = loaded.heroes.Find(h => h.id == hero.id);

            Assert.AreEqual(FightStyle.Magic, copy.fightStyle);
            Assert.AreEqual(42, JobAptitude.Get(copy, "job_mage"));
        }
    }
}
