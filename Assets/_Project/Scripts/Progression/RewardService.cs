using System;

namespace Outpost.Progression
{
    public sealed class MissionResult
    {
        public string RunId;
        public int BasicKills;
        public int HeavyKills;
        public int ClearedWaves;
        public bool BossDefeated;
        public long Score;
        public long Credits;
        public long Xp;
    }

    public static class RewardService
    {
        public static MissionResult Calculate(string runId, int basic, int heavy,
            int clearedWaves, bool bossDefeated, int xpPerWave = 20)
        {
            if (string.IsNullOrWhiteSpace(runId) || basic < 0 || heavy < 0 ||
                clearedWaves < 0 || clearedWaves > 10 || xpPerWave < 0 ||
                (bossDefeated && clearedWaves != 10))
                throw new ArgumentOutOfRangeException(nameof(clearedWaves), "Invalid run totals");
            return new MissionResult
            {
                RunId = runId, BasicKills = basic, HeavyKills = heavy,
                ClearedWaves = clearedWaves, BossDefeated = bossDefeated,
                Score = checked(10L * basic + 25L * heavy + 100L * clearedWaves + (bossDefeated ? 500L : 0L)),
                Credits = 10L * clearedWaves + (bossDefeated ? 50L : 0L),
                Xp = checked(xpPerWave * (long)clearedWaves + 2L * basic + 5L * heavy + (bossDefeated ? 100L : 0L))
            };
        }

        public static bool Apply(PlayerProfile profile, MissionResult result)
        {
            if (profile == null || result == null || string.IsNullOrEmpty(result.RunId) ||
                result.Credits < 0 || result.Xp < 0 || result.Score < 0 || !profile.Validate())
                return false;
            foreach (var receipt in profile.Receipts)
                if (receipt.RunId == result.RunId) return false;
            long newBalance, newEarned, newXp;
            try
            {
                newBalance = checked(profile.Credits + result.Credits);
                newEarned = checked(profile.TotalCreditsEarned + result.Credits);
                newXp = checked(profile.Xp + result.Xp);
            }
            catch (OverflowException) { return false; }
            profile.Credits = newBalance;
            profile.TotalCreditsEarned = newEarned;
            profile.Xp = newXp;
            profile.Level = (int)Math.Min(int.MaxValue, 1L + newXp / 500L);
            profile.HighestWave = Math.Max(profile.HighestWave, result.ClearedWaves);
            if (result.BossDefeated) profile.Victories++;
            profile.Receipts.Add(new RewardReceipt {
                RunId = result.RunId, Credits = result.Credits, Xp = result.Xp, Score = result.Score
            });
            return true;
        }
    }
}

