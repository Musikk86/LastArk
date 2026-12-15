using LastArk.Core;
using LastArk.Data.Definitions;
using LastArk.Systems.Combat;
using NUnit.Framework;
using UnityEngine;

namespace LastArk.Tests
{
    public sealed class DamageCalculatorTests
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

        [Test]
        public void HitChance_FollowsFormulaAndLimits()
        {
            Assert.AreEqual(0.9f, DamageCalculator.HitChance(10, 10, balance), 0.0001f);
            Assert.AreEqual(0.95f, DamageCalculator.HitChance(20, 10, balance), 0.0001f); // 90% + 10 × 0.5%
            Assert.AreEqual(0.99f, DamageCalculator.HitChance(100, 0, balance), 0.0001f, "최대 99%");
            Assert.AreEqual(0.6f, DamageCalculator.HitChance(0, 100, balance), 0.0001f, "최소 60%");
        }

        [Test]
        public void Mitigate_FollowsDefenseFormula()
        {
            Assert.AreEqual(100f, DamageCalculator.Mitigate(100f, 0, balance), 0.0001f);
            Assert.AreEqual(50f, DamageCalculator.Mitigate(100f, 100, balance), 0.0001f); // 100 × 100 / 200
            Assert.AreEqual(100f, DamageCalculator.Mitigate(100f, -20, balance), 0.0001f, "음수 방어력은 0으로");
        }

        [Test]
        public void Roll_WithoutVariance_GivesExactDamage()
        {
            balance.EditorSetDamageVariance(0f);
            var random = new SeededRandom(1);
            var hits = 0;
            for (var i = 0; i < 200; i++)
            {
                // 공격 30 × 배율 2 = 60, 방어 20 → 60 × 100 / 120 = 50
                var result = DamageCalculator.Roll(random, 30f, 2f, 20, 100, 0, 0f, balance);
                if (result.Hit)
                {
                    hits++;
                    Assert.AreEqual(50, result.Amount);
                    Assert.IsFalse(result.Critical);
                }
            }

            Assert.Greater(hits, 180);
        }

        [Test]
        public void Roll_Critical_MultipliesDamage()
        {
            balance.EditorSetDamageVariance(0f);
            var random = new SeededRandom(2);
            for (var i = 0; i < 100; i++)
            {
                var result = DamageCalculator.Roll(random, 30f, 2f, 20, 100, 0, 1f, balance);
                if (result.Hit)
                {
                    Assert.IsTrue(result.Critical);
                    Assert.AreEqual(75, result.Amount); // 50 × 1.5
                }
            }
        }

        [Test]
        public void Roll_MinimumDamageIsOne()
        {
            var random = new SeededRandom(3);
            for (var i = 0; i < 100; i++)
            {
                var result = DamageCalculator.Roll(random, 0f, 1f, 500, 100, 0, 0f, balance);
                if (result.Hit)
                {
                    Assert.AreEqual(1, result.Amount);
                }
            }
        }

        [Test]
        public void Roll_MissRate_MatchesHitChance()
        {
            const int samples = 10000;
            var random = new SeededRandom(4);
            var hits = 0;
            for (var i = 0; i < samples; i++)
            {
                if (DamageCalculator.Roll(random, 10f, 1f, 0, 0, 100, 0f, balance).Hit)
                {
                    hits++;
                }
            }

            Assert.AreEqual(0.6f, hits / (float)samples, 0.02f, "명중률 최소치 60%");
        }

        [Test]
        public void Variance_StaysWithinFivePercent()
        {
            var random = new SeededRandom(5);
            for (var i = 0; i < 500; i++)
            {
                var result = DamageCalculator.Roll(random, 100f, 1f, 0, 100, 0, 0f, balance);
                if (result.Hit)
                {
                    Assert.That(result.Amount, Is.InRange(95, 105));
                }
            }
        }

        [Test]
        public void Heal_UsesMagicAttack()
        {
            Assert.AreEqual(26, DamageCalculator.Heal(13, 2f));
            Assert.AreEqual(1, DamageCalculator.Heal(0, 2f));
        }
    }
}
