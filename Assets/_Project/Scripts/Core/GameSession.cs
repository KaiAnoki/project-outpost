using Outpost.Combat;
using Outpost.Enemies;
using Outpost.Input;
using Outpost.Player;
using Outpost.UI;
using Outpost.Waves;
using UnityEngine;
namespace Outpost.Core
{
    public sealed class GameSession : MonoBehaviour
    {
        private IInputSource input;
        private Camera view;
        public bool IsPaused{get;private set;}
        public bool IsTerminal=>Progress!=null&&(Progress.State==RunState.Victory||Progress.State==RunState.Defeat);
        public PlayerController Player{get;private set;}
        public CombatConfig Config{get;private set;}
        public HealthModel Health{get;private set;}
        public OverdriveState Overdrive{get;private set;}
        public WeaponController Weapons{get;private set;}
        public ProjectilePool Projectiles{get;private set;}
        public EnemyPool Enemies{get;private set;}
        public ArenaNavigation Navigation{get;private set;}
        public CombatVisuals Visuals{get;private set;}
        public CombatAudio Audio{get;private set;}
        public WaveProgression Progress{get;private set;}
        public WaveDirector Waves{get;private set;}
        public HealthPickup Pickup{get;private set;}
        public int Kills{get;private set;}
        public int OverdriveActivations{get;private set;}
        public int DodgedHits{get;private set;}
        private void Start()
        {
            var playerConfig=Resources.Load<PlayerConfig>("PlayerConfig");Config=Resources.Load<CombatConfig>("CombatConfig");
            if(playerConfig==null||Config==null)throw new System.InvalidOperationException("Player or combat config missing. Run Outpost Prepare Foundation.");
            Player=gameObject.AddComponent<ArenaFactory>().Create(playerConfig);Player.gameObject.layer=9;
            view=new GameObject("Arena camera").AddComponent<Camera>();view.tag="MainCamera";view.transform.SetParent(transform);
            view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(0.018f,0.035f,0.06f);
            view.gameObject.AddComponent<AudioListener>();view.gameObject.AddComponent<ArenaCamera>().Initialize(Player.transform,playerConfig);
            Visuals=gameObject.AddComponent<CombatVisuals>();Audio=gameObject.AddComponent<CombatAudio>();
            Health=new HealthModel(playerConfig.MaxHealth);Overdrive=new OverdriveState();
            Progress=new WaveProgression(Config.Seed,Config.EnemyCap,Config.Intermission,Config.WaveRules);Progress.Start(Time.timeAsDouble);
            Navigation=new ArenaNavigation();Projectiles=gameObject.AddComponent<ProjectilePool>();Projectiles.Initialize(this,Visuals);
            Enemies=gameObject.AddComponent<EnemyPool>();Enemies.Initialize(this);
            Weapons=new WeaponController(this);Waves=new WaveDirector(this);Pickup=new HealthPickup(this);
            input=new DesktopInput();gameObject.AddComponent<CombatHud>().Initialize(this);gameObject.AddComponent<CombatTelemetry>().Initialize(this,view);
            SetPaused(!Application.isFocused);
        }
        private void Update()
        {
            var command=input.Read(view,Player.transform.position);
            if(command.Pause&&!IsTerminal)SetPaused(!IsPaused);
            if(IsPaused||IsTerminal)return;
            var delta=Time.deltaTime;var now=Time.timeAsDouble;
            if(command.Overdrive&&Overdrive.TryActivate(now))OverdriveActivations++;
            Player.MovementMultiplier=(float)Overdrive.MovementMultiplier(now);Player.Simulate(command,delta,now);
            Weapons.Simulate(command,delta,now);Waves.Simulate(now);Projectiles.Simulate(delta);
            if(IsTerminal)return;
            Enemies.Simulate(delta,now);Pickup.Simulate(now,delta);
        }
        public bool DamagePlayer(float amount)
        {
            if(IsTerminal||IsPaused)return false;
            if(Player.IsDodging(Time.timeAsDouble)){DodgedHits++;return false;}
            if(!Health.Damage(amount))return false;
            if(Health.IsDead){Progress.Defeat();Finish();}return true;
        }
        public void EnemyDied(EnemyController enemy)
        {
            if(IsTerminal)return;
            Kills++;if(enemy.Definition.Kind!=EnemyKind.CoreWarden)Overdrive.AddKill(enemy.Definition.Kind==EnemyKind.Bulwark);
            Progress.RegisterDeath(enemy.Identity,Time.timeAsDouble);
            if(Config.DropEveryKills>0&&Kills%Config.DropEveryKills==0)Pickup.Place(enemy.transform.position,Time.timeAsDouble);
            if(IsTerminal)Finish();
        }
        private void Finish(){input?.Suspend(true);Projectiles.Clear();Enemies.Clear();Audio.Stop();Time.timeScale=0;}
        public void SetPaused(bool paused)
        {
            if(IsTerminal)return;IsPaused=paused;Time.timeScale=paused?0:1;input?.Suspend(paused);if(paused)Audio?.Stop();
        }
        private void OnApplicationFocus(bool focus){if(!focus)SetPaused(true);}
        private void OnApplicationPause(bool paused){if(paused)SetPaused(true);}
        private void OnDestroy(){input?.Dispose();Time.timeScale=1;}
    }
}
