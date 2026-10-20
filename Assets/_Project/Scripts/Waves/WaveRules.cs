using System;

namespace Outpost.Waves
{
    [Serializable]
    public sealed class WaveRosterEntry
    {
        public EnemyKind Kind;
        public int ThreatCost = 1;
        public int UnlockWave = 1;
        public int Weight = 1;
    }

    [Serializable]
    public sealed class WaveRules
    {
        public int BaseBudget = 8;
        public int BudgetStep = 3;
        public double PreparationSeconds = 3;
        public int BossWave = 10;
        public WaveRosterEntry[] Roster =
        {
            new WaveRosterEntry { Kind = EnemyKind.Skitter, ThreatCost = 1, UnlockWave = 1, Weight = 1 },
            new WaveRosterEntry { Kind = EnemyKind.Spitter, ThreatCost = 2, UnlockWave = 3, Weight = 1 },
            new WaveRosterEntry { Kind = EnemyKind.Bulwark, ThreatCost = 4, UnlockWave = 5, Weight = 1 }
        };
    }
}
