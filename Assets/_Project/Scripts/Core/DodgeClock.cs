using System;

namespace Outpost.Core
{
    // Pure gameplay rule. Time is supplied by the simulation, never read here.
    public sealed class DodgeClock
    {
        private readonly double cooldown;
        private readonly double duration;
        private double startedAt = double.NegativeInfinity;

        public DodgeClock(double cooldown, double duration)
        {
            if (double.IsNaN(cooldown) || double.IsInfinity(cooldown) || cooldown <= 0)
                throw new ArgumentOutOfRangeException(nameof(cooldown));
            if (double.IsNaN(duration) || double.IsInfinity(duration) || duration <= 0 || duration > cooldown)
                throw new ArgumentOutOfRangeException(nameof(duration));
            this.cooldown = cooldown;
            this.duration = duration;
        }

        public bool TryStart(double now, bool hasMovement)
        {
            if (!hasMovement || double.IsNaN(now) || double.IsInfinity(now) || now < startedAt || Remaining(now) > 0)
                return false;
            startedAt = now;
            return true;
        }

        public bool IsActive(double now) => now >= startedAt && now < startedAt + duration;
        public double Remaining(double now) => Math.Max(0, startedAt + cooldown - now);
        public double ActiveSeconds(double now, double deltaTime) =>
            Math.Max(0, Math.Min(now + deltaTime, startedAt + duration) - Math.Max(now, startedAt));
    }
}
