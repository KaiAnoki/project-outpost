using Outpost.Core;
using UnityEngine;
namespace Outpost.Enemies
{
    public sealed class BossController : MonoBehaviour
    {
        private GameSession session;
        private EnemyController enemy;
        private AttackIndicator indicator;
        private int attack;
        private double until;
        private Vector3 origin,aim;
        private bool ringActive,ringHit;
        private float radius;
        public bool Aggressive=>enemy.Health.Current/enemy.Health.Maximum<session.Config.BossPhaseThreshold;
        public int Arcs{get;private set;}
        public int Pulses{get;private set;}
        public int Summons{get;private set;}
        public void Initialize(GameSession owner,EnemyController unit)
        {
            session=owner;enemy=unit;var item=new GameObject("Warden attack warning");item.transform.SetParent(transform,false);
            indicator=item.AddComponent<AttackIndicator>();indicator.Initialize(owner);
        }
        public void ResetAttack(){attack=0;until=Time.timeAsDouble+1.5;ringActive=false;ringHit=false;Arcs=0;Pulses=0;Summons=0;indicator.Hide();}
        public void Cancel(){ringActive=false;if(indicator!=null)indicator.Hide();}
        public void Simulate(float delta,double now)
        {
            var offset=session.Player.transform.position-transform.position;offset.y=0;
            if(ringActive)
            {
                radius+=session.Config.BossPulseSpeed*delta;
                indicator.Draw(origin,180,360-session.Config.BossPulseGap,Mathf.Max(0,radius-0.35f),radius+0.35f);
                var player=session.Player.transform.position-origin;player.y=0;
                var inGap=Vector3.Angle(Vector3.forward,player)<session.Config.BossPulseGap/2;
                if(!ringHit&&!inGap&&Mathf.Abs(player.magnitude-radius)<0.65f){session.DamagePlayer(enemy.Definition.Damage);ringHit=true;}
                if(radius>=session.Config.BossPulseRadius){ringActive=false;indicator.Hide();}
            }
            if(enemy.State==EnemyState.AttackWindup)
            {
                if(now<until)return;
                if(attack%3==0)
                {
                    if(offset.magnitude<session.Config.BossArcRange+0.4f&&Vector3.Angle(aim,offset)<session.Config.BossArcAngle/2)session.DamagePlayer(enemy.Definition.Damage);
                    Arcs++;indicator.Hide();
                }
                else if(attack%3==1){ringActive=true;ringHit=false;radius=0;Pulses++;}
                else {session.Waves.Summon(session.Config.BossSummons);Summons++;indicator.Hide();}
                attack++;enemy.SetState(EnemyState.Recover);until=now+enemy.Definition.Cooldown/(Aggressive?session.Config.BossPhaseRate:1);return;
            }
            if(now<until)return;
            if(ringActive)return;
            if(offset.magnitude>10){enemy.SetState(EnemyState.Approach);enemy.MoveToward(session.Player.transform.position,enemy.Definition.Speed,delta,now);return;}
            origin=transform.position;aim=offset.normalized;transform.rotation=Quaternion.LookRotation(aim);
            enemy.SetState(EnemyState.AttackWindup);until=now+enemy.Definition.Windup/(Aggressive?session.Config.BossPhaseRate:1);
            if(attack%3==0)indicator.Draw(origin,transform.eulerAngles.y,session.Config.BossArcAngle,0.8f,session.Config.BossArcRange);
            else if(attack%3==1)indicator.Draw(origin,180,360-session.Config.BossPulseGap,0.5f,1.2f);
            else indicator.Draw(origin,0,360,2.2f,2.5f);
        }
    }
}
