using HarmonyLib;

namespace CuChiTunnelsMod.Patches
{
    /// <summary>
    /// Điều chỉnh cơ chế sinh tồn đặc thù cho Chiến Sĩ Địa Đạo Củ Chi:
    /// - Tăng 20% tốc độ đào đất cơ bản.
    /// - Giảm 15% lượng oxy tiêu thụ cơ bản.
    /// </summary>
    public static class CuChiSurvivalPatch
    {
        private const float DigSpeedMultiplier = 1.20f;
        private const float OxygenConsumptionMultiplier = 0.85f;

        /// <summary>
        /// Giảm thời gian đào mỗi ô đất tương ứng với +20% tốc độ đào.
        /// </summary>
        [HarmonyPatch(typeof(Diggable), nameof(Diggable.GetApproximateDigTime))]
        public static class Diggable_GetApproximateDigTime_Patch
        {
            public static void Postfix(ref float __result)
            {
                if (__result > 0f)
                {
                    __result /= DigSpeedMultiplier;
                }
            }
        }

        /// <summary>
        /// Giảm 15% tốc độ tiêu thụ oxy của nhân vật khi sinh ra trong bản đồ.
        /// </summary>
        [HarmonyPatch(typeof(OxygenBreather), "OnSpawn")]
        public static class OxygenBreather_OnSpawn_Patch
        {
            public static void Postfix(OxygenBreather __instance)
            {
                if (__instance != null)
                {
                    __instance.consumptionRate *= OxygenConsumptionMultiplier;
                }
            }
        }
    }
}
