using Outpost.Core;
using Outpost.Input;
using UnityEngine;
namespace Outpost.Combat
{
    public sealed class WeaponController
    {
        private readonly GameSession session;
        private readonly WeaponCycle[] cycles;
        private readonly Transform barrel;
        private float recoil;
        public int Index{get;private set;}
        public WeaponDefinition CurrentDefinition=>session.Config.Weapons[Index];
        public WeaponCycle CurrentCycle=>cycles[Index];
        public int ShotsFired{get;private set;}
        public int Switches{get;private set;}
        public int Reloads{get;private set;}
        public WeaponController(GameSession owner)
        {
            session=owner;cycles=new WeaponCycle[owner.Config.Weapons.Length];
            for(var i=0;i<cycles.Length;i++){var d=owner.Config.Weapons[i];cycles[i]=new WeaponCycle(d.Magazine,d.FireInterval,d.ReloadSeconds);}
            barrel=owner.Player.transform.Find("Aim pointer - no weapon in Phase 0");
            if(barrel!=null)barrel.name="Weapon barrel";
        }
        public void SwitchWeapon(){Index=(Index+1)%cycles.Length;Switches++;}
        public void Simulate(PlayerCommand command,float delta,double now)
        {
            foreach(var cycle in cycles)cycle.Tick(now);
            if(command.SwitchWeapon)SwitchWeapon();
            if(command.Reload&&CurrentCycle.BeginReload(now))Reloads++;
            if(command.Fire&&CurrentCycle.TryFire(now,session.Overdrive.FireRateMultiplier(now)))
            {
                var d=CurrentDefinition;var aim=session.Player.transform.forward;
                for(var i=0;i<d.Pellets;i++)
                {
                    var spread=d.Pellets==1?0:Mathf.Lerp(-d.SpreadDegrees/2,d.SpreadDegrees/2,(float)i/(d.Pellets-1));
                    var direction=Quaternion.Euler(0,spread,0)*aim;
                    session.Projectiles.Fire(session.Player.transform.position+Vector3.up,direction,d.ProjectileSpeed,d.Damage,true,d.ProjectileLifetime,d.Color);
                }
                recoil=0.22f;ShotsFired++;session.Audio.Shot(Index);
            }
            recoil=Mathf.MoveTowards(recoil,0,delta*2);
            if(barrel!=null){barrel.localPosition=new Vector3(0,1,0.8f-recoil);barrel.GetComponent<Renderer>().sharedMaterial=session.Visuals.Material(CurrentDefinition.Color);}
        }
    }
}
