using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using NUnit.Framework;
using UnityEngine;

namespace LastArk.Tests
{
    public sealed class StatCalculatorTests
    {
        private BalanceConfig balance;

        [SetUp]
        public void SetUp()
        {
            balance = ScriptableObject.CreateInstance<BalanceConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(balance);
        }

        private static HeroData HeroWithAllStats(int value)
        {
            var hero = new HeroData { level = 1 };
            foreach (var type in StatTypes.All)
            {
                hero.baseStats[type] = value;
            }

            return hero;
        }

        [Test]
        public void CurrentStats_AddGrowthByLevelAndTraining()
        {
            var hero = HeroWithAllStats(10);
            hero.level = 5;
            hero.growthRates.str = 1.25f; // (5 - 1) × 1.25 = 5
            hero.growthRates.agi = 0.9f;  // 4 × 0.9 = 3.6 → 3 (내림)
            hero.trainingBonus.str = 2;

            var stats = StatCalculator.GetCurrentStats(hero);

            Assert.AreEqual(17, stats.str);
            Assert.AreEqual(13, stats.agi);
            Assert.AreEqual(10, stats.vit);
        }

        [Test]
        public void DerivedStats_FollowBalanceFormulas()
        {
            // 기본 계수(BALANCE.md) 기준, 모든 능력치 10, 레벨 1
            var derived = StatCalculator.Calculate(HeroWithAllStats(10), balance);

            Assert.AreEqual(228, derived.MaxHp);          // 100 + 10×12 + 1×8
            Assert.AreEqual(20, derived.PhysicalAttack);  // 10×2
            Assert.AreEqual(22, derived.MagicAttack);     // 10×2.2
            Assert.AreEqual(10, derived.PhysicalDefense); // 10×1
            Assert.AreEqual(10, derived.MagicDefense);    // 10×1
            Assert.AreEqual(1.5f / 1.1f, derived.AttackInterval, 0.0001f);
            Assert.AreEqual(0.07f, derived.CritChance, 0.0001f); // 5% + 10×0.2%
            Assert.AreEqual(55, derived.Power);           // 22.8 + 22 + 10 = 54.8 → 55
        }

        [Test]
        public void HigherPotential_GrowsFaster()
        {
            Assert.Greater(balance.GetPotentialGrowthMultiplier((int)Potential.S),
                balance.GetPotentialGrowthMultiplier((int)Potential.C));
            Assert.Greater(balance.GetPotentialGrowthMultiplier((int)Potential.C),
                balance.GetPotentialGrowthMultiplier((int)Potential.F));
        }
    }
}
