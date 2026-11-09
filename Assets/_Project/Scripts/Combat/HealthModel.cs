using System;

namespace Outpost.Combat
{
    public sealed class HealthModel
    {
        public float Maximum { get; private set; }
        public float Current { get; private set; }
        public bool IsDead { get { return Current <= 0; } }
        public int DeathEvents { get; private set; }

        public HealthModel(float maximum)
        {
            if (!IsPositiveFinite(maximum)) throw new ArgumentOutOfRangeException(nameof(maximum));
            Maximum = maximum;
            Current = maximum;
        }

        public bool Damage(float amount, bool invulnerable = false)
        {
            if (IsDead || invulnerable || !IsPositiveFinite(amount)) return false;
            Current = Math.Max(0, Current - amount);
            if (IsDead) DeathEvents++;
            return true;
        }

        public float Heal(float amount)
        {
            if (IsDead || !IsPositiveFinite(amount)) return 0;
            float healed = Math.Min(amount, Maximum - Current);
            Current += healed;
            return healed;
        }

        public void IncreaseMaximum(float bonus)
        {
            if (!IsPositiveFinite(bonus) || IsDead) return;
            Maximum += bonus;
            Current = Math.Min(Maximum, Current + bonus);
        }

        private static bool IsPositiveFinite(float value)
        {
            return value > 0 && !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}
