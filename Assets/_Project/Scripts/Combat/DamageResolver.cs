using Outpost.Core;
using Outpost.Enemies;
using UnityEngine;
namespace Outpost.Combat
{
    public static class DamageResolver
    {
        public static bool Resolve(Collider target,float amount,bool playerOwned,GameSession session,Vector3 travel)
        {
            if(playerOwned)
            {
                var enemy=target.GetComponentInParent<EnemyController>();
                return enemy!=null&&enemy.TakeDamage(amount,travel);
            }
            if(target.GetComponentInParent<Outpost.Player.PlayerController>()!=null)return session.DamagePlayer(amount);
            return false;
        }
    }
}
