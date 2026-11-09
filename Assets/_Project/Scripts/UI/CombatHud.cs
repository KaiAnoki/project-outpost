using Outpost.Core;
using Outpost.Persistence;
using Outpost.Progression;
using Outpost.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Outpost.UI
{
    public sealed class CombatHud : MonoBehaviour
    {
        private GameSession session;
        private bool confirmExit;
        private bool tutorial;
        public void Initialize(GameSession owner)=>session=owner;
        private static void Bar(Rect rect,float fraction,Color color)
        {
            var saved=GUI.color;GUI.color=new Color(0.04f,0.07f,0.1f);GUI.DrawTexture(rect,Texture2D.whiteTexture);
            GUI.color=color;GUI.DrawTexture(new Rect(rect.x,rect.y,rect.width*Mathf.Clamp01(fraction),rect.height),Texture2D.whiteTexture);GUI.color=saved;
        }
        private void OnGUI()
        {
            if(session.Health==null)return;
            PreviewGui.FontScale = ProfileStore.Current.Profile.Settings.HudScale;
            PreviewGui.Begin();var now=Time.timeAsDouble;var weapon=session.Weapons.CurrentDefinition;var cycle=session.Weapons.CurrentCycle;
            PreviewGui.Panel(new Rect(18,16,1244,93));
            PreviewGui.Text(new Rect(34,25,300,28),"PILOT / "+Mathf.CeilToInt(session.Health.Current)+" HP",21);
            Bar(new Rect(34,62,240,12),session.Health.Current/session.Health.Maximum,new Color(0.15f,0.9f,0.72f));
            PreviewGui.Text(new Rect(310,25,370,30),weapon.DisplayName,24,weapon.Color);
            PreviewGui.Text(new Rect(310,62,370,28),cycle.IsReloading?"RELOADING "+cycle.ReloadRemaining(now).ToString("0.0")+"s":"AMMO "+cycle.Ammo+" / "+cycle.Magazine+"   [R] Reload",18);
            PreviewGui.Text(new Rect(715,25,300,30),"WAVE "+session.Progress.Wave+" / 10",24);
            PreviewGui.Text(new Rect(715,62,300,28),session.Progress.State+" / "+session.Progress.AliveCount+" alive / "+session.Progress.RemainingToSpawn+" incoming",16);
            if(PreviewGui.Button(new Rect(1010,31,53,48),"?")){tutorial=true;session.SetPaused(true);}
            if(PreviewGui.Button(new Rect(1070,31,175,48),"Pause / Esc"))session.SetPaused(true);
            PreviewGui.Panel(new Rect(18,628,1244,76));
            var remaining=session.Player.DodgeRemaining;
            PreviewGui.Text(new Rect(34,640,410,25),"DODGE "+(remaining>0?remaining.ToString("0.0")+"s":"READY")+"   [Space]",20);
            PreviewGui.Text(new Rect(470,638,750,26),session.Overdrive.IsActive(now)?"OVERDRIVE / "+session.Overdrive.Remaining(now).ToString("0.0")+"s":"OVERDRIVE "+session.Overdrive.Charge+" / 100   [E] Activate",21,new Color(1,0.69f,0.22f));
            Bar(new Rect(470,674,455,8),session.Overdrive.IsActive(now)?(float)(session.Overdrive.Remaining(now)/6):session.Overdrive.Charge/100f,new Color(1,0.57f,0.14f));
            PreviewGui.Text(new Rect(34,675,410,20),"WASD move / Mouse aim + fire / Q switch",14);
            foreach(var enemy in session.Enemies.All)
            {
                if(!enemy.Active||enemy.Health.IsDead||enemy.Definition.Kind!=EnemyKind.CoreWarden)continue;
                PreviewGui.Panel(new Rect(310,120,660,65));
                PreviewGui.Text(new Rect(330,126,620,28),"CORE WARDEN / "+Mathf.CeilToInt(enemy.Health.Current)+" HP"+(enemy.GetComponent<Outpost.Enemies.BossController>().Aggressive?" / ENRAGED":""),20,new Color(1,0.4f,0.6f));
                Bar(new Rect(330,163,620,8),enemy.Health.Current/enemy.Health.Maximum,new Color(1,0.2f,0.4f));
            }
            if(session.Progress.State==RunState.Preparing||session.Progress.State==RunState.Intermission)
            {
                PreviewGui.Panel(new Rect(365,295,550,100));
                PreviewGui.Text(new Rect(390,305,500,40),session.Progress.State==RunState.Preparing?"OUTPOST 01 / SURVIVE":"WAVE CLEAR / RECOVER",29,Color.cyan);
                PreviewGui.Text(new Rect(390,350,500,32),session.Progress.State==RunState.Preparing?"First contact in 3 seconds":"Next wave begins after 7 seconds",21);
            }
            if(session.IsTerminal)
            {
                PreviewGui.Panel(new Rect(350,185,580,410));
                var won=session.Progress.State==RunState.Victory;
                PreviewGui.Text(new Rect(395,210,500,65),won?"OUTPOST SECURED":"PILOT DOWN",36,won?Color.cyan:new Color(1,0.4f,0.3f));
                PreviewGui.Text(new Rect(395,277,500,110),
                    "Waves cleared " + session.Progress.ClearedWaves + " / 10  /  Kills " + session.Kills +
                    "\nScore " + (session.Result != null ? session.Result.Score : 0) + "  /  Credits +" + (session.Result != null ? session.Result.Credits : 0) +
                    "  /  XP +" + (session.Result != null ? session.Result.Xp : 0) +
                    "\n" + (session.RewardSaved ? "Local save requested; verify on reload." : "SAVE FAILED: progress not persisted."), 19);
                if(PreviewGui.Button(new Rect(410,390,460,58),won?"Replay mission":"Restart mission"))SceneManager.LoadScene("Arena01");
                if(PreviewGui.Button(new Rect(410,470,460,58),"Return Home"))SceneManager.LoadScene("Home");
            }
            else if(session.IsPaused && tutorial)
            {
                PreviewGui.Panel(new Rect(250,140,780,470));
                PreviewGui.Text(new Rect(288,164,690,47),"FIELD MANUAL",34,Color.cyan);
                PreviewGui.Text(new Rect(288,230,690,280),
                    "WASD move / Mouse aim / Left click fire\nR reload / Q change weapon / Space dodge\nE Overdrive / Escape pause\n\nClear all ten waves. Choose one upgrade after waves 3, 6 and 9.\nDefeat the Core Warden. Progress is browser-local.",21);
                if(PreviewGui.Button(new Rect(430,524,420,54),"CLOSE / RESUME")){tutorial=false;session.SetPaused(false);}
            }
            else if(session.IsPaused)
            {
                PreviewGui.Panel(new Rect(370,170,540,380));
                PreviewGui.Text(new Rect(410,200,470,55),confirmExit?"RETURN HOME?":"PAUSED",35);
                PreviewGui.Text(new Rect(410,270,450,70),confirmExit?"Leave this mission?":"Focus loss pauses safely. Resume when ready.",20);
                if(PreviewGui.Button(new Rect(410,360,460,55),confirmExit?"Keep testing":"Resume")){if(confirmExit)confirmExit=false;else session.SetPaused(false);}
                if(PreviewGui.Button(new Rect(410,435,460,55),confirmExit?"Return Home":"Exit arena")){if(confirmExit)SceneManager.LoadScene("Home");else confirmExit=true;}
            }
            else confirmExit=false;
            if(session.Progress.NeedsUpgrade && !session.IsPaused)
            {
                PreviewGui.Panel(new Rect(230,148,820,454));
                PreviewGui.Text(new Rect(274,176,740,54),"WAVE " + session.Progress.Wave + " CLEARED",32,Color.cyan);
                PreviewGui.Text(new Rect(274,225,740,42),"CHOOSE ONE TEMPORARY UPGRADE",22);
                var offers=RunUpgrades.Choices(session.Config.Seed,session.Progress.Wave);
                for(var i=0;i<offers.Length;i++)
                    if(PreviewGui.Button(new Rect(282,282+i*92,715,70),RunUpgrades.Describe(offers[i])))
                    {
                        session.ChooseUpgrade(i);
                        session.Audio.UiConfirm();
                    }
            }
            PreviewGui.Text(new Rect(20,602,600,18),"PHASE 2 / STYLIZED PROTOTYPE ART",12,new Color(0.65f,0.75f,0.8f));
            GUI.matrix=Matrix4x4.identity;
            PreviewGui.FontScale=1;
        }
    }
}
