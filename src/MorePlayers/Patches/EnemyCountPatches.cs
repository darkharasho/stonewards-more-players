using System.Collections.Generic;
using HarmonyLib;
using Mirror;

namespace MorePlayers.Patches
{
    // Scales each wave's rolled enemy counts right after the game generates them. PrepareCurrentWave
    // runs once per wave (also for reinforcement waves), and the same list is reused for spawning and
    // the spawn-duration bar, so every count stays consistent and nothing is scaled twice.
    [HarmonyPatch(typeof(EnemyManager), "PrepareCurrentWave")]
    internal static class EnemyCountPatch
    {
        private static void Postfix(List<EnemyWaveDataSO.SEnemyData> ___currentWaveEnemies)
        {
            if (!NetworkServer.active || ___currentWaveEnemies == null) return;
            float multiplier = 1f + Plugin.EnemyCountPerExtraPlayer.Value * Scaling.ExtraPlayers;
            if (multiplier <= 1f) return;

            // GetGeneratedEnemiesList builds a fresh list each wave, so editing it in place is safe.
            for (int i = 0; i < ___currentWaveEnemies.Count; i++)
            {
                var entry = ___currentWaveEnemies[i];
                // Single spawns (bosses, elites) stay single.
                if (entry.count <= 1) continue;
                entry.count = Scaling.RandomRound(entry.count * multiplier);
                ___currentWaveEnemies[i] = entry;
            }
        }
    }
}
