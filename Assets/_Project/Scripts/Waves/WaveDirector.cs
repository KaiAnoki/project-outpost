using Outpost.Combat;
using Outpost.Core;
using UnityEngine;
namespace Outpost.Waves
{
    public sealed class WaveDirector
    {
        private readonly GameSession session;
        private readonly Transform warning;
        private readonly System.Random random;
        private int nextIdentity=1,summons,recoveryWave;
        private bool pending,pendingSummon;
        private double spawnAt,nextSpawn;
        private Vector3 location;
        public WaveDirector(GameSession owner)
        {
            session=owner;random=new System.Random(owner.Config.Seed);
            warning=owner.Visuals.Shape(PrimitiveType.Cylinder,owner.transform,"Incoming spawn warning",Vector3.zero,new Vector3(2,0.025f,2),new Color(1,0.2f,0.4f)).transform;
            warning.gameObject.SetActive(false);
        }
        public void Simulate(double now)
        {
            session.Progress.Tick(now);
            if(session.Progress.Wave==session.Config.RecoveryWave&&recoveryWave!=session.Config.RecoveryWave)
            {recoveryWave=session.Config.RecoveryWave;session.Pickup.Place(session.Player.transform.position+Vector3.left*1.5f,now);}
            if(session.IsTerminal){warning.gameObject.SetActive(false);return;}
            var progress=session.Progress;
            if(pending)
            {
                if(now<spawnAt)return;
                if(!Valid(location,1.15f)) {pending=false;warning.gameObject.SetActive(false);nextSpawn=now+0.1;return;}
                EnemyKind kind=EnemyKind.Skitter;
                var id=nextIdentity++;
                var accepted=pendingSummon?progress.TryRegisterSummon(id):progress.TrySpawn(id,out kind);
                if(accepted)
                {
                    var enemy=session.Enemies.Spawn(kind,location,id);
                    if(enemy==null)throw new System.InvalidOperationException("Enemy pool exhausted before configured cap.");
                    if(pendingSummon)summons--;
                }
                pending=false;warning.gameObject.SetActive(false);nextSpawn=now+session.Config.SpawnInterval;return;
            }
            if(now<nextSpawn||progress.AliveCount>=session.Config.EnemyCap)return;
            if(progress.State!=RunState.Spawning&&!(progress.State==RunState.Fighting&&summons>0&&progress.IsBossAlive))return;
            if(!FindLocation(out location))return;
            pending=true;pendingSummon=progress.State==RunState.Fighting;spawnAt=now+session.Config.SpawnWarning;
            warning.position=location+Vector3.up*0.04f;warning.gameObject.SetActive(true);
        }
        public void Summon(int count){summons=Mathf.Min(session.Config.BossSummons,summons+count);}
        private bool FindLocation(out Vector3 point)
        {
            for(var attempt=0;attempt<32;attempt++)
            {
                var along=(float)(random.NextDouble()*28-14);var side=random.Next(4);
                point=side==0?new Vector3(along,0,15):side==1?new Vector3(along,0,-15):side==2?new Vector3(15,0,along):new Vector3(-15,0,along);
                if(Valid(point,1.15f))return true;
            }
            point=default;return false;
        }
        public bool Valid(Vector3 point,float radius)=>Vector3.Distance(point,session.Player.transform.position)>=session.Config.SpawnDistance&&
            !Physics.CheckCapsule(point+Vector3.up*(radius+0.05f),point+Vector3.up*1.9f,radius,1|(1<<9)|(1<<10),QueryTriggerInteraction.Ignore);
    }
}
