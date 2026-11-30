using HarmonyLib;
using UnityEngine;

namespace CuChiTunnelsMod.Endings
{
    /// <summary>
    /// Khung quản lý điều kiện kết thúc chiến dịch (Victory / Ending) cho Mod Địa Đạo Củ Chi.
    /// TODO: Bổ sung các điều kiện chiến thắng lịch sử (ví dụ: độ dài địa đạo, số ngày bám trụ, v.v.) ở giai đoạn tiếp theo.
    /// </summary>
    public static class CuChiEndingPatch
    {
        /// <summary>
        /// Điểm kiểm tra điều kiện hoàn thành chiến dịch (đang để trống chờ cập nhật yêu cầu).
        /// </summary>
        public static bool CheckVictoryCondition()
        {
            // TODO: Triển khai logic kiểm tra điều kiện thắng tại đây.
            return false;
        }

        /// <summary>
        /// Kích hoạt sự kiện kết thúc khi đủ điều kiện.
        /// </summary>
        public static void TriggerCuChiVictory()
        {
            if (!CheckVictoryCondition())
            {
                return;
            }

            Debug.Log("[CuChiTunnelsMod] Chien dich Dia Dao Cu Chi da hoan thanh!");
        }
    }
}
