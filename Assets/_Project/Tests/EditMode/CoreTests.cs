using LastArk.Core;
using LastArk.Data.Definitions;
using NUnit.Framework;
using UnityEngine;

namespace LastArk.Tests
{
    public sealed class CoreTests
    {
        [Test]
        public void SeededRandom_SameSeed_GivesSameSequence()
        {
            var a = new SeededRandom(1234);
            var b = new SeededRandom(1234);

            for (var i = 0; i < 100; i++)
            {
                Assert.AreEqual(a.Range(0, 1000), b.Range(0, 1000));
            }
        }

        [Test]
        public void SeededRandom_Range_StaysInBounds()
        {
            var random = new SeededRandom(42);
            for (var i = 0; i < 1000; i++)
            {
                var value = random.Range(3, 7);
                Assert.That(value, Is.InRange(3, 6));
                Assert.That(random.Value01(), Is.GreaterThanOrEqualTo(0f).And.LessThan(1f));
            }
        }

        [Test]
        public void BalanceConfig_HeroCap_FollowsBaseLevelAndOverride()
        {
            var balance = ScriptableObject.CreateInstance<BalanceConfig>();
            try
            {
                Assert.AreEqual(10, balance.GetHeroCap(1));
                Assert.AreEqual(20, balance.GetHeroCap(2));
                Assert.AreEqual(200, balance.GetHeroCap(7));
                Assert.AreEqual(200, balance.GetHeroCap(99), "최대 레벨을 넘으면 마지막 값");

                balance.SetHeroCapOverrideForTests(30);
                Assert.AreEqual(30, balance.GetHeroCap(1));
            }
            finally
            {
                Object.DestroyImmediate(balance);
            }
        }
    }
}
