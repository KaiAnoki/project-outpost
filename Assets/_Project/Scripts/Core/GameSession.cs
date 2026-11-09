using Outpost.Combat;
using Outpost.Enemies;
using Outpost.Input;
using Outpost.Persistence;
using Outpost.Progression;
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
        public int BasicKills{get;private set;}
        public int HeavyKills{get;private set;}
        public RunUpgrades Upgrades{get;private set;}
        public MissionResult Result{get;private set;}
        public bool RewardSaved{get;private set;}
        public string RunId{get;private set;}
        private bool upgradeFrozen;
        private Material pilotMaterial;
        public int OverdriveActivations{get;private set;}
        public int DodgedHits{get;private set;}
        private void Start()
        {
            var playerConfig=Resources.Load<PlayerConfig>("PlayerConfig");Config=Resources.Load<CombatConfig>("CombatConfig");
            if(playerConfig==null||Config==null)throw new System.InvalidOperationException("Player or combat config missing. Run Outpost Prepare Foundation.");
            RunId=System.Guid.NewGuid().ToString("N");
            Upgrades=new RunUpgrades();
            var profile=ProfileStore.Current.Profile;
            Player=gameObject.AddComponent<ArenaFactory>().Create(playerConfig);Player.gameObject.layer=9;
            var character=Player.transform.Find("Placeholder pilot body");
            if(character!=null)
            {
                var renderer=character.GetComponent<Renderer>();
                pilotMaterial=new Material(renderer.sharedMaterial) { color =
                    profile.PilotColor=="orange"?new Color(1f,0.4f,0.18f):
                    profile.PilotColor=="violet"?new Color(0.7f,0.4f,1f):new Color(0.15f,0.86f,0.95f) };
                renderer.sharedMaterial=pilotMaterial;
            }
            Player.AimSensitivity=profile.Settings.AimSensitivity;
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
            if(Progress.State==RunState.UpgradeSelection)
            {
                if(!upgradeFrozen){upgradeFrozen=true;Time.timeScale=0;input.Suspend(true);}
                return;
            }
            var delta=Time.deltaTime;var now=Time.timeAsDouble;
            if(command.Overdrive&&Overdrive.TryActivate(now))OverdriveActivations++;
            Player.MovementMultiplier=(float)Overdrive.MovementMultiplier(now)*Upgrades.MovementMultiplier;Player.Simulate(command,delta,now);
            Weapons.Simulate(command,delta,now);Waves.Simulate(now);Projectiles.Simulate(delta);
            if(IsTerminal)return;
            Enemies.Simulate(delta,now);Pickup.Simulate(now,delta);
        }
        public bool DamagePlayer(float amount)
        {
            if(IsTerminal||IsPaused)return false;
            if(Player.IsDodging(Time.timeAsDouble)){DodgedHits++;return false;}
            if(!Health.Damage(amount))return false;
            view.GetComponent<ArenaCamera>()?.HitShake(Mathf.Min(0.3f,amount*0.012f));
            if(Health.IsDead){Progress.Defeat();Finish();}return true;
        }
        public void EnemyDied(EnemyController enemy)
        {
            if(IsTerminal)return;
            Kills++;
            if(enemy.Definition.Kind==EnemyKind.Bulwark)HeavyKills++;
            else if(enemy.Definition.Kind!=EnemyKind.CoreWarden)BasicKills++;
            if(enemy.Definition.Kind!=EnemyKind.CoreWarden)
                Overdrive.AddKill(enemy.Definition.Kind==EnemyKind.Bulwark,Upgrades.ChargeMultiplier);
            Progress.RegisterDeath(enemy.Identity,Time.timeAsDouble);
            if(Config.DropEveryKills>0&&Kills%Config.DropEveryKills==0)Pickup.Place(enemy.transform.position,Time.timeAsDouble);
            if(IsTerminal)Finish();
        }
        public bool ChooseUpgrade(int choice)
        {
            if(Progress==null||!Progress.NeedsUpgrade||IsPaused||IsTerminal)return false;
            var offers=RunUpgrades.Choices(Config.Seed,Progress.Wave);
            if(choice<0||choice>=offers.Length)return false;
            Upgrades.Apply(offers[choice],Health);
            if(!Progress.CompleteUpgrade(Time.timeAsDouble))return false;
            upgradeFrozen=false;Time.timeScale=1;
            input?.Suspend(false);
            return true;
        }
        private void Finish()
        {
            input?.Suspend(true);
            Projectiles.Clear();Enemies.Clear();Audio.Stop();Time.timeScale=0;
            Result=RewardService.Calculate(RunId,BasicKills,HeavyKills,Progress.ClearedWaves,
                Progress.State==RunState.Victory);
            RewardSaved=ProfileStore.Current.Award(Result);
        }
        public void SetPaused(bool paused)
        {
            if(IsTerminal)return;
            IsPaused=paused;
            Time.timeScale=paused||upgradeFrozen?0:1;
            input?.Suspend(paused||upgradeFrozen);
            if(paused)Audio?.Stop();
        }
        private void OnApplicationFocus(bool focus){if(!focus)SetPaused(true);}
        private void OnApplicationPause(bool paused){if(paused)SetPaused(true);}
        private void OnDestroy(){input?.Dispose();if(pilotMaterial!=null)Destroy(pilotMaterial);Time.timeScale=1;}
    }
}
