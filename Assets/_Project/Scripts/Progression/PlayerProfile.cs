using System;
using System.Collections.Generic;
using UnityEngine;

namespace Outpost.Progression
{
    [Serializable]
    public sealed class ProfileSettings
    {
        public float MusicVolume = 0.5f;
        public float EffectsVolume = 0.8f;
        public float UiVolume = 0.8f;
        public float AimSensitivity = 1f;
        public float HudScale = 1f;
        public bool ReduceShake;
        public bool ReduceEffects;
        public bool HighContrast;
    }

    [Serializable]
    public sealed class RewardReceipt
    {
        public string RunId;
        public long Credits;
        public long Xp;
        public long Score;
    }

    [Serializable]
    public sealed class PlayerProfile
    {
        public int SchemaVersion = 1;
        public string ProfileId;
        public long TotalCreditsEarned;
        public long Credits;
        public long Xp;
        public int Level = 1;
        public int Victories;
        public int HighestWave;
        public string FirstWeapon = "pulse-rifle";
        public string SecondWeapon = "scatter-cannon";
        public string PilotColor = "cyan";
        public List<string> UnlockedWeapons = new List<string>();
        public List<RewardReceipt> Receipts = new List<RewardReceipt>();
        public ProfileSettings Settings = new ProfileSettings();

        public static PlayerProfile New()
        {
            return new PlayerProfile
            {
                ProfileId = Guid.NewGuid().ToString("N"),
                UnlockedWeapons = new List<string> { "pulse-rifle", "scatter-cannon" }
            };
        }

        public static PlayerProfile Copy(PlayerProfile profile)
        {
            return JsonUtility.FromJson<PlayerProfile>(JsonUtility.ToJson(profile));
        }

        public bool Validate()
        {
            if (SchemaVersion != 1 || string.IsNullOrEmpty(ProfileId) ||
                Credits < 0 || Xp < 0 || TotalCreditsEarned < Credits ||
                Level < 1 || Victories < 0 || HighestWave < 0 || HighestWave > 10 ||
                UnlockedWeapons == null || Receipts == null || Settings == null ||
                string.IsNullOrEmpty(FirstWeapon) || string.IsNullOrEmpty(SecondWeapon) ||
                FirstWeapon == SecondWeapon ||
                !UnlockedWeapons.Contains(FirstWeapon) ||
                !UnlockedWeapons.Contains(SecondWeapon)) return false;
            var unique = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in UnlockedWeapons)
                if (string.IsNullOrEmpty(id) || !unique.Add(id)) return false;
            unique.Clear();
            foreach (var receipt in Receipts)
                if (receipt == null || string.IsNullOrEmpty(receipt.RunId) ||
                    receipt.Credits < 0 || receipt.Xp < 0 || receipt.Score < 0 ||
                    !unique.Add(receipt.RunId)) return false;
            return IsRange(Settings.MusicVolume, 0, 1) &&
                   IsRange(Settings.EffectsVolume, 0, 1) &&
                   IsRange(Settings.UiVolume, 0, 1) &&
                   IsRange(Settings.AimSensitivity, 0.2f, 3) &&
                   IsRange(Settings.HudScale, 0.75f, 1.5f);
        }

        private static bool IsRange(float value, float min, float max)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value) &&
                   value >= min && value <= max;
        }
    }
}

