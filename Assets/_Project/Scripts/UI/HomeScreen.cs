
using Outpost.Combat;
using Outpost.Persistence;
using Outpost.Progression;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Outpost.UI
{
    public sealed class HomeScreen : MonoBehaviour
    {
        private enum ScreenPage { Home, Loadout, Settings, Tutorial }
        private ScreenPage page;
        private CombatConfig catalog;
        private string notice;
        private void Start()
        {
            catalog = Resources.Load<CombatConfig>("CombatConfig");
            var camera = new GameObject("Home camera").AddComponent<Camera>();
            camera.transform.SetParent(transform);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.018f, 0.035f, 0.06f);
        }

        private void OnGUI()
        {
            PreviewGui.FontScale = ProfileStore.Current.Profile.Settings.HudScale;
            PreviewGui.Begin();
            PreviewGui.Panel(new Rect(80, 78, 1120, 596));
            PreviewGui.Text(new Rect(118, 100, 1040, 32), "FRONTIER RESEARCH NETWORK / OUTPOST 01", 16, Color.cyan);
            switch (page)
            {
                case ScreenPage.Home: Home(); break;
                case ScreenPage.Loadout: Loadout(); break;
                case ScreenPage.Settings: Settings(); break;
                case ScreenPage.Tutorial: Tutorial(); break;
            }
            if (!string.IsNullOrEmpty(notice))
                PreviewGui.Text(new Rect(125, 626, 1000, 34), notice, 15, new Color(1, 0.8f, 0.32f));
            GUI.matrix = Matrix4x4.identity;
            PreviewGui.FontScale = 1;
        }

        private void Home()
        {
            var profile = ProfileStore.Current.Profile;
            PreviewGui.Text(new Rect(118, 155, 1020, 74), "PROJECT OUTPOST", 50);
            PreviewGui.Text(new Rect(120, 240, 1020, 85),
                "RECLAIM THE REACTOR\nTen escalating waves. Three enemies. One Core Warden.", 23);
            PreviewGui.Text(new Rect(710, 366, 435, 70),
                "LEVEL " + profile.Level + "  /  " + profile.Xp + " XP\nCREDITS " + profile.Credits + "  /  VICTORIES " + profile.Victories, 19, Color.cyan);
            if (PreviewGui.Button(new Rect(125, 360, 475, 58), "START MISSION"))
                SceneManager.LoadScene("Arena01");
            if (PreviewGui.Button(new Rect(125, 432, 475, 54), "LOADOUT / CUSTOMIZE")) { notice = null; page = ScreenPage.Loadout; }
            if (PreviewGui.Button(new Rect(125, 500, 225, 53), "SETTINGS")) { notice = null; page = ScreenPage.Settings; }
            if (PreviewGui.Button(new Rect(375, 500, 225, 53), "HOW TO PLAY")) { notice = null; page = ScreenPage.Tutorial; }
            PreviewGui.Text(new Rect(710, 484, 430, 90),
                "LOCAL FIRST / NO LOGIN\nProgress is saved in this browser profile. Private/incognito storage may not persist.", 16);
        }

        private void Loadout()
        {
            var saves = ProfileStore.Current;
            var profile = saves.Profile;
            PreviewGui.Text(new Rect(120, 150, 1000, 50), "PILOT LOADOUT", 37);
            PreviewGui.Text(new Rect(120, 196, 1000, 34),
                "CREDITS " + profile.Credits + "     SLOT 1: " + profile.FirstWeapon + "     SLOT 2: " + profile.SecondWeapon, 18, Color.cyan);
            if (catalog != null && catalog.Weapons != null)
            {
                for (var i = 0; i < catalog.Weapons.Length; i++)
                {
                    var weapon = catalog.Weapons[i];
                    if (weapon == null) continue;
                    var y = 238 + i * 91;
                    bool owned = profile.UnlockedWeapons.Contains(weapon.Id);
                    PreviewGui.Panel(new Rect(118, y - 5, 1040, 82));
                    PreviewGui.Text(new Rect(137, y + 4, 390, 35), weapon.DisplayName, 22, weapon.Color);
                    PreviewGui.Text(new Rect(137, y + 40, 430, 27),
                        weapon.Damage + " DMG / " + weapon.Magazine + " AMMO / " + weapon.ReloadSeconds.ToString("0.0") + "s RELOAD", 15);
                    if (!owned)
                    {
                        if (PreviewGui.Button(new Rect(798, y + 7, 333, 53), "UNLOCK / " + weapon.UnlockCost + " CREDITS"))
                            notice = saves.Purchase(weapon.Id, weapon.UnlockCost) ? "Weapon unlock write accepted; verify persistence after reload." : "Unlock failed: check credits or storage.";
                    }
                    else
                    {
                        if (PreviewGui.Button(new Rect(590, y + 7, 260, 53),
                                profile.FirstWeapon == weapon.Id ? "SLOT 1 / EQUIPPED" : "EQUIP SLOT 1"))
                            notice = saves.Equip(0, weapon.Id) ? "Slot 1 write accepted." : "Cannot equip the same weapon in both slots.";
                        if (PreviewGui.Button(new Rect(865, y + 7, 260, 53),
                                profile.SecondWeapon == weapon.Id ? "SLOT 2 / EQUIPPED" : "EQUIP SLOT 2"))
                            notice = saves.Equip(1, weapon.Id) ? "Slot 2 write accepted." : "Cannot equip the same weapon in both slots.";
                    }
                }
            }
            PreviewGui.Text(new Rect(120, 532, 405, 34), "PILOT COLOR / " + profile.PilotColor.ToUpperInvariant(), 19);
            if (PreviewGui.Button(new Rect(530, 527, 188, 46), "CYAN")) saves.SetColor("cyan");
            if (PreviewGui.Button(new Rect(736, 527, 188, 46), "ORANGE")) saves.SetColor("orange");
            if (PreviewGui.Button(new Rect(942, 527, 188, 46), "VIOLET")) saves.SetColor("violet");
            if (PreviewGui.Button(new Rect(120, 583, 260, 52), "BACK")) { page = ScreenPage.Home; notice = null; }
        }

        private void Settings()
        {
            var saves = ProfileStore.Current;
            var s = saves.Profile.Settings;
            PreviewGui.Text(new Rect(120, 146, 1000, 48), "SETTINGS", 38);
            Row(208, "MUSIC VOLUME", s.MusicVolume, v => saves.Commit(p => { p.Settings.MusicVolume = v; return true; }));
            Row(266, "EFFECTS VOLUME", s.EffectsVolume, v => saves.Commit(p => { p.Settings.EffectsVolume = v; return true; }));
            Row(324, "UI VOLUME", s.UiVolume, v => saves.Commit(p => { p.Settings.UiVolume = v; return true; }));
            Row(382, "AIM RESPONSE", s.AimSensitivity / 3f,
                v => saves.Commit(p => { p.Settings.AimSensitivity = Mathf.Clamp(v * 3, 0.2f, 3f); return true; }));
            Row(440, "HUD TEXT SCALE", (s.HudScale - 0.75f) / 0.75f,
                v => saves.Commit(p => { p.Settings.HudScale = Mathf.Clamp(0.75f + v * 0.75f, 0.75f, 1.5f); return true; }));
            if (PreviewGui.Button(new Rect(120, 505, 315, 50), "REDUCE VFX: " + (s.ReduceEffects ? "ON" : "OFF")))
                saves.Commit(p => { p.Settings.ReduceEffects = !p.Settings.ReduceEffects; return true; });
            if (PreviewGui.Button(new Rect(457, 505, 315, 50), "HIGH CONTRAST: " + (s.HighContrast ? "ON" : "OFF")))
                saves.Commit(p => { p.Settings.HighContrast = !p.Settings.HighContrast; return true; });
            if (PreviewGui.Button(new Rect(794, 505, 335, 50), "REDUCE SHAKE: " + (s.ReduceShake ? "ON" : "OFF")))
                saves.Commit(p => { p.Settings.ReduceShake = !p.Settings.ReduceShake; return true; });
            PreviewGui.Text(new Rect(120, 566, 1000, 44),
                "Browser-local settings; verify saves after reload. Shake reduction applies to hit feedback.", 15);
            if (PreviewGui.Button(new Rect(120, 608, 260, 50), "BACK")) { page = ScreenPage.Home; notice = null; }
        }

        private void Row(int y, string label, float normalized, System.Action<float> set)
        {
            normalized = Mathf.Clamp01(normalized);
            PreviewGui.Text(new Rect(120, y + 7, 420, 35), label + "  " + Mathf.RoundToInt(normalized * 100) + "%", 20);
            if (PreviewGui.Button(new Rect(756, y, 175, 46), "−")) set(Mathf.Max(0, normalized - 0.1f));
            if (PreviewGui.Button(new Rect(948, y, 175, 46), "+")) set(Mathf.Min(1, normalized + 0.1f));
        }

        private void Tutorial()
        {
            PreviewGui.Text(new Rect(120, 155, 1000, 58), "HOW TO PLAY", 40);
            PreviewGui.Text(new Rect(120, 230, 1020, 324),
                "WASD — move your pilot\nMOUSE — aim independently\nLEFT CLICK — fire / R — reload\nQ — switch equipped weapons / SPACE — dodge\nE — activate Overdrive when charged\nESC — pause, resume, or exit\n\nClear ten waves. Choose one temporary upgrade after waves 3, 6, and 9.\nDefeat the Core Warden to secure the outpost.", 23);
            if (PreviewGui.Button(new Rect(120, 590, 260, 54), "BACK")) page = ScreenPage.Home;
        }
    }
}
