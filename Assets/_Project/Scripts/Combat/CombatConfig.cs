using UnityEngine;
using Outpost.Enemies;
using Outpost.Waves;
namespace Outpost.Combat
{
    [CreateAssetMenu(menuName="Outpost/Combat Config")]
    public sealed class CombatConfig : ScriptableObject
    {
        public WeaponDefinition[] Weapons;
        public EnemyDefinition[] Enemies;
        public WaveRules WaveRules = new WaveRules();
        public int Seed=1701;
        public int EnemyCap=28;
        public int ProjectileCap=192;
        public int EnemyProjectileCap=64;
        public float SpawnInterval=0.55f;
        public float SpawnWarning=0.8f;
        public float Intermission=7;
        public float SpawnDistance=8;
        public float PickupHeal=25;
        public float PickupLifetime=15;
        public int RecoveryWave=5;
        public int DropEveryKills=8;
        public float BossPhaseThreshold=0.4f;
        public float BossPhaseRate=1.4f;
        public float BossArcRange=8;
        public float BossArcAngle=80;
        public float BossPulseSpeed=7;
        public float BossPulseRadius=22;
        public float BossPulseGap=65;
        public int BossSummons=3;
        public EnemyDefinition Enemy(EnemyKind kind) => System.Array.Find(Enemies,item=>item.Kind==kind);
    }
}
