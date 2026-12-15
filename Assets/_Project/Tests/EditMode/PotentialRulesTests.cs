using LastArk.Data.Definitions;
using LastArk.Data.Runtime;
using LastArk.Systems.Heroes;
using NUnit.Framework;
using UnityEngine;

namespace LastArk.Tests
{
    public sealed class PotentialRulesTests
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

        [TestCase(Potential.F, PotentialBand.Low)]
        [TestCase(Potential.D, PotentialBand.Low)]
        [TestCase(Potential.C, PotentialBand.Medium)]
        [TestCase(Potential.B, PotentialBand.Medium)]
        [TestCase(Potential.A, PotentialBand.High)]
        [TestCase(Potential.SSS, PotentialBand.High)]
        public void Band_FollowsDefaultBoundaries(Potential potential, PotentialBand expected)
        {
            Assert.AreEqual(expected, PotentialRules.GetBand(potential, balance));
        }

        [Test]
        public void Potential_IsHiddenUntilRevealLevel()
        {
            var hero = new HeroData { level = 1 };
            Assert.IsFalse(PotentialRules.IsRevealed(hero, balance));

            hero.level = balance.PotentialRevealLevel - 1;
            Assert.IsFalse(PotentialRules.IsRevealed(hero, balance));

            hero.level = balance.PotentialRevealLevel;
            Assert.IsTrue(PotentialRules.IsRevealed(hero, balance));
        }

        [Test]
        public void Potential_CanBeRevealedByFlag()
        {
            var hero = new HeroData { level = 1, potentialRevealed = true };
            Assert.IsTrue(PotentialRules.IsRevealed(hero, balance));
        }
    }
}
