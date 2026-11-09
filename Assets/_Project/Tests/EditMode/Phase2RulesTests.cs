using System;
using System.Collections.Generic;
using NUnit.Framework;
using Outpost.Combat;
using Outpost.Persistence;
using Outpost.Progression;
using Outpost.Waves;

namespace Outpost.Tests
{
    public sealed class Phase2RulesTests
    {
        private sealed class MemoryBackend : ISaveBackend
        {
            public string Primary, Backup;
            public bool FailWrite;
            public bool TryRead(bool backup, out string text)
            {
                text = backup ? Backup : Primary;
                return text != null;
            }
            public bool TryWrite(string text)
            {
                if (FailWrite) return false;
                Backup = Primary;
                Primary = text;
                return true;
            }
        }

        [Test] public void NewProfileHasValidUniqueWeaponSlotsAndSafeSettings()
        {
            var profile = PlayerProfile.New();
            Assert.That(profile.Validate(), Is.True);
            Assert.That(profile.UnlockedWeapons, Is.EquivalentTo(new[] { "pulse-rifle", "scatter-cannon" }));
            Assert.That(profile.FirstWeapon, Is.Not.EqualTo(profile.SecondWeapon));
            Assert.That(PlayerProfile.Copy(profile).Validate(), Is.True);
        }

        [Test] public void MissionRewardsUseExactBlueprintFormulas()
        {
            var result = RewardService.Calculate("run-one", 12, 3, 5, false);
            Assert.That(result.Score, Is.EqualTo(10 * 12 + 25 * 3 + 100 * 5));
            Assert.That(result.Credits, Is.EqualTo(50));
            Assert.That(result.Xp, Is.GreaterThan(0));
            var boss = RewardService.Calculate("run-two", 20, 5, 10, true);
            Assert.That(boss.Score, Is.EqualTo(10 * 20 + 25 * 5 + 1000 + 500));
            Assert.That(boss.Credits, Is.EqualTo(150));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                RewardService.Calculate("wrong", 1, 0, 5, true));
        }

        [Test] public void RunReceiptPaysOnceEvenAcrossReloadAndReopenedResults()
        {
            var backend = new MemoryBackend();
            var store = new SaveService(backend);
            var payout = RewardService.Calculate("same-run", 9, 2, 3, false);
            Assert.That(store.Award(payout), Is.True);
            Assert.That(store.Award(payout), Is.False);
            var after = new SaveService(backend);
            Assert.That(after.BrowserDurabilityVerifiedByReload, Is.True);
            Assert.That(after.Profile.Credits, Is.EqualTo(payout.Credits));
            Assert.That(after.Profile.Receipts.Count, Is.EqualTo(1));
            Assert.That(after.Award(payout), Is.False);
            Assert.That(after.Award(RewardService.Calculate("replay-run", 0, 0, 1, false)), Is.True);
            Assert.That(after.Profile.Receipts.Count, Is.EqualTo(2));
        }

        [Test] public void FailedWriteDoesNotMutateProfileOrConsumeCredits()
        {
            var backend = new MemoryBackend();
            var store = new SaveService(backend);
            backend.FailWrite = true;
            Assert.That(store.Award(RewardService.Calculate("run", 1, 0, 1, false)), Is.False);
            Assert.That(store.Profile.Xp, Is.Zero);
            Assert.That(store.Profile.Credits, Is.Zero);
            Assert.That(store.Profile.Receipts.Count, Is.Zero);
        }

        [Test] public void PurchaseAndTwoSlotEquipRequireOwnershipAndBalance()
        {
            var store = new SaveService(new MemoryBackend());
            Assert.That(store.Purchase("burst-carbine", 200), Is.False);
            var payout = RewardService.Calculate("big-run", 0, 0, 10, true);
            Assert.That(store.Award(payout), Is.True);
            Assert.That(store.Purchase("burst-carbine", 200), Is.False);
            Assert.That(store.Award(RewardService.Calculate("second-run", 0, 0, 10, true)), Is.True);
            Assert.That(store.Purchase("burst-carbine", 200), Is.True);
            Assert.That(store.Purchase("burst-carbine", 200), Is.False);
            Assert.That(store.Equip(0, "burst-carbine"), Is.True);
            Assert.That(store.Equip(1, "burst-carbine"), Is.False);
            Assert.That(store.Profile.Credits, Is.EqualTo(100));
            Assert.That(store.Profile.FirstWeapon, Is.EqualTo("burst-carbine"));
        }

        [Test] public void CorruptPrimaryCanRecoverFromBackup()
        {
            var backend = new MemoryBackend();
            var store = new SaveService(backend);
            Assert.That(store.Award(RewardService.Calculate("run", 1, 0, 1, false)), Is.True);
            backend.Backup = backend.Primary;
            backend.Primary = "{ not valid JSON";
            var recovered = new SaveService(backend);
            Assert.That(recovered.Profile.Credits, Is.EqualTo(10));
            Assert.That(recovered.BrowserDurabilityVerifiedByReload, Is.False);
        }

        [Test] public void SeededOffersAreStableDistinctAndOnlyAtUpgradeWaves()
        {
            var first = RunUpgrades.Choices(1701, 3);
            Assert.That(first, Is.EqualTo(RunUpgrades.Choices(1701, 3)));
            Assert.That(new HashSet<UpgradeKind>(first).Count, Is.EqualTo(3));
            Assert.That(RunUpgrades.Choices(1701, 2), Is.Empty);
            Assert.That(RunUpgrades.Choices(1701, 6).Length, Is.EqualTo(3));
            Assert.That(RunUpgrades.Choices(1701, 9).Length, Is.EqualTo(3));
        }

        [Test] public void UpgradeModifiersStackAndDoNotLeakAcrossRuns()
        {
            var state = new RunUpgrades();
            var hp = new HealthModel(100);
            hp.Damage(40);
            state.Apply(UpgradeKind.ReinforcedSuit, hp);
            Assert.That(hp.Maximum, Is.EqualTo(120));
            Assert.That(hp.Current, Is.EqualTo(80));
            state.Apply(UpgradeKind.HotBarrel, hp);
            state.Apply(UpgradeKind.HotBarrel, hp);
            Assert.That(state.DamageMultiplier, Is.EqualTo(1.12f * 1.12f).Within(0.0001f));
            Assert.That(new RunUpgrades().DamageMultiplier, Is.EqualTo(1));
        }

        [Test] public void WaveThreeChoiceStopsTransitionUntilAcknowledged()
        {
            var wave = new WaveProgression(1);
            wave.Start(0);
            wave.Tick(3);
            int id = 0;
            double now = 3;
            for (int waveNumber = 1; waveNumber <= 3; waveNumber++)
            {
                EnemyKind kind;
                while (wave.RemainingToSpawn > 0)
                {
                    Assert.That(wave.TrySpawn(++id, out kind), Is.True);
                    Assert.That(wave.RegisterDeath(id, now), Is.True);
                }
                if (waveNumber != 3)
                {
                    now += 7;
                    wave.Tick(now);
                }
            }
            Assert.That(wave.State, Is.EqualTo(RunState.UpgradeSelection));
            wave.Tick(now + 100);
            Assert.That(wave.Wave, Is.EqualTo(3));
            Assert.That(wave.CompleteUpgrade(now + 100), Is.True);
            Assert.That(wave.CompleteUpgrade(now + 100), Is.False);
            wave.Tick(now + 106.999);
            Assert.That(wave.Wave, Is.EqualTo(3));
            wave.Tick(now + 107);
            Assert.That(wave.Wave, Is.EqualTo(4));
        }

        [Test] public void BurstRoundsRespectAmmoAndReload()
        {
            var weapon = new WeaponCycle(3, 0.75, 1.6);
            Assert.That(weapon.TryFire(0), Is.True);
            Assert.That(weapon.TryBurstRound(0.08), Is.True);
            Assert.That(weapon.TryBurstRound(0.16), Is.True);
            Assert.That(weapon.TryBurstRound(0.24), Is.False);
            Assert.That(weapon.IsReloading, Is.True);
            weapon.Tick(1.759);
            Assert.That(weapon.IsReloading, Is.True);
            weapon.Tick(1.76);
            Assert.That(weapon.Ammo, Is.EqualTo(3));
        }
    }
}

