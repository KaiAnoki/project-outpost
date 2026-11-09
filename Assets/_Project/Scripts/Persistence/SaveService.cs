using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Outpost.Progression;
using UnityEngine;

namespace Outpost.Persistence
{
    public interface ISaveBackend
    {
        bool TryRead(bool backup, out string text);
        bool TryWrite(string text);
    }

    public sealed class FileSaveBackend : ISaveBackend
    {
        private readonly string path;
        public FileSaveBackend(string root = null)
        {
            path = Path.Combine(root ?? Application.persistentDataPath, "outpost-profile-v1.json");
        }
        public bool TryRead(bool backup, out string text)
        {
            text = null;
            try
            {
                var candidate = path + (backup ? ".bak" : "");
                if (!File.Exists(candidate)) return false;
                text = File.ReadAllText(candidate, Encoding.UTF8);
                return true;
            }
            catch (Exception exception) { Debug.LogWarning("Outpost save read failed: " + exception.Message); return false; }
        }
        public bool TryWrite(string text)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path + ".tmp", text, Encoding.UTF8);
                if (File.Exists(path))
                {
                    File.Copy(path, path + ".bak", true);
                    File.Delete(path);
                }
                File.Move(path + ".tmp", path);
                return true;
            }
            catch (Exception exception) { Debug.LogWarning("Outpost save write failed: " + exception.Message); return false; }
        }
    }

    [Serializable]
    public sealed class SaveEnvelope
    {
        public int Version = 1;
        public string Json;
        public string Sha256;
    }

    public sealed class SaveService
    {
        private readonly ISaveBackend backend;
        public PlayerProfile Profile { get; private set; }
        // A filesystem write is not proof that IndexedDB has completed an async flush.
        public bool BrowserDurabilityVerifiedByReload { get; private set; }
        public bool LastWriteAccepted { get; private set; }
        public string LastError { get; private set; }

        public SaveService(ISaveBackend backend)
        {
            this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
            Profile = Load() ?? PlayerProfile.New();
        }

        private PlayerProfile Load()
        {
            foreach (var backup in new[] { false, true })
            {
                if (!backend.TryRead(backup, out var raw)) continue;
                try
                {
                    var envelope = JsonUtility.FromJson<SaveEnvelope>(raw);
                    if (envelope == null || envelope.Version != 1 ||
                        envelope.Json == null || envelope.Sha256 != Hash(envelope.Json)) continue;
                    var profile = JsonUtility.FromJson<PlayerProfile>(envelope.Json);
                    if (profile == null || !profile.Validate()) continue;
                    BrowserDurabilityVerifiedByReload = !backup;
                    return profile;
                }
                catch (Exception exception) { LastError = "Damaged save: " + exception.Message; }
            }
            return null;
        }

        public bool Commit(Func<PlayerProfile, bool> change)
        {
            if (change == null) return false;
            var candidate = PlayerProfile.Copy(Profile);
            try
            {
                if (!change(candidate) || !candidate.Validate()) return false;
                var json = JsonUtility.ToJson(candidate);
                var envelope = JsonUtility.ToJson(new SaveEnvelope { Json = json, Sha256 = Hash(json) });
                LastWriteAccepted = backend.TryWrite(envelope);
                if (!LastWriteAccepted)
                {
                    LastError = "Local storage refused the save; progress was not committed.";
                    return false;
                }
                Profile = candidate;
                // The next reload must confirm the browser's asynchronous persistent-data sync.
                BrowserDurabilityVerifiedByReload = false;
                LastError = null;
                return true;
            }
            catch (Exception exception)
            {
                LastError = exception.Message;
                return false;
            }
        }

        public bool Award(MissionResult result)
        {
            return Commit(profile => RewardService.Apply(profile, result));
        }

        public bool Purchase(string weaponId, long cost)
        {
            if (string.IsNullOrEmpty(weaponId) || cost < 0) return false;
            return Commit(profile => {
                if (profile.UnlockedWeapons.Contains(weaponId) || profile.Credits < cost) return false;
                profile.Credits -= cost;
                profile.UnlockedWeapons.Add(weaponId);
                return true;
            });
        }

        public bool Equip(int slot, string weaponId)
        {
            if ((slot != 0 && slot != 1) || string.IsNullOrEmpty(weaponId)) return false;
            return Commit(profile => {
                if (!profile.UnlockedWeapons.Contains(weaponId)) return false;
                var other = slot == 0 ? profile.SecondWeapon : profile.FirstWeapon;
                if (other == weaponId) return false;
                if (slot == 0) profile.FirstWeapon = weaponId;
                else profile.SecondWeapon = weaponId;
                return true;
            });
        }

        public bool SetColor(string color)
        {
            if (color != "cyan" && color != "orange" && color != "violet") return false;
            return Commit(profile => { profile.PilotColor = color; return true; });
        }

        private static string Hash(string value)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "");
        }
    }

    public static class ProfileStore
    {
        private static SaveService current;
#if UNITY_EDITOR
        private sealed class IsolatedTestBackend : ISaveBackend
        {
            private string text;
            public bool TryRead(bool backup, out string value)
            {
                value = backup ? null : text;
                return value != null;
            }
            public bool TryWrite(string value) { text = value; return true; }
        }
        public static void ResetForTests()
        {
            current = new SaveService(new IsolatedTestBackend());
        }
#endif
        public static SaveService Current
        {
            get { return current ?? (current = new SaveService(new FileSaveBackend())); }
        }
    }
}

