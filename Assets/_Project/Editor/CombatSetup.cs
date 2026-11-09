using System.IO;
using Outpost.Combat;
using Outpost.Enemies;
using Outpost.Waves;
using UnityEditor;
using UnityEngine;
namespace Outpost.Editor
{
    public static class CombatSetup
    {
        public static void Ensure()
        {
            const string root="Assets/_Project/Config/Resources/";
            Directory.CreateDirectory(root);
            var rifle=Load<WeaponDefinition>(root+"PulseRifle.asset");
            if(string.IsNullOrEmpty(rifle.Id)){rifle.Id="pulse-rifle";rifle.DisplayName="PULSE RIFLE";rifle.Damage=13;rifle.FireInterval=1f/6;rifle.Magazine=30;rifle.ReloadSeconds=1.4f;rifle.Color=Color.cyan;EditorUtility.SetDirty(rifle);}
            var scatter=Load<WeaponDefinition>(root+"ScatterCannon.asset");
            if(string.IsNullOrEmpty(scatter.Id)){scatter.Id="scatter-cannon";scatter.DisplayName="SCATTER CANNON";scatter.Damage=6;scatter.FireInterval=0.9f;scatter.Magazine=6;scatter.ReloadSeconds=1.8f;scatter.Pellets=8;scatter.SpreadDegrees=24;scatter.Color=new Color(1,0.7f,0.2f);EditorUtility.SetDirty(scatter);}

            var carbine=Load<WeaponDefinition>(root+"BurstCarbine.asset");
            if(string.IsNullOrEmpty(carbine.Id))
            {
                carbine.Id="burst-carbine";carbine.DisplayName="BURST CARBINE";
                carbine.Damage=14;carbine.FireInterval=0.75f;carbine.Magazine=24;
                carbine.ReloadSeconds=1.6f;carbine.BurstCount=3;carbine.BurstSpacing=0.08f;
                carbine.UnlockCost=200;carbine.Pellets=1;carbine.Color=new Color(0.66f,0.55f,1);
                EditorUtility.SetDirty(carbine);
            }
            var skitter=Enemy(root,"Skitter",EnemyKind.Skitter,35,3.2f,7,1.4f,0.45f,1,0.42f,new Color(1,0.33f,0.15f));
            var spitter=Enemy(root,"Spitter",EnemyKind.Spitter,55,2.6f,6,9,0.7f,1.5f,0.45f,new Color(0.4f,1,0.2f));
            if(spitter.MinimumRange==0){spitter.MinimumRange=5;EditorUtility.SetDirty(spitter);}
            var bulwark=Enemy(root,"Bulwark",EnemyKind.Bulwark,190,1.8f,17,2.1f,0.9f,2.2f,0.65f,new Color(0.65f,0.3f,1));
            if(bulwark.GuardMultiplier==1){bulwark.GuardMultiplier=0.4f;bulwark.Charge=14;EditorUtility.SetDirty(bulwark);}
            var boss=Enemy(root,"CoreWarden",EnemyKind.CoreWarden,1200,1.3f,18,8,1.05f,1.8f,1.1f,new Color(1,0.2f,0.5f));
            var config=Load<CombatConfig>(root+"CombatConfig.asset");
            if(config.Weapons==null||config.Weapons.Length==0){config.Weapons=new[]{rifle,scatter};config.Enemies=new[]{skitter,spitter,bulwark,boss};EditorUtility.SetDirty(config);}
            if(config.Weapons==null||config.Weapons.Length<3)
            {
                config.Weapons=new[]{rifle,scatter,carbine};
                EditorUtility.SetDirty(config);
            }
            AssetDatabase.SaveAssets();
        }
        private static T Load<T>(string path)where T:ScriptableObject
        {var asset=AssetDatabase.LoadAssetAtPath<T>(path);if(asset!=null)return asset;asset=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(asset,path);return asset;}
        private static EnemyDefinition Enemy(string root,string name,EnemyKind kind,float hp,float speed,float damage,float range,float windup,float cooldown,float radius,Color color)
        {
            var enemy=Load<EnemyDefinition>(root+name+".asset");if(!string.IsNullOrEmpty(enemy.Id))return enemy;
            enemy.Id=name.ToLowerInvariant();enemy.Kind=kind;enemy.Health=hp;enemy.Speed=speed;enemy.Damage=damage;enemy.AttackRange=range;enemy.Windup=windup;enemy.Cooldown=cooldown;enemy.Radius=radius;enemy.Color=color;
            EditorUtility.SetDirty(enemy);return enemy;
        }
    }
}
