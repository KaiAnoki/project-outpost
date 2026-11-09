
using Outpost.Core;
using Outpost.Input;
using Outpost.Persistence;
using UnityEngine;
namespace Outpost.Combat
{
    public sealed class WeaponController
    {
        private readonly GameSession session;
        private readonly WeaponDefinition[] equipped;
        private readonly WeaponCycle[] cycles;
        private readonly Transform barrel;
        private float recoil;
        private int queuedBurst;
        private double nextBurstShot;
        public int Index { get; private set; }
        public WeaponDefinition CurrentDefinition => equipped[Index];
        public WeaponCycle CurrentCycle => cycles[Index];
        public int ShotsFired { get; private set; }
        public int Switches { get; private set; }
        public int Reloads { get; private set; }

        public WeaponController(GameSession owner)
        {
            session = owner;
            var profile = ProfileStore.Current.Profile;
            equipped = new[] { Find(profile.FirstWeapon), Find(profile.SecondWeapon) };
            cycles = new WeaponCycle[equipped.Length];
            for (var i = 0; i < cycles.Length; i++)
                cycles[i] = new WeaponCycle(equipped[i].Magazine, equipped[i].FireInterval, equipped[i].ReloadSeconds);
            barrel = owner.Player.transform.Find("Aim pointer - no weapon in Phase 0");
            if (barrel != null) barrel.name = "Weapon barrel";
        }
        private WeaponDefinition Find(string id)
        {
            foreach (var item in session.Config.Weapons)
                if (item != null && item.Id == id) return item;
            return session.Config.Weapons[0];
        }

        public void SwitchWeapon()
        {
            queuedBurst = 0;
            Index = (Index + 1) % cycles.Length;
            Switches++;
        }

        private void FireProjectile(WeaponDefinition weapon)
        {
            var aim = session.Player.transform.forward;
            for (var i = 0; i < weapon.Pellets; i++)
            {
                var spread = weapon.Pellets == 1 ? 0 :
                    Mathf.Lerp(-weapon.SpreadDegrees / 2, weapon.SpreadDegrees / 2, (float)i / (weapon.Pellets - 1));
                var direction = Quaternion.Euler(0, spread * session.Upgrades.SpreadMultiplier, 0) * aim;
                session.Projectiles.Fire(session.Player.transform.position + Vector3.up, direction,
                    weapon.ProjectileSpeed, weapon.Damage * session.Upgrades.DamageMultiplier,
                    true, weapon.ProjectileLifetime, weapon.Color);
            }
            recoil = 0.22f;
            ShotsFired++;
            session.Audio.Shot(weapon);
        }

        public void Simulate(PlayerCommand command, float delta, double now)
        {
            foreach (var cycle in cycles)
            {
                cycle.ReloadMultiplier = session.Upgrades.ReloadMultiplier;
                cycle.Tick(now);
            }
            if (command.SwitchWeapon) SwitchWeapon();
            if (command.Reload)
            {
                queuedBurst = 0;
                if (CurrentCycle.BeginReload(now)) Reloads++;
            }
            var definition = CurrentDefinition;
            if (queuedBurst > 0 && now >= nextBurstShot)
            {
                if (CurrentCycle.TryBurstRound(now))
                {
                    FireProjectile(definition);
                    queuedBurst--;
                    nextBurstShot = now + Mathf.Max(0.01f, definition.BurstSpacing);
                }
                else queuedBurst = 0;
            }
            if (queuedBurst == 0 && command.Fire &&
                CurrentCycle.TryFire(now, session.Overdrive.FireRateMultiplier(now)))
            {
                FireProjectile(definition);
                queuedBurst = Mathf.Min(Mathf.Max(1, definition.BurstCount) - 1, CurrentCycle.Ammo);
                nextBurstShot = now + Mathf.Max(0.01f, definition.BurstSpacing);
            }
            recoil = Mathf.MoveTowards(recoil, 0, delta * 2);
            if (barrel != null)
            {
                barrel.localPosition = new Vector3(0, 1, 0.8f - recoil);
                barrel.GetComponent<Renderer>().sharedMaterial =
                    session.Visuals.Material(CurrentDefinition.Color);
            }
        }
    }
}
