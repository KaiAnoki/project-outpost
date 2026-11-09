using System;
using System.Collections.Generic;

namespace Outpost.Waves
{
    public sealed class WaveProgression
    {
        private readonly int seed;
        private readonly int cap;
        private readonly double intermission;
        private readonly WaveRules rules;
        private readonly HashSet<int> usedIds = new HashSet<int>();
        private readonly Dictionary<int, EnemyKind> alive = new Dictionary<int, EnemyKind>();
        private EnemyKind[] plan;
        private int cursor;
        private int nonBossAlive;
        private bool started;
        private double transitionAt;

        public int Wave { get; private set; }
        public RunState State { get; private set; }
        public int AliveCount { get { return alive.Count; } }
        public int RemainingToSpawn { get { return plan.Length - cursor; } }
        public int ClearedWaves { get; private set; }
        public int VictoryEvents { get; private set; }
        public int DefeatEvents { get; private set; }
        public int TotalSpawned { get; private set; }
        public bool IsBossAlive { get; private set; }
        public bool NeedsUpgrade { get { return State == RunState.UpgradeSelection; } }
        public bool CompleteUpgrade(double now)
        {
            if (State != RunState.UpgradeSelection || !IsFinite(now)) return false;
            State = RunState.Intermission;
            transitionAt = now + intermission;
            return true;
        }

        public WaveProgression(int seed, int cap = 28, double intermission = 7, WaveRules rules = null)
        {
            if (cap <= 0) throw new ArgumentOutOfRangeException(nameof(cap));
            if (!IsFinite(intermission) || intermission < 0) throw new ArgumentOutOfRangeException(nameof(intermission));
            this.seed = seed;
            this.cap = cap;
            this.intermission = intermission;
            this.rules = rules ?? new WaveRules();
            Wave = 1;
            State = RunState.Preparing;
            plan = WavePlan.Build(Wave, seed, this.rules);
        }

        public void Start(double now)
        {
            if (started || IsTerminal || !IsFinite(now)) return;
            started = true;
            transitionAt = now + rules.PreparationSeconds;
        }

        public void Tick(double now)
        {
            if (!started || IsTerminal || !IsFinite(now) || now < transitionAt) return;
            if (State == RunState.Preparing) State = RunState.Spawning;
            else if (State == RunState.Intermission)
            {
                Wave++;
                plan = WavePlan.Build(Wave, seed, rules);
                cursor = 0;
                State = RunState.Spawning;
            }
        }

        public bool TrySpawn(int id, out EnemyKind kind)
        {
            kind = default(EnemyKind);
            if (State != RunState.Spawning || !started || RemainingToSpawn == 0 || usedIds.Contains(id)) return false;
            var next = plan[cursor];
            if (next != EnemyKind.CoreWarden && nonBossAlive >= cap) return false;
            kind = next;
            Register(id, kind);
            cursor++;
            if (RemainingToSpawn == 0) State = RunState.Fighting;
            return true;
        }

        public bool TryRegisterSummon(int id)
        {
            if (State != RunState.Fighting || !IsBossAlive || nonBossAlive >= cap || usedIds.Contains(id)) return false;
            Register(id, EnemyKind.Skitter);
            return true;
        }

        public bool RegisterDeath(int id, double now)
        {
            EnemyKind kind;
            if (IsTerminal || !IsFinite(now) || !alive.TryGetValue(id, out kind)) return false;
            alive.Remove(id);
            if (kind == EnemyKind.CoreWarden)
            {
                IsBossAlive = false;
                alive.Clear();
                nonBossAlive = 0;
                ClearedWaves++;
                VictoryEvents++;
                State = RunState.Victory;
            }
            else
            {
                nonBossAlive--;
                if (RemainingToSpawn == 0 && AliveCount == 0)
                {
                    ClearedWaves++;
                    if (Wave == 3 || Wave == 6 || Wave == 9) State = RunState.UpgradeSelection;
                    else { State = RunState.Intermission; transitionAt = now + intermission; }
                }
            }
            return true;
        }

        public void Defeat()
        {
            if (IsTerminal) return;
            State = RunState.Defeat;
            DefeatEvents++;
        }

        private void Register(int id, EnemyKind kind)
        {
            usedIds.Add(id);
            alive.Add(id, kind);
            TotalSpawned++;
            if (kind == EnemyKind.CoreWarden) IsBossAlive = true;
            else nonBossAlive++;
        }

        private bool IsTerminal { get { return State == RunState.Victory || State == RunState.Defeat; } }
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
