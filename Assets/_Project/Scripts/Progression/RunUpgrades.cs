using System;
using Outpost.Combat;

namespace Outpost.Progression
{
    public enum UpgradeKind { HotBarrel, QuickHands, LightBoots, ReinforcedSuit, FocusedBurst, FastCharge }

    public sealed class RunUpgrades
    {
        private readonly int[] counts = new int[6];
        public float DamageMultiplier => (float)Math.Pow(1.12, counts[(int)UpgradeKind.HotBarrel]);
        public float ReloadMultiplier => (float)Math.Pow(0.85, counts[(int)UpgradeKind.QuickHands]);
        public float MovementMultiplier => (float)Math.Pow(1.10, counts[(int)UpgradeKind.LightBoots]);
        public float SpreadMultiplier => (float)Math.Pow(0.90, counts[(int)UpgradeKind.FocusedBurst]);
        public float ChargeMultiplier => (float)Math.Pow(1.25, counts[(int)UpgradeKind.FastCharge]);

        public static UpgradeKind[] Choices(int seed, int wave)
        {
            if (wave != 3 && wave != 6 && wave != 9) return Array.Empty<UpgradeKind>();
            var choices = new[] {
                UpgradeKind.HotBarrel, UpgradeKind.QuickHands, UpgradeKind.LightBoots,
                UpgradeKind.ReinforcedSuit, UpgradeKind.FocusedBurst, UpgradeKind.FastCharge
            };
            var random = new Random(unchecked(seed * 397 ^ wave));
            for (var i = choices.Length - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                var temp = choices[i]; choices[i] = choices[j]; choices[j] = temp;
            }
            return new[] { choices[0], choices[1], choices[2] };
        }

        public void Apply(UpgradeKind kind, HealthModel health)
        {
            var id = (int)kind;
            if (id < 0 || id >= counts.Length) throw new ArgumentOutOfRangeException(nameof(kind));
            if (kind == UpgradeKind.ReinforcedSuit && health != null) health.IncreaseMaximum(20);
            counts[id]++;
        }

        public static string Describe(UpgradeKind kind)
        {
            switch (kind)
            {
                case UpgradeKind.HotBarrel: return "HOT BARREL / +12% damage";
                case UpgradeKind.QuickHands: return "QUICK HANDS / -15% reload";
                case UpgradeKind.LightBoots: return "LIGHT BOOTS / +10% movement";
                case UpgradeKind.ReinforcedSuit: return "REINFORCED SUIT / +20 max HP and heal 20";
                case UpgradeKind.FocusedBurst: return "FOCUSED BURST / -10% spread";
                case UpgradeKind.FastCharge: return "FAST CHARGE / +25% Overdrive charge";
                default: return "Unknown upgrade";
            }
        }
    }
}

