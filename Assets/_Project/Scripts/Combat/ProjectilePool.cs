using UnityEngine;
using Outpost.Core;
namespace Outpost.Combat
{
    public sealed class ProjectilePool : MonoBehaviour
    {
        private sealed class Shot { public Transform Visual;public bool Active,PlayerOwned;public Vector3 Direction;public float Speed,Damage,Remaining; }
        private Shot[] shots;
        private readonly Collider[] overlaps=new Collider[16];
        private GameSession session;
        public int ActiveCount {get;private set;}
        public int EnemyActiveCount {get;private set;}
        public int TotalFired {get;private set;}
        public Vector3 FirstActivePosition {get{foreach(var shot in shots)if(shot.Active)return shot.Visual.position;return Vector3.zero;}}
        public void Initialize(GameSession owner,CombatVisuals visuals)
        {
            session=owner;shots=new Shot[owner.Config.ProjectileCap];
            for(var i=0;i<shots.Length;i++)
            {
                var visual=visuals.Shape(PrimitiveType.Sphere,transform,"Pooled projectile",Vector3.zero,Vector3.one*0.19f,Color.cyan);
                visual.SetActive(false);shots[i]=new Shot{Visual=visual.transform};
            }
        }
        public bool Fire(Vector3 origin,Vector3 direction,float speed,float damage,bool playerOwned,float lifetime=2,Color? color=null)
        {
            if(!playerOwned&&EnemyActiveCount>=session.Config.EnemyProjectileCap)return false;
            foreach(var shot in shots)
            {
                if(shot.Active)continue;
                shot.Active=true;shot.PlayerOwned=playerOwned;shot.Direction=direction.normalized;
                shot.Speed=speed;shot.Damage=damage;shot.Remaining=lifetime;
                shot.Visual.position=origin;shot.Visual.gameObject.SetActive(true);
                shot.Visual.GetComponent<Renderer>().sharedMaterial=session.Visuals.Material(color??(playerOwned?Color.cyan:new Color(1,0.25f,0.3f)));
                ActiveCount++;TotalFired++;if(!playerOwned)EnemyActiveCount++;return true;
            }
            return false;
        }
        public void Simulate(float delta)
        {
            if(delta<=0)return;
            foreach(var shot in shots)
            {
                if(!shot.Active)continue;
                var distance=shot.Speed*Mathf.Min(delta,shot.Remaining);
                var mask=shot.PlayerOwned?(1|(1<<10)):(1|(1<<9));
                var count=Physics.OverlapSphereNonAlloc(shot.Visual.position,0.09f,overlaps,mask,QueryTriggerInteraction.Ignore);
                if(count>0)
                {
                    var target=overlaps[0];
                    for(var i=0;i<count;i++)if(overlaps[i].gameObject.layer==0){target=overlaps[i];break;}
                    DamageResolver.Resolve(target,shot.Damage,shot.PlayerOwned,session,shot.Direction);
                    Release(shot);continue;
                }
                if(Physics.SphereCast(shot.Visual.position,0.09f,shot.Direction,out var hit,distance,mask,QueryTriggerInteraction.Ignore))
                {
                    DamageResolver.Resolve(hit.collider,shot.Damage,shot.PlayerOwned,session,shot.Direction);
                    Release(shot);continue;
                }
                shot.Visual.position+=shot.Direction*distance;shot.Remaining-=delta;
                if(shot.Remaining<=0)Release(shot);
            }
        }
        private void Release(Shot shot){if(!shot.Active)return;shot.Active=false;shot.Visual.gameObject.SetActive(false);ActiveCount--;if(!shot.PlayerOwned)EnemyActiveCount--;}
        public void Clear(){foreach(var shot in shots)if(shot.Active)Release(shot);}
    }
}
