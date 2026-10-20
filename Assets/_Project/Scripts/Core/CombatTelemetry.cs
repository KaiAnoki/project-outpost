using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Outpost.Enemies;
using UnityEngine;
namespace Outpost.Core
{
    // Read-only observation for repeatable QA. No browser callback can mutate gameplay.
    public sealed class CombatTelemetry : MonoBehaviour
    {
        [Serializable] public sealed class Unit
        {public int id;public string kind,state;public float x,z,sx,sy,hp;}
        [Serializable] public sealed class Snapshot
        {
            public string scene="Arena01",state,weapon;
            public bool paused,reloading,overdriveActive,bossEnraged;
            public int wave,cleared,alive,pending,kills,ammo,shots,switches,reloads,charge,overdrives,dodged,victoryEvents,defeatEvents,projectiles,spawned,bossArcs,bossPulses,bossSummons;
            public float time,health,px,pz,psx,psy,fx,fz,dodge,overdriveSeconds;
            public double meanFrameMs,p95FrameMs,managedBytes;
            public Unit[] enemies;
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void OutpostReport(string json);
#endif
        private GameSession session;private Camera view;private float nextReport;
        private readonly float[] frames=new float[600];private int samples,cursor;
        public void Initialize(GameSession owner,Camera camera){session=owner;view=camera;}
        private void Update()
        {
            if(session.IsPaused||session.IsTerminal)return;
            frames[cursor++%frames.Length]=Time.unscaledDeltaTime*1000;samples=Math.Min(samples+1,frames.Length);
        }
        private void LateUpdate()
        {
            if(Time.unscaledTime<nextReport)return;nextReport=Time.unscaledTime+0.1f;
#if UNITY_WEBGL && !UNITY_EDITOR
            OutpostReport(JsonUtility.ToJson(Capture()));
#endif
        }
        public Snapshot Capture()
        {
            var list=new List<Unit>();
            var arcs=0;var pulses=0;var summons=0;var enraged=false;
            foreach(var enemy in session.Enemies.All)
            {
                if(!enemy.Active||enemy.Health.IsDead)continue;
                var point=view.WorldToScreenPoint(enemy.transform.position);
                if(enemy.Definition.Kind==Outpost.Waves.EnemyKind.CoreWarden)
                {
                    var boss=enemy.GetComponent<BossController>();arcs=boss.Arcs;pulses=boss.Pulses;summons=boss.Summons;enraged=boss.Aggressive;
                }
                list.Add(new Unit{id=enemy.Identity,kind=enemy.Definition.Kind.ToString(),state=enemy.State.ToString(),x=enemy.transform.position.x,z=enemy.transform.position.z,sx=point.x,sy=Screen.height-point.y,hp=enemy.Health.Current});
            }
            var stats=new float[samples];Array.Copy(frames,stats,samples);Array.Sort(stats);double sum=0;foreach(var value in stats)sum+=value;
            var player=session.Player.transform;var screen=view.WorldToScreenPoint(player.position);var now=Time.timeAsDouble;
            return new Snapshot{state=session.Progress.State.ToString(),paused=session.IsPaused,wave=session.Progress.Wave,cleared=session.Progress.ClearedWaves,alive=session.Progress.AliveCount,pending=session.Progress.RemainingToSpawn,kills=session.Kills,
                health=session.Health.Current,weapon=session.Weapons.CurrentDefinition.Id,ammo=session.Weapons.CurrentCycle.Ammo,reloading=session.Weapons.CurrentCycle.IsReloading,
                shots=session.Weapons.ShotsFired,switches=session.Weapons.Switches,reloads=session.Weapons.Reloads,charge=session.Overdrive.Charge,overdrives=session.OverdriveActivations,dodged=session.DodgedHits,
                overdriveActive=session.Overdrive.IsActive(now),overdriveSeconds=(float)session.Overdrive.Remaining(now),time=(float)now,
                px=player.position.x,pz=player.position.z,psx=screen.x,psy=Screen.height-screen.y,fx=player.forward.x,fz=player.forward.z,dodge=session.Player.DodgeRemaining,
                victoryEvents=session.Progress.VictoryEvents,defeatEvents=session.Progress.DefeatEvents,spawned=session.Progress.TotalSpawned,projectiles=session.Projectiles.ActiveCount,
                bossArcs=arcs,bossPulses=pulses,bossSummons=summons,bossEnraged=enraged,
                meanFrameMs=samples>0?sum/samples:0,p95FrameMs=samples>0?stats[(int)((samples-1)*0.95f)]:0,managedBytes=GC.GetTotalMemory(false),enemies=list.ToArray()};
        }
        private void OnDestroy()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            OutpostReport("{\"scene\":\"Home\"}");
#endif
        }
    }
}
