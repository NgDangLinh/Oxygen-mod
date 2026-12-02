using CuChiTunnelsMod.Config;
using HarmonyLib;
using UnityEngine;

namespace CuChiTunnelsMod.Endings
{
    /// <summary>
    /// Theo dõi cột mốc chiến dịch Địa Đạo Củ Chi (chu kỳ bám trụ, quân số và số ô hầm đã đào).
    /// </summary>
    public static class CuChiEndingPatch
    {
        private static int _sessionDugTiles;
        private static int _lastCheckedCycle = -1;
        private static bool _victoryAnnounced;

        internal static bool EvaluateVictoryProgress(int currentCycle, int activeColonists, int dugTiles)
        {
            return currentCycle >= CuChiConfig.VictoryRequiredCycles
                && activeColonists >= CuChiConfig.VictoryRequiredColonists
                && dugTiles >= CuChiConfig.VictoryRequiredDugTiles;
        }

        internal static string FormatProgressSummary(int currentCycle, int activeColonists, int dugTiles)
        {
            return $"Chu kỳ {currentCycle}/{CuChiConfig.VictoryRequiredCycles}, "
                + $"Chiến sĩ {activeColonists}/{CuChiConfig.VictoryRequiredColonists}, "
                + $"Ô địa đạo đã đào {dugTiles}/{CuChiConfig.VictoryRequiredDugTiles}";
        }

        internal static void ResetSessionProgress()
        {
            _sessionDugTiles = 0;
            _lastCheckedCycle = -1;
            _victoryAnnounced = false;
        }

        [HarmonyPatch(typeof(GameClock), "OnPrefabInit")]
        public static class GameClock_OnPrefabInit_Patch
        {
            public static void Postfix()
            {
                ResetSessionProgress();
            }
        }

        [HarmonyPatch(typeof(Workable), "OnCompleteWork")]
        public static class Workable_OnCompleteWork_Patch
        {
            public static void Postfix(Workable __instance)
            {
                if (__instance is Diggable)
                {
                    _sessionDugTiles++;
                }
            }
        }

        [HarmonyPatch(typeof(GameClock), nameof(GameClock.Render1000ms))]
        public static class GameClock_Render1000ms_Patch
        {
            public static void Postfix(GameClock __instance)
            {
                if (__instance == null || _victoryAnnounced)
                {
                    return;
                }

                int cycle = __instance.GetCycle();
                if (cycle == _lastCheckedCycle)
                {
                    return;
                }

                _lastCheckedCycle = cycle;
                int colonists = Components.LiveMinionIdentities.Count;
                if (!EvaluateVictoryProgress(cycle, colonists, _sessionDugTiles))
                {
                    return;
                }

                _victoryAnnounced = true;
                string summary = FormatProgressSummary(cycle, colonists, _sessionDugTiles);
                Debug.Log($"[CuChiTunnelsMod] Chien dich Dia Dao Cu Chi da hoan thanh! ({summary})");

                if (Components.Telepads.Count > 0)
                {
                    var notifier = Components.Telepads[0].GetComponent<Notifier>();
                    if (notifier != null)
                    {
                        var notification = new Notification(
                            "Chiến Dịch Địa Đạo Củ Chi Thành Công!",
                            NotificationType.Good,
                            (list, data) => $"Căn cứ địa đạo đã đứng vững qua thử thách ({summary}).",
                            expires: false);
                        notifier.Add(notification);
                    }
                }
            }
        }
    }
}
