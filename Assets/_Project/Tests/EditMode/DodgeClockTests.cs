using NUnit.Framework;
using Outpost.Core;

namespace Outpost.Tests
{
    public sealed class DodgeClockTests
    {
        [Test]
        public void RejectsStationaryInputWithoutSpendingCooldown()
        {
            var clock = new DodgeClock(4, 0.18);
            Assert.That(clock.TryStart(0, false), Is.False);
            Assert.That(clock.TryStart(0, true), Is.True);
        }

        [Test]
        public void DurationAndCooldownHaveExactBoundaries()
        {
            var clock = new DodgeClock(4, 0.18);
            Assert.That(clock.TryStart(0, true), Is.True);
            Assert.That(clock.IsActive(0.179), Is.True);
            Assert.That(clock.IsActive(0.18), Is.False);
            Assert.That(clock.TryStart(3.999, true), Is.False);
            Assert.That(clock.TryStart(4, true), Is.True);
            Assert.That(clock.Remaining(100), Is.Zero);
        }

        [Test]
        public void RejectsNonFiniteTimes()
        {
            var clock = new DodgeClock(4, 0.18);
            Assert.That(clock.TryStart(double.NaN, true), Is.False);
            Assert.That(clock.TryStart(double.PositiveInfinity, true), Is.False);
        }

        [Test]
        public void LastFrameCannotOvershootDodgeDistance()
        {
            var clock = new DodgeClock(4, 0.18);
            clock.TryStart(0, true);
            Assert.That(clock.ActiveSeconds(0.17, 0.1), Is.EqualTo(0.01).Within(0.00001));
            Assert.That(clock.ActiveSeconds(0.18, 0.1), Is.Zero);
        }
    }
}
