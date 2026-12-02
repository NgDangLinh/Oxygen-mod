using System.Runtime.CompilerServices;
using HarmonyLib;
using KMod;
using UnityEngine;

[assembly: InternalsVisibleTo("CuChiTunnelsMod.Tests")]

namespace CuChiTunnelsMod
{
    /// <summary>
    /// Điểm khởi chạy chính của Mod Địa Đạo Củ Chi.
    /// </summary>
    public class Mod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            Debug.Log("[CuChiTunnelsMod] Khoi dong thanh cong boi canh Dia Dao Cu Chi.");
        }
    }
}
