using System.Collections.Generic;
using Outpost.Combat;
using Outpost.Core;
using Outpost.Waves;
using UnityEngine;
namespace Outpost.Enemies
{
    public enum EnemyState {Spawn,Approach,AttackWindup,Attack,Recover,Dead}
    public sealed class EnemyController : MonoBehaviour
    {
        private GameSession session;
        private CharacterController collision;
        private Transform model;
        private Renderer body;
        private List<Vector3> route=new List<Vector3>();
        private int waypoint;
        private double nextPath,stateUntil;
        private Vector3 attackAim;
        private float deathRemaining;
        private BossController boss;
        public int Identity{get;private set;}
        public EnemyDefinition Definition{get;private set;}
        public HealthModel Health{get;private set;}
        public EnemyState State{get;private set;}
        public bool Active{get;private set;}
        public void Initialize(GameSession owner)
        {
            session=owner;gameObject.layer=10;
            collision=gameObject.AddComponent<CharacterController>();collision.center=Vector3.up;collision.height=2;collision.radius=0.45f;collision.stepOffset=0.15f;
            model=owner.Visuals.Shape(PrimitiveType.Capsule,transform,"Original enemy shell",Vector3.up,new Vector3(0.85f,1,0.85f),Color.red).transform;
            body=model.GetComponent<Renderer>();
            owner.Visuals.Shape(PrimitiveType.Cube,model,"Machine-organic crest",new Vector3(0,0.3f,0.5f),new Vector3(0.9f,0.25f,0.25f),new Color(1,0.5f,0.12f));
            boss=gameObject.AddComponent<BossController>();boss.Initialize(owner,this);
            gameObject.SetActive(false);
        }
        public void Activate(EnemyDefinition definition,Vector3 position,int id)
        {
            Definition=definition;Identity=id;Health=new HealthModel(definition.Health);State=EnemyState.Spawn;
            Active=true;deathRemaining=0;nextPath=0;route.Clear();waypoint=0;
            collision.enabled=false;transform.position=position;transform.rotation=Quaternion.identity;
            collision.radius=definition.Radius;collision.height=definition.Kind==EnemyKind.CoreWarden?3:2;collision.center=Vector3.up*(collision.height/2);
            var scale=definition.Kind==EnemyKind.CoreWarden?2.6f:definition.Kind==EnemyKind.Bulwark?1.3f:1;
            model.localScale=new Vector3(0.85f,1,0.85f)*scale;model.localPosition=Vector3.up*(definition.Kind==EnemyKind.CoreWarden?1.5f:1);
            body.sharedMaterial=session.Visuals.Material(definition.Color);gameObject.SetActive(true);collision.enabled=true;
            stateUntil=Time.timeAsDouble+0.25;boss.ResetAttack();Physics.SyncTransforms();
        }
        public void Simulate(float delta,double now)
        {
            if(!Active)return;
            if(State==EnemyState.Dead)
            {
                deathRemaining-=delta;model.localScale*=Mathf.Max(0,1-delta*8);
                if(deathRemaining<=0)Deactivate();return;
            }
            if(Definition.Kind==EnemyKind.CoreWarden){boss.Simulate(delta,now);return;}
            var offset=session.Player.transform.position-transform.position;offset.y=0;var distance=offset.magnitude;
            if(State==EnemyState.Spawn){if(now<stateUntil)return;State=EnemyState.Approach;}
            if(State==EnemyState.Recover){if(now<stateUntil)return;State=EnemyState.Approach;}
            if(State==EnemyState.AttackWindup)
            {
                if(now<stateUntil)return;State=EnemyState.Attack;
                if(Definition.Kind==EnemyKind.Spitter)
                    session.Projectiles.Fire(transform.position+Vector3.up+attackAim*0.8f,attackAim,13,Definition.Damage,false,3);
                else if(distance<=Definition.AttackRange+0.5f&&Vector3.Dot(attackAim,offset.normalized)>0.45f)session.DamagePlayer(Definition.Damage);
                State=EnemyState.Recover;stateUntil=now+Definition.Cooldown;
                body.sharedMaterial=session.Visuals.Material(Definition.Color);return;
            }
            if(State!=EnemyState.Approach)return;
            if(distance>0.01f)transform.rotation=Quaternion.LookRotation(offset);
            var clear=!Physics.Raycast(transform.position+Vector3.up,offset.normalized,distance,1,QueryTriggerInteraction.Ignore);
            if(distance<Definition.MinimumRange)
            {
                MoveToward(transform.position-offset.normalized*3,Definition.Speed,delta,now);return;
            }
            if(distance<=Definition.AttackRange&&clear)
            {
                State=EnemyState.AttackWindup;attackAim=offset.normalized;stateUntil=now+Definition.Windup;
                body.sharedMaterial=session.Visuals.Material(new Color(1,0.85f,0.35f));return;
            }
            MoveToward(session.Player.transform.position,Definition.Speed,delta,now);
        }
        public void MoveToward(Vector3 target,float speed,float delta,double now)
        {
            var offset=target-transform.position;offset.y=0;
            if(offset.sqrMagnitude<0.4f)return;
            var blocked=Physics.SphereCast(transform.position+Vector3.up,Definition.Radius+0.08f,offset.normalized,out _,offset.magnitude,1,QueryTriggerInteraction.Ignore);
            var direction=offset.normalized;
            if(blocked)
            {
                if(now>=nextPath){route=session.Navigation.FindPath(transform.position,target);waypoint=0;nextPath=now+0.6;}
                while(waypoint<route.Count&&(route[waypoint]-transform.position).sqrMagnitude<0.3f)waypoint++;
                if(waypoint>=route.Count)return;
                direction=(route[waypoint]-transform.position).normalized;
            }
            collision.Move(direction*speed*delta+Vector3.down*delta*2);
        }
        public bool TakeDamage(float amount,Vector3 travel=default)
        {
            if(!Active||Health.IsDead)return false;
            if(Definition.Kind==EnemyKind.Bulwark&&State==EnemyState.Approach&&Vector3.Dot(transform.forward,-travel)>0.4f)amount*=Definition.GuardMultiplier;
            if(!Health.Damage(amount))return false;
            if(Health.IsDead)
            {
                State=EnemyState.Dead;collision.enabled=false;deathRemaining=0.25f;boss.Cancel();
                session.EnemyDied(this);
            }
            return true;
        }
        public void SetState(EnemyState state)=>State=state;
        public void Deactivate(){Active=false;collision.enabled=false;boss.Cancel();gameObject.SetActive(false);}
    }
}
