using System;

namespace Outpost.Combat
{
    public sealed class OverdriveState
    {
        private double activeFrom = double.PositiveInfinity;
        private double activeUntil = double.NegativeInfinity;
        public int Charge { get; private set; }

        public void AddKill(bool heavy, float multiplier = 1f)
        {
            if (float.IsNaN(multiplier) || float.IsInfinity(multiplier) || multiplier <= 0) return;
            Charge = Math.Min(100, Charge + Math.Max(1, (int)Math.Round((heavy ? 14 : 7) * multiplier)));
        }

        public bool TryActivate(double now)
        {
            if (!IsFinite(now) || Charge < 100 || IsActive(now)) return false;
            Charge = 0;
            activeFrom = now;
            activeUntil = now + 6;
            return true;
        }

        public bool IsActive(double now)
        {
            return IsFinite(now) && now >= activeFrom && now < activeUntil;
        }

        public double Remaining(double now)
        {
            return IsActive(now) ? activeUntil - now : 0;
        }

        public double FireRateMultiplier(double now) { return IsActive(now) ? 1.25 : 1; }
        public double MovementMultiplier(double now) { return IsActive(now) ? 1.1 : 1; }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
