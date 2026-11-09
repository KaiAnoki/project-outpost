using System;
using System.Collections.Generic;

namespace Outpost.Waves
{
    public enum EnemyKind { Skitter, Spitter, Bulwark, CoreWarden }
    public enum RunState { Preparing, Spawning, Fighting, Intermission, UpgradeSelection, Victory, Defeat }

    public static class WavePlan
    {
        public static EnemyKind[] Build(int wave, int seed)
        {
            return Build(wave, seed, new WaveRules());
        }

        public static EnemyKind[] Build(int wave, int seed, WaveRules rules)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            Validate(rules);
            if (wave < 1 || wave > rules.BossWave) throw new ArgumentOutOfRangeException(nameof(wave));
            if (wave == rules.BossWave) return new[] { EnemyKind.CoreWarden };

            int budget = checked(rules.BaseBudget + rules.BudgetStep * (wave - 1));
            var enemies = new List<EnemyKind>();
            // First appearances are guaranteed rather than left to seeded luck.
            foreach (var entry in rules.Roster)
            {
                if (entry.UnlockWave != wave) continue;
                if (entry.ThreatCost > budget) throw new ArgumentException("The wave budget cannot fit its introduced enemies.", nameof(rules));
                enemies.Add(entry.Kind);
                budget -= entry.ThreatCost;
            }
            var random = new Random(unchecked(seed * 397 ^ wave));
            while (budget > 0)
            {
                double totalWeight = 0;
                foreach (var entry in rules.Roster)
                    if (entry.UnlockWave <= wave && entry.ThreatCost <= budget) totalWeight += entry.Weight;
                if (totalWeight <= 0) break;
                double choice = random.NextDouble() * totalWeight;
                foreach (var entry in rules.Roster)
                {
                    if (entry.UnlockWave > wave || entry.ThreatCost > budget || entry.Weight == 0) continue;
                    choice -= entry.Weight;
                    if (choice >= 0) continue;
                    enemies.Add(entry.Kind);
                    budget -= entry.ThreatCost;
                    break;
                }
            }
            if (enemies.Count == 0) throw new ArgumentException("The roster cannot produce an enemy within this wave's budget.", nameof(rules));
            for (int i = enemies.Count - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                var value = enemies[i];
                enemies[i] = enemies[other];
                enemies[other] = value;
            }
            return enemies.ToArray();
        }

        private static void Validate(WaveRules rules)
        {
            if (rules.BaseBudget <= 0 || rules.BudgetStep < 0 || rules.BossWave <= 0 ||
                double.IsNaN(rules.PreparationSeconds) || double.IsInfinity(rules.PreparationSeconds) || rules.PreparationSeconds < 0)
                throw new ArgumentException("Wave budgets, boss wave and preparation time must be valid.", nameof(rules));
            if (rules.Roster == null || rules.Roster.Length == 0)
                throw new ArgumentException("A wave roster is required.", nameof(rules));
            var kinds = new HashSet<EnemyKind>();
            foreach (var entry in rules.Roster)
            {
                if (entry == null || entry.ThreatCost <= 0 || entry.UnlockWave < 1 || entry.Weight < 0 ||
                    entry.Kind < EnemyKind.Skitter || entry.Kind >= EnemyKind.CoreWarden || !kinds.Add(entry.Kind))
                    throw new ArgumentException("Wave roster entries require unique normal enemies, positive costs and nonnegative weights.", nameof(rules));
            }
        }
    }
}
