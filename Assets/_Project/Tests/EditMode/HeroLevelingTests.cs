using LastArk.Core;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using NUnit.Framework;

namespace LastArk.Tests
{
    /// <summary>경험치·레벨업 (Docs/BALANCE.md "경험치 곡선", "등급별 최대 레벨").</summary>
    public sealed class HeroLevelingTests
    {
        private TestGameData data;

        [SetUp]
        public void SetUp()
        {
            data = new TestGameData();
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
        }

        private static HeroData Hero(int star, int level = 1)
        {
            return new HeroData { currentStar = star, birthStar = star, level = level };
        }

        [Test]
        public void ExpCurve_MatchesFormula()
        {
            // 50 × n^1.6 반올림
            Assert.AreEqual(50, HeroLeveling.ExpToNext(1, data.Balance));
            Assert.AreEqual(152, HeroLeveling.ExpToNext(2, data.Balance));
            Assert.AreEqual(290, HeroLeveling.ExpToNext(3, data.Balance));
            Assert.Less(HeroLeveling.ExpToNext(9, data.Balance), HeroLeveling.ExpToNext(10, data.Balance));
        }

        [Test]
        public void MaxLevel_DependsOnCurrentStar()
        {
            Assert.AreEqual(10, HeroLeveling.MaxLevel(Hero(1), data.Balance));
            Assert.AreEqual(20, HeroLeveling.MaxLevel(Hero(2), data.Balance));
            Assert.AreEqual(30, HeroLeveling.MaxLevel(Hero(3), data.Balance));
            Assert.AreEqual(100, HeroLeveling.MaxLevel(Hero(7), data.Balance));
            Assert.AreEqual(100, HeroLeveling.MaxLevel(Hero(9), data.Balance), "표보다 높은 등급은 마지막 값");
        }

        [Test]
        public void AddExp_LevelsUp_AndKeepsRemainder()
        {
            var hero = Hero(1);
            Assert.AreEqual(0, HeroLeveling.AddExp(hero, 49, data.Balance));
            Assert.AreEqual(1, hero.level);

            Assert.AreEqual(1, HeroLeveling.AddExp(hero, 11, data.Balance)); // 60 → Lv2, 남은 10
            Assert.AreEqual(2, hero.level);
            Assert.AreEqual(10, hero.exp);

            // 한 번에 여러 레벨: 142 + 290 = 432 더 필요 → Lv4, 남은 0
            Assert.AreEqual(2, HeroLeveling.AddExp(hero, 432, data.Balance));
            Assert.AreEqual(4, hero.level);
            Assert.AreEqual(0, hero.exp);
        }

        [Test]
        public void AddExp_StopsAtMaxLevel_AndDropsExtra()
        {
            var hero = Hero(1, 9);
            HeroLeveling.AddExp(hero, 1_000_000, data.Balance);
            Assert.AreEqual(10, hero.level);
            Assert.AreEqual(0, hero.exp);
            Assert.IsTrue(HeroLeveling.IsMaxLevel(hero, data.Balance));

            Assert.AreEqual(0, HeroLeveling.AddExp(hero, 500, data.Balance));
            Assert.AreEqual(10, hero.level);
            Assert.AreEqual(0, hero.exp);
        }

        [Test]
        public void LevelUp_IncreasesStats_AndRevealsPotentialAtTen()
        {
            var factory = new HeroFactory(data.Database, data.Balance, new SeededRandom(3));
            var hero = factory.Create(1, 0);
            var before = StatCalculator.Calculate(hero, data.Balance);
            Assert.IsFalse(PotentialRules.IsRevealed(hero, data.Balance));

            HeroLeveling.AddExp(hero, 1_000_000, data.Balance);

            var after = StatCalculator.Calculate(hero, data.Balance);
            Assert.AreEqual(10, hero.level);
            Assert.Greater(after.MaxHp, before.MaxHp);
            Assert.Greater(after.Power, before.Power);
            Assert.IsTrue(PotentialRules.IsRevealed(hero, data.Balance), "레벨 10에 잠재력 공개");
        }
    }
}
