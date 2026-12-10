using IdleAGI.Core.Economy;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class CostCurveTests
    {
        private const double Growth = 1.15;

        [Test]
        public void NextCost_FollowsGddFormula()
        {
            Assert.That(CostCurve.NextCost(15, Growth, 0), Is.EqualTo(15).Within(1e-9));
            Assert.That(CostCurve.NextCost(15, Growth, 1), Is.EqualTo(17.25).Within(1e-9));
            Assert.That(CostCurve.NextCost(15, Growth, 10), Is.EqualTo(15 * System.Math.Pow(1.15, 10)).Within(1e-9));
        }

        [TestCase(0, 1)]
        [TestCase(0, 10)]
        [TestCase(7, 25)]
        public void BulkCost_EqualsSumOfSingleCosts(int owned, int amount)
        {
            double expected = 0;
            for (int i = 0; i < amount; i++)
            {
                expected += CostCurve.NextCost(100, Growth, owned + i);
            }

            Assert.That(CostCurve.BulkCost(100, Growth, owned, amount), Is.EqualTo(expected).Within(expected * 1e-12));
        }

        [Test]
        public void BulkCost_OfZeroIsFree()
        {
            Assert.That(CostCurve.BulkCost(100, Growth, 3, 0), Is.EqualTo(0));
        }

        [Test]
        public void MaxAffordable_IsExactAtBoundaries()
        {
            double costOfFive = CostCurve.BulkCost(15, Growth, 2, 5);

            Assert.That(CostCurve.MaxAffordable(15, Growth, 2, costOfFive), Is.EqualTo(5));
            Assert.That(CostCurve.MaxAffordable(15, Growth, 2, costOfFive - 0.0001), Is.EqualTo(4));
        }

        [Test]
        public void MaxAffordable_IsZeroWhenBroke()
        {
            Assert.That(CostCurve.MaxAffordable(15, Growth, 0, 14.99), Is.EqualTo(0));
            Assert.That(CostCurve.MaxAffordable(15, Growth, 0, 0), Is.EqualTo(0));
        }
    }
}
