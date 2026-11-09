using System;
using System.Collections.Generic;
using NUnit.Framework;
using Outpost.Combat;
using Outpost.Input;
using Outpost.Waves;
using UnityEngine;

namespace Outpost.Tests
{
    public sealed class CombatRulesTests
    {
        [Test]
        public void HeldMovementRequiresReleaseAfterPause()
        {
            var gate=new MovementReleaseGate();
            Assert.That(gate.Read(Vector2.zero),Is.EqualTo(Vector2.zero));
            Assert.That(gate.Read(Vector2.right),Is.EqualTo(Vector2.right));
            gate.RequireRelease();
            Assert.That(gate.Read(Vector2.right),Is.EqualTo(Vector2.zero),"A held move must not resume after focus returns");
            Assert.That(gate.Read(Vector2.zero),Is.EqualTo(Vector2.zero));
            Assert.That(gate.Read(Vector2.right),Is.EqualTo(Vector2.right),"A fresh move must work after release");
        }
        [Test]
        public void DamageRespectsInvulnerabilityAndCountsDeathOnce()
        {
            var health = new HealthModel(100);
            Assert.That(health.Damage(13, true), Is.False);
            Assert.That(health.Current, Is.EqualTo(100));
            Assert.That(health.Damage(13), Is.True);
            Assert.That(health.Current, Is.EqualTo(87));
            Assert.That(health.Damage(1000), Is.True);
            Assert.That(health.Current, Is.Zero);
            Assert.That(health.IsDead, Is.True);
            Assert.That(health.Damage(1), Is.False);
            Assert.That(health.DeathEvents, Is.EqualTo(1));
        }

        [Test]
        public void HealingClampsToMaximumAndCannotRevive()
        {
            var health = new HealthModel(100);
            health.Damage(30);
            Assert.That(health.Heal(50), Is.EqualTo(30));
            Assert.That(health.Current, Is.EqualTo(health.Maximum));
            health.Damage(100);
            Assert.That(health.Heal(100), Is.Zero);
            Assert.That(health.Current, Is.Zero);
        }

        [Test]
        public void HealthRejectsInvalidAmountsWithoutCorruptingState()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new HealthModel(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HealthModel(float.NaN));
            var health = new HealthModel(100);
            Assert.That(health.Damage(-10), Is.False);
            Assert.That(health.Damage(float.NaN), Is.False);
            Assert.That(health.Damage(float.PositiveInfinity), Is.False);
            Assert.That(health.Heal(float.NaN), Is.Zero);
            Assert.That(health.Current, Is.EqualTo(100));
        }

        [Test]
        public void FiringRequiresTheExactIntervalWithoutCatchupBurst()
        {
            var weapon = new WeaponCycle(30, 1.0 / 6.0, 1.4);
            Assert.That(weapon.TryFire(0), Is.True);
            Assert.That(weapon.TryFire(0.166), Is.False);
            Assert.That(weapon.TryFire(1.0 / 6.0), Is.True);
            Assert.That(weapon.TryFire(10), Is.True);
            Assert.That(weapon.TryFire(10), Is.False);
            Assert.That(weapon.Ammo, Is.EqualTo(27));
        }

        [Test]
        public void FinalRoundStartsReloadAndCompletesAtExactBoundary()
        {
            var weapon = new WeaponCycle(2, 0.5, 1.4);
            weapon.TryFire(0);
            Assert.That(weapon.TryFire(0.5), Is.True);
            Assert.That(weapon.Ammo, Is.Zero);
            Assert.That(weapon.IsReloading, Is.True);
            Assert.That(weapon.ReloadRemaining(0.5), Is.EqualTo(1.4).Within(0.000001));
            Assert.That(weapon.TryFire(1.899), Is.False);
            Assert.That(weapon.TryFire(1.9), Is.True);
            Assert.That(weapon.Ammo, Is.EqualTo(1));
            Assert.That(weapon.IsReloading, Is.False);
        }

        [Test]
        public void ManualReloadDoesNotRestartAndFullMagazineCannotReload()
        {
            var weapon = new WeaponCycle(6, 0.9, 1.8);
            Assert.That(weapon.BeginReload(0), Is.False);
            weapon.TryFire(0);
            Assert.That(weapon.BeginReload(0.1), Is.True);
            Assert.That(weapon.BeginReload(1), Is.False);
            weapon.Tick(1.9);
            Assert.That(weapon.Ammo, Is.EqualTo(6));
            Assert.That(weapon.ReloadRemaining(10), Is.Zero);
        }

        [Test]
        public void UnequippedWeaponReloadAndCooldownAdvanceIndependently()
        {
            var rifle = new WeaponCycle(1, 0.2, 1.4);
            var cannon = new WeaponCycle(6, 0.9, 1.8);
            rifle.TryFire(0);
            Assert.That(cannon.TryFire(0), Is.True);
            rifle.Tick(1.4);
            cannon.Tick(1.4);
            Assert.That(rifle.Ammo, Is.EqualTo(1));
            Assert.That(rifle.TryFire(1.4), Is.True);
            Assert.That(cannon.Ammo, Is.EqualTo(5));
        }

        [Test]
        public void FireRateMultiplierChangesIntervalAndInvalidInputsSpendNothing()
        {
            var weapon = new WeaponCycle(30, 0.2, 1.4);
            Assert.That(weapon.TryFire(double.NaN), Is.False);
            Assert.That(weapon.TryFire(0, 0), Is.False);
            Assert.That(weapon.TryFire(0, 1.25), Is.True);
            Assert.That(weapon.TryFire(0.159), Is.False);
            Assert.That(weapon.TryFire(0.16), Is.True);
            Assert.That(weapon.Ammo, Is.EqualTo(28));
        }

        [Test]
        public void OverdriveChargesCapsConsumesAndExpiresAtSixSeconds()
        {
            var overdrive = new OverdriveState();
            Assert.That(overdrive.TryActivate(0), Is.False);
            overdrive.AddKill(false);
            overdrive.AddKill(true);
            Assert.That(overdrive.Charge, Is.EqualTo(21));
            for (int i = 0; i < 20; i++) overdrive.AddKill(false);
            Assert.That(overdrive.Charge, Is.EqualTo(100));
            Assert.That(overdrive.TryActivate(2), Is.True);
            Assert.That(overdrive.Charge, Is.Zero);
            Assert.That(overdrive.IsActive(7.999), Is.True);
            Assert.That(overdrive.Remaining(2), Is.EqualTo(6));
            Assert.That(overdrive.FireRateMultiplier(2), Is.EqualTo(1.25));
            Assert.That(overdrive.MovementMultiplier(2), Is.EqualTo(1.1));
            Assert.That(overdrive.IsActive(8), Is.False);
            Assert.That(overdrive.FireRateMultiplier(8), Is.EqualTo(1));
            Assert.That(overdrive.MovementMultiplier(8), Is.EqualTo(1));
        }

        [Test]
        public void OverdriveCannotExtendAnActiveDurationOrConsumeChargeForInvalidTime()
        {
            var overdrive = new OverdriveState();
            for (int i = 0; i < 8; i++) overdrive.AddKill(true);
            Assert.That(overdrive.TryActivate(double.NaN), Is.False);
            Assert.That(overdrive.Charge, Is.EqualTo(100));
            overdrive.TryActivate(0);
            for (int i = 0; i < 8; i++) overdrive.AddKill(true);
            Assert.That(overdrive.TryActivate(1), Is.False);
            Assert.That(overdrive.TryActivate(6), Is.True);
        }

        [Test]
        public void WaveBudgetsAndUnlocksAreEnforcedForEverySeed()
        {
            for (int seed = 0; seed < 32; seed++)
            for (int wave = 1; wave <= 9; wave++)
            {
                var plan = WavePlan.Build(wave, seed);
                int threat = 0;
                foreach (var kind in plan)
                {
                    threat += kind == EnemyKind.Skitter ? 1 : kind == EnemyKind.Spitter ? 2 : 4;
                    Assert.That(kind != EnemyKind.Spitter || wave >= 3, Is.True);
                    Assert.That(kind != EnemyKind.Bulwark || wave >= 5, Is.True);
                    Assert.That(kind, Is.Not.EqualTo(EnemyKind.CoreWarden));
                }
                Assert.That(threat, Is.EqualTo(8 + 3 * (wave - 1)));
                if (wave == 3) Assert.That(plan, Does.Contain(EnemyKind.Spitter));
                if (wave == 5) Assert.That(plan, Does.Contain(EnemyKind.Bulwark));
            }
        }

        [Test]
        public void WavePlansAreRepeatableButSeedsChangeLaterRosters()
        {
            Assert.That(WavePlan.Build(7, 42), Is.EqualTo(WavePlan.Build(7, 42)));
            var rosters = new HashSet<string>();
            for (int seed = 0; seed < 10; seed++) rosters.Add(string.Join(",", WavePlan.Build(7, seed)));
            Assert.That(rosters.Count, Is.GreaterThan(1));
            Assert.That(WavePlan.Build(10, 42), Is.EqualTo(new[] { EnemyKind.CoreWarden }));
            Assert.Throws<ArgumentOutOfRangeException>(() => WavePlan.Build(11, 1));
        }

        [Test]
        public void InitialCountdownAndDuplicateSpawnNeverSpendBudget()
        {
            var waves = new WaveProgression(42);
            EnemyKind kind;
            Assert.That(waves.TrySpawn(1, out kind), Is.False);
            waves.Start(10);
            waves.Start(100);
            waves.Tick(12.999);
            Assert.That(waves.State, Is.EqualTo(RunState.Preparing));
            waves.Tick(13);
            Assert.That(waves.State, Is.EqualTo(RunState.Spawning));
            Assert.That(waves.TrySpawn(1, out kind), Is.True);
            Assert.That(kind, Is.EqualTo(EnemyKind.Skitter));
            Assert.That(waves.TrySpawn(1, out kind), Is.False);
            Assert.That(waves.RemainingToSpawn, Is.EqualTo(7));
            Assert.That(waves.AliveCount, Is.EqualTo(1));
        }

        [Test]
        public void ActiveCapReleasesOnlyAfterAUniqueDeath()
        {
            var waves = new WaveProgression(1, 2);
            waves.Start(0);
            waves.Tick(3);
            EnemyKind kind;
            Assert.That(waves.TrySpawn(1, out kind), Is.True);
            Assert.That(waves.TrySpawn(2, out kind), Is.True);
            Assert.That(waves.TrySpawn(3, out kind), Is.False);
            Assert.That(waves.RegisterDeath(1, 3), Is.True);
            Assert.That(waves.RegisterDeath(1, 3), Is.False);
            Assert.That(waves.TrySpawn(1, out kind), Is.False);
            Assert.That(waves.TrySpawn(3, out kind), Is.True);
            Assert.That(waves.AliveCount, Is.EqualTo(2));
        }

        [Test]
        public void WaveRequiresEntireBudgetAndAllDeathsThenSevenSecondIntermission()
        {
            var waves = new WaveProgression(1);
            waves.Start(0);
            waves.Tick(3);
            EnemyKind kind;
            waves.TrySpawn(1, out kind);
            waves.RegisterDeath(1, 3);
            Assert.That(waves.State, Is.EqualTo(RunState.Spawning));
            for (int id = 2; id <= 8; id++) waves.TrySpawn(id, out kind);
            Assert.That(waves.State, Is.EqualTo(RunState.Fighting));
            for (int id = 2; id < 8; id++) waves.RegisterDeath(id, 4);
            Assert.That(waves.State, Is.EqualTo(RunState.Fighting));
            waves.RegisterDeath(8, 4);
            Assert.That(waves.ClearedWaves, Is.EqualTo(1));
            Assert.That(waves.State, Is.EqualTo(RunState.Intermission));
            waves.Tick(10.999);
            Assert.That(waves.Wave, Is.EqualTo(1));
            waves.Tick(11);
            Assert.That(waves.Wave, Is.EqualTo(2));
            Assert.That(waves.State, Is.EqualTo(RunState.Spawning));
            Assert.That(waves.TrySpawn(1, out kind), Is.False);
            Assert.That(waves.RemainingToSpawn, Is.EqualTo(11));
        }

        [Test]
        public void BossSpawnsOnceSummonsAreCappedAndBossDeathWinsOnce()
        {
            int nextId;
            var waves = ReachBoss(out nextId);
            EnemyKind kind;
            Assert.That(waves.TryRegisterSummon(nextId + 10), Is.False);
            int bossId = nextId++;
            Assert.That(waves.TrySpawn(bossId, out kind), Is.True);
            Assert.That(kind, Is.EqualTo(EnemyKind.CoreWarden));
            Assert.That(waves.TrySpawn(nextId++, out kind), Is.False);
            Assert.That(waves.IsBossAlive, Is.True);
            int firstSummonId = nextId;
            for (int i = 0; i < 28; i++) Assert.That(waves.TryRegisterSummon(nextId++), Is.True);
            Assert.That(waves.TryRegisterSummon(nextId++), Is.False);
            Assert.That(waves.AliveCount, Is.EqualTo(29));
            Assert.That(waves.RegisterDeath(bossId, 1000), Is.True);
            Assert.That(waves.State, Is.EqualTo(RunState.Victory));
            Assert.That(waves.AliveCount, Is.Zero);
            Assert.That(waves.RegisterDeath(firstSummonId, 1000), Is.False);
            Assert.That(waves.ClearedWaves, Is.EqualTo(10));
            Assert.That(waves.RegisterDeath(bossId, 1000), Is.False);
            waves.Defeat();
            waves.Tick(2000);
            Assert.That(waves.TryRegisterSummon(nextId++), Is.False);
            Assert.That(waves.VictoryEvents, Is.EqualTo(1));
            Assert.That(waves.DefeatEvents, Is.Zero);
        }

        [Test]
        public void DefeatIsTerminalAndCannotBeOverwrittenByDeathOrStart()
        {
            var waves = new WaveProgression(1);
            waves.Start(0);
            waves.Tick(3);
            EnemyKind kind;
            waves.TrySpawn(1, out kind);
            waves.Defeat();
            waves.Defeat();
            waves.Start(100);
            waves.Tick(1000);
            Assert.That(waves.RegisterDeath(1, 1000), Is.False);
            Assert.That(waves.TrySpawn(2, out kind), Is.False);
            Assert.That(waves.TryRegisterSummon(3), Is.False);
            Assert.That(waves.State, Is.EqualTo(RunState.Defeat));
            Assert.That(waves.DefeatEvents, Is.EqualTo(1));
            Assert.That(waves.VictoryEvents, Is.Zero);
        }

        [Test]
        public void ConfiguredCostsUnlocksAndWeightsDriveTheActualRoster()
        {
            var rules = new WaveRules
            {
                BaseBudget = 12, BudgetStep = 0, BossWave = 5,
                Roster = new[]
                {
                    new WaveRosterEntry { Kind = EnemyKind.Skitter, ThreatCost = 2, UnlockWave = 1, Weight = 1 },
                    new WaveRosterEntry { Kind = EnemyKind.Spitter, ThreatCost = 4, UnlockWave = 2, Weight = 0 },
                    new WaveRosterEntry { Kind = EnemyKind.Bulwark, ThreatCost = 4, UnlockWave = 4, Weight = 0 }
                }
            };
            Assert.That(WavePlan.Build(1, 42, rules), Is.EqualTo(new[]
            {
                EnemyKind.Skitter, EnemyKind.Skitter, EnemyKind.Skitter,
                EnemyKind.Skitter, EnemyKind.Skitter, EnemyKind.Skitter
            }));
            var introduction = WavePlan.Build(2, 42, rules);
            Assert.That(Array.FindAll(introduction, kind => kind == EnemyKind.Spitter).Length, Is.EqualTo(1));
            Assert.That(Array.FindAll(introduction, kind => kind == EnemyKind.Skitter).Length, Is.EqualTo(4));
            rules.Roster[0].Weight = 0;
            rules.Roster[1].Weight = 1;
            Assert.That(WavePlan.Build(3, 42, rules), Is.EqualTo(new[]
                { EnemyKind.Spitter, EnemyKind.Spitter, EnemyKind.Spitter }));
            Assert.That(WavePlan.Build(4, 42, rules), Does.Contain(EnemyKind.Bulwark));
            Assert.That(WavePlan.Build(5, 42, rules), Is.EqualTo(new[] { EnemyKind.CoreWarden }));
        }

        [Test]
        public void ConfiguredPreparationBudgetGrowthAndBossWaveDriveProgression()
        {
            var rules = new WaveRules { BaseBudget = 2, BudgetStep = 2, PreparationSeconds = 0.5, BossWave = 3 };
            // Only the configured first enemy is available before this shortened mission's boss.
            rules.Roster = new[]
            {
                new WaveRosterEntry { Kind = EnemyKind.Skitter, ThreatCost = 2, UnlockWave = 1, Weight = 1 }
            };
            var waves = new WaveProgression(42, 28, 7, rules);
            waves.Start(10);
            waves.Tick(10.499);
            Assert.That(waves.State, Is.EqualTo(RunState.Preparing));
            waves.Tick(10.5);
            EnemyKind kind;
            Assert.That(waves.RemainingToSpawn, Is.EqualTo(1));
            waves.TrySpawn(1, out kind);
            waves.RegisterDeath(1, 11);
            waves.Tick(18);
            Assert.That(waves.RemainingToSpawn, Is.EqualTo(2));
            waves.TrySpawn(2, out kind);
            waves.TrySpawn(3, out kind);
            waves.RegisterDeath(2, 18);
            waves.RegisterDeath(3, 18);
            waves.Tick(25);
            Assert.That(waves.TrySpawn(4, out kind), Is.True);
            Assert.That(kind, Is.EqualTo(EnemyKind.CoreWarden));
            Assert.That(waves.RegisterDeath(4, 25), Is.True);
            Assert.That(waves.State, Is.EqualTo(RunState.Victory));
            Assert.That(waves.ClearedWaves, Is.EqualTo(3));
        }

        private static WaveProgression ReachBoss(out int nextId)
        {
            var waves = new WaveProgression(42);
            waves.Start(0);
            waves.Tick(3);
            nextId = 1;
            double now = 3;
            while (waves.Wave < 10)
            {
                EnemyKind kind;
                while (waves.RemainingToSpawn > 0)
                {
                    int id = nextId++;
                    Assert.That(waves.TrySpawn(id, out kind), Is.True);
                    Assert.That(waves.RegisterDeath(id, now), Is.True);
                }
                if (waves.NeedsUpgrade) Assert.That(waves.CompleteUpgrade(now), Is.True);
                now += 7;
                waves.Tick(now);
            }
            return waves;
        }
    }
}
