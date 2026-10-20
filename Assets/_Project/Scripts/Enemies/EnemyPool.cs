using Outpost.Combat;
using Outpost.Core;
using Outpost.Waves;
using UnityEngine;
namespace Outpost.Enemies
{
    public sealed class EnemyPool : MonoBehaviour
    {
        private EnemyController[] enemies;
        private GameSession session;
        public EnemyController[] All=>enemies;
        public int ActiveCount{get{var count=0;foreach(var enemy in enemies)if(enemy.Active&&!enemy.Health.IsDead)count++;return count;}}
        public void Initialize(GameSession owner)
        {
            session=owner;enemies=new EnemyController[owner.Config.EnemyCap+5];
            for(var i=0;i<enemies.Length;i++){var item=new GameObject("Pooled infestation unit");item.transform.SetParent(transform);var enemy=item.AddComponent<EnemyController>();enemy.Initialize(owner);enemies[i]=enemy;}
        }
        public EnemyController Spawn(EnemyKind kind,Vector3 position,int identity)
        {
            foreach(var enemy in enemies)if(!enemy.Active){enemy.Activate(session.Config.Enemy(kind),position,identity);return enemy;}
            return null;
        }
        public void Simulate(float delta,double now){foreach(var enemy in enemies)if(enemy.Active)enemy.Simulate(delta,now);}
        public void Clear(){foreach(var enemy in enemies)if(enemy.Active)enemy.Deactivate();}
    }
}
