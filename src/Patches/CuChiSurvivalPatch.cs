using System;
using CuChiTunnelsMod.Config;
using HarmonyLib;

namespace CuChiTunnelsMod.Patches
{
    /// <summary>
    /// Điều chỉnh cơ chế sinh tồn đặc thù cho Chiến Sĩ Địa Đạo Củ Chi:
    /// - Tăng 20% tốc độ đào đất thực tế và thời gian ước lượng.
    /// - Giảm 15% lượng oxy tiêu thụ.
    /// - Giảm 75% lượng nhiệt tỏa ra của Bếp Hoàng Cầm (tản nhiệt dưới lòng đất).
    /// </summary>
    public static class CuChiSurvivalPatch
    {
        internal static float CalculateDigTime(float baseDigTime)
        {
            return baseDigTime > 0f ? baseDigTime / CuChiConfig.DigSpeedMultiplier : baseDigTime;
        }

        internal static float CalculateOxygenRate(float baseRate)
        {
            return baseRate > 0f ? baseRate * CuChiConfig.OxygenConsumptionMultiplier : baseRate;
        }

        internal static float CalculateHoangCamHeat(float baseHeat)
        {
            return baseHeat > 0f ? baseHeat * CuChiConfig.HoangCamHeatMultiplier : baseHeat;
        }

        internal static void ApplyHoangCamHeatReduction(BuildingDef def)
        {
            if (def == null)
            {
                return;
            }

            def.ExhaustKilowattsWhenActive = CalculateHoangCamHeat(def.ExhaustKilowattsWhenActive);
            def.SelfHeatKilowattsWhenActive = CalculateHoangCamHeat(def.SelfHeatKilowattsWhenActive);
        }

        /// <summary>
        /// Giảm thời gian đào ước lượng hiển thị tương ứng với +20% tốc độ đào.
        /// </summary>
        [HarmonyPatch(typeof(Diggable), nameof(Diggable.GetApproximateDigTime), new Type[0])]
        public static class Diggable_GetApproximateDigTime_Patch
        {
            public static void Postfix(ref float __result)
            {
                __result = CalculateDigTime(__result);
            }
        }

        /// <summary>
        /// Tăng 20% hiệu suất làm việc thực tế khi Chiến Sĩ đào đất.
        /// </summary>
        [HarmonyPatch(typeof(Workable), nameof(Workable.GetEfficiencyMultiplier))]
        public static class Workable_GetEfficiencyMultiplier_Patch
        {
            public static void Postfix(Workable __instance, ref float __result)
            {
                if (__instance is Diggable)
                {
                    __result *= CuChiConfig.DigSpeedMultiplier;
                }
            }
        }

        /// <summary>
        /// Giảm 15% tốc độ tiêu thụ oxy của nhân vật qua thuộc tính ConsumptionRate.
        /// </summary>
        [HarmonyPatch(typeof(OxygenBreather), nameof(OxygenBreather.ConsumptionRate), MethodType.Getter)]
        public static class OxygenBreather_ConsumptionRate_Patch
        {
            public static void Postfix(ref float __result)
            {
                __result = CalculateOxygenRate(__result);
            }
        }

        /// <summary>
        /// Bếp Hoàng Cầm Dã Chiến tản khói nhiệt dưới đất (-75% lượng nhiệt tỏa ra).
        /// </summary>
        [HarmonyPatch(typeof(CookingStationConfig), nameof(CookingStationConfig.CreateBuildingDef))]
        public static class CookingStationConfig_CreateBuildingDef_Patch
        {
            public static void Postfix(BuildingDef __result)
            {
                ApplyHoangCamHeatReduction(__result);
            }
        }

        /// <summary>
        /// Bếp Hoàng Cầm Cải Tiến tản khói nhiệt dưới đất (-75% lượng nhiệt tỏa ra).
        /// </summary>
        [HarmonyPatch(typeof(GourmetCookingStationConfig), nameof(GourmetCookingStationConfig.CreateBuildingDef))]
        public static class GourmetCookingStationConfig_CreateBuildingDef_Patch
        {
            public static void Postfix(BuildingDef __result)
            {
                ApplyHoangCamHeatReduction(__result);
            }
        }
    }
}
