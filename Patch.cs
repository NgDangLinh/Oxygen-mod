using HarmonyLib;
using KMod;
using UnityEngine;

namespace OxygenMod
{
    public class Mod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            Debug.Log("[OxygenMod] Loaded successfully.");
        }
    }

    [HarmonyPatch(typeof(BatteryConfig), nameof(BatteryConfig.DoPostConfigureComplete))]
    public static class BatteryConfig_DoPostConfigureComplete_Patch
    {
        public static void Postfix(GameObject go)
        {
            var battery = go.GetComponent<Battery>();
            if (battery != null)
            {
                battery.capacity = 50000f;
            }
        }
    }
}

