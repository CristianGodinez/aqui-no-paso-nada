using AquiNoPasoNada.Missions;
using NUnit.Framework;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class MissionProgressTests
    {
        private static readonly Vector3 Weights = new Vector3(0.4f, 0.4f, 0.2f);

        [TestCase(16, 0, 0, 0.4)]
        [TestCase(16, 7, 0, 0.8)]
        [TestCase(16, 7, 1, 0.9)]
        [TestCase(16, 7, 2, 1.0)]
        public void MissionUsesWeightedCompletedCategories(int trash, int stains, int furniture, double expected)
        {
            var progress = new MissionProgress(trash, 16, stains, 7, furniture, 2, Weights);
            Assert.That(progress.Fraction, Is.EqualTo(expected).Within(0.000001d));
            Assert.That(progress.IsComplete, Is.EqualTo(trash == 16 && stains == 7 && furniture == 2));
        }

        [Test]
        public void DifferentCountsAndMissingCategoriesRemainCorrect()
        {
            var different = new MissionProgress(1, 2, 0, 1, 3, 4, Weights);
            Assert.That(different.Fraction, Is.EqualTo(0.35d).Within(0.000001d));
            var onlyStains = new MissionProgress(0, 0, 1, 2, 0, 0, Weights);
            Assert.That(onlyStains.Fraction, Is.EqualTo(0.5d));
            Assert.That(new MissionProgress(0, 0, 2, 2, 0, 0, Weights).IsComplete, Is.True);
        }

        [Test]
        public void RoundedPercentageCannotFinishBeforeLastRequiredObjective()
        {
            var progress = new MissionProgress(99999, 100000, 7, 7, 2, 2, Weights);
            Assert.That(progress.Fraction, Is.GreaterThan(0.999d).And.LessThan(1d));
            Assert.That(progress.DisplayPercent, Is.EqualTo(99));
            Assert.That(progress.IsComplete, Is.False);
        }

        [Test]
        public void EmptyMissionDoesNotCompleteAndInvalidCountsAreClamped()
        {
            var empty = new MissionProgress(0, 0, 0, 0, 0, 0, Weights);
            Assert.That(empty.IsComplete, Is.False);
            Assert.That(empty.DisplayPercent, Is.Zero);
            var clamped = new MissionProgress(100, 16, -5, 7, 20, 2, Weights);
            Assert.That(clamped.TrashDone, Is.EqualTo(16));
            Assert.That(clamped.StainsDone, Is.Zero);
            Assert.That(clamped.FurnitureDone, Is.EqualTo(2));
            Assert.That(clamped.Fraction, Is.InRange(0d, 1d));
        }

        [Test]
        public void ZeroWeightsUseSafeActiveCategoryFallback()
        {
            var progress = new MissionProgress(1, 2, 0, 0, 0, 0, Vector3.zero);
            Assert.That(progress.Fraction, Is.EqualTo(0.5d));
            Assert.That(progress.IsComplete, Is.False);
        }
    }
}
