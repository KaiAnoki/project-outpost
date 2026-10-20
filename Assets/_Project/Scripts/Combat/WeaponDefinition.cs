using UnityEngine;
namespace Outpost.Combat
{
    [CreateAssetMenu(menuName="Outpost/Weapon Definition")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public float Damage;
        public float FireInterval;
        public int Magazine;
        public float ReloadSeconds;
        public int Pellets=1;
        public float SpreadDegrees;
        public float ProjectileSpeed=42;
        public float ProjectileLifetime=1.5f;
        public Color Color=Color.cyan;
    }
}
