using System;

namespace Outpost.Combat
{
    public sealed class WeaponCycle
    {
        private readonly double interval;
        private readonly double reload;
        private double nextFire = double.NegativeInfinity;
        private double reloadEnds;

        public int Ammo { get; private set; }
        public int Magazine { get; private set; }
        public bool IsReloading { get; private set; }
        public double ReloadMultiplier { get; set; } = 1;

        public WeaponCycle(int magazine, double interval, double reload)
        {
            if (magazine <= 0) throw new ArgumentOutOfRangeException(nameof(magazine));
            if (!IsFinite(interval) || interval <= 0) throw new ArgumentOutOfRangeException(nameof(interval));
            if (!IsFinite(reload) || reload <= 0) throw new ArgumentOutOfRangeException(nameof(reload));
            Magazine = magazine;
            Ammo = magazine;
            this.interval = interval;
            this.reload = reload;
        }

        public bool TryFire(double now, double rateMultiplier = 1)
        {
            if (!IsFinite(now) || !IsFinite(rateMultiplier) || rateMultiplier <= 0) return false;
            Tick(now);
            if (IsReloading || Ammo <= 0 || !HasReached(now, nextFire)) return false;
            Ammo--;
            // Schedule from the accepted shot, so a delayed frame cannot bank a burst.
            nextFire = now + interval / rateMultiplier;
            if (Ammo == 0) BeginReload(now);
            return true;
        }

        public bool TryBurstRound(double now)
        {
            if (!IsFinite(now) || IsReloading || Ammo <= 0) return false;
            Ammo--;
            if (Ammo == 0) BeginReload(now);
            return true;
        }

        public bool BeginReload(double now)
        {
            if (!IsFinite(now)) return false;
            Tick(now);
            if (IsReloading || Ammo == Magazine) return false;
            IsReloading = true;
            reloadEnds = now + reload * (IsFinite(ReloadMultiplier) && ReloadMultiplier > 0 ? ReloadMultiplier : 1);
            return true;
        }

        public void Tick(double now)
        {
            if (!IsFinite(now) || !IsReloading || !HasReached(now, reloadEnds)) return;
            Ammo = Magazine;
            IsReloading = false;
        }

        public double ReloadRemaining(double now)
        {
            return IsReloading && IsFinite(now) ? Math.Max(0, reloadEnds - now) : 0;
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private static bool HasReached(double now, double deadline)
        {
            // Decimal durations can add one binary rounding unit at an exact boundary.
            return now >= deadline || deadline - now <= 0.000000001;
        }
    }
}
