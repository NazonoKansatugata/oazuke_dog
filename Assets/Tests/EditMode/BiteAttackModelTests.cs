using NUnit.Framework;
using OazukeDog.Characters;

namespace OazukeDog.Tests
{
    public sealed class BiteAttackModelTests
    {
        [TestCase(20f, false)]
        [TestCase(21f, true)]
        [TestCase(99f, true)]
        [TestCase(100f, false)]
        public void CanStartAttack_RequiresHeldSnackInAttackRange(
            float distance,
            bool expected)
        {
            BiteAttackModel model = new BiteAttackModel();

            Assert.That(model.CanStartAttack(distance, true), Is.EqualTo(expected));
        }

        [Test]
        public void CanStartAttack_RejectsUnheldSnack()
        {
            BiteAttackModel model = new BiteAttackModel();

            Assert.That(model.CanStartAttack(80f, false), Is.False);
        }

        [Test]
        public void Begin_StoresOffsetTargetDurationAndStage()
        {
            BiteAttackModel model = new BiteAttackModel();

            model.Begin(80f, 0.7f);

            Assert.That(model.CurrentTargetDistance, Is.EqualTo(75f));
            Assert.That(model.InitialDelay, Is.EqualTo(0.7f));
            Assert.That(model.AttackStage, Is.EqualTo(1));
            Assert.That(model.IsFollowingUp, Is.False);
        }

        [TestCase(74.99f, false)]
        [TestCase(75f, true)]
        [TestCase(95f, true)]
        public void ResolveImpact_CapturesOnlyAtOrBeyondTarget(
            float snackDistance,
            bool expected)
        {
            BiteAttackModel model = new BiteAttackModel();
            model.Begin(80f, 0.7f);

            Assert.That(model.ResolveImpact(snackDistance), Is.EqualTo(expected));
        }

        [Test]
        public void TryBeginFollowUp_AdvancesStageAndKeepsInitialDelay()
        {
            BiteAttackModel model = new BiteAttackModel();
            model.Begin(75f, 0.63f);

            bool started = model.TryBeginFollowUp(60f);

            Assert.That(started, Is.True);
            Assert.That(model.CurrentTargetDistance, Is.EqualTo(60f));
            Assert.That(model.AttackStage, Is.EqualTo(2));
            Assert.That(model.InitialDelay, Is.EqualTo(0.63f));
            Assert.That(model.IsFollowingUp, Is.True);
        }

        [TestCase(80f, 55f)]
        [TestCase(0f, 15f)]
        public void TryBeginFollowUp_RejectsNonForwardStep(
            float nextDistance,
            float currentDistance)
        {
            BiteAttackModel model = new BiteAttackModel();
            model.Begin(currentDistance, 0.7f);

            Assert.That(model.TryBeginFollowUp(nextDistance), Is.EqualTo(false));
        }

        [Test]
        public void TryBeginFollowUp_AllowsFinalAttackAtSafeBoundary()
        {
            BiteAttackModel model = new BiteAttackModel();
            model.Begin(40f, 0.7f);

            Assert.That(model.TryBeginFollowUp(20f), Is.True);
            Assert.That(model.TryBeginFollowUp(20f), Is.False);
            Assert.That(model.CurrentTargetDistance, Is.EqualTo(20f));
        }

        [Test]
        public void Reset_ClearsAttackProgress()
        {
            BiteAttackModel model = new BiteAttackModel();
            model.Begin(80f, 0.7f);
            model.TryBeginFollowUp(60f);

            model.Reset();

            Assert.That(model.AttackStage, Is.Zero);
            Assert.That(model.CurrentTargetDistance, Is.Zero);
            Assert.That(model.InitialDelay, Is.Zero);
            Assert.That(model.IsFollowingUp, Is.False);
        }
    }
}
