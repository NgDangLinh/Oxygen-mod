using HarmonyLib;

namespace CuChiTunnelsMod.LocalizationPatches
{
    /// <summary>
    /// Gán danh xưng Chiến Sĩ Địa Đạo thuần Việt khi khởi tạo chỉ số Duplicant mới.
    /// </summary>
    [HarmonyPatch(typeof(MinionStartingStats), "GenerateStats")]
    public static class CuChiDuplicantsPatch
    {
        private static readonly string[] SoldierNames =
        {
            "Anh Ba",
            "Chị Tư",
            "Chú Bảy",
            "Cô Út",
            "Anh Hai",
            "Chị Sáu",
            "Đồng chí Minh",
            "Đồng chí Hùng",
            "Cô Lan",
            "Anh Tám",
            "Chị Mai",
            "Chú Năm"
        };

        private static int _nextNameIndex;

        internal static string GetNextSoldierName()
        {
            string name = SoldierNames[_nextNameIndex % SoldierNames.Length];
            _nextNameIndex++;
            return name;
        }

        internal static void ResetNameRotation()
        {
            _nextNameIndex = 0;
        }

        public static void Postfix(MinionStartingStats __instance)
        {
            if (__instance != null)
            {
                __instance.Name = GetNextSoldierName();
            }
        }
    }
}
