using UnityEngine;
using Outpost.Waves;
namespace Outpost.Enemies
{
    [CreateAssetMenu(menuName="Outpost/Enemy Definition")]
    public sealed class EnemyDefinition : ScriptableObject
    {
        public string Id;
        public EnemyKind Kind;
        public float Health;
        public float Speed;
        public float Damage;
        public float AttackRange;
        public float MinimumRange;
        public float Windup;
        public float Cooldown;
        public float Radius=0.45f;
        public Color Color;
        public float GuardMultiplier=1;
        public int Charge=7;
    }
}
