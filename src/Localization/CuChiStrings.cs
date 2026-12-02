using HarmonyLib;

namespace CuChiTunnelsMod.LocalizationPatches
{
    /// <summary>
    /// Bản địa hóa tên gọi và mô tả các yếu tố cốt lõi sang bối cảnh Địa Đạo Củ Chi.
    /// </summary>
    [HarmonyPatch(typeof(global::Localization), nameof(global::Localization.Initialize))]
    public static class CuChiStrings
    {
        public static void Postfix()
        {
            // 1. Nhân vật Duplicant -> Chiến Sĩ Địa Đạo
            ApplyString("STRINGS.DUPLICANTS.MODELS.STANDARD.NAME", "Chiến Sĩ Địa Đạo");
            ApplyString("STRINGS.DUPLICANTS.MODELS.STANDARD.PLURAL_STRING", "Các Chiến Sĩ");
            STRINGS.DUPLICANTS.MODELS.STANDARD.NAME = "Chiến Sĩ Địa Đạo";
            STRINGS.DUPLICANTS.MODELS.STANDARD.PLURAL_STRING = "Các Chiến Sĩ";

            // 2. Cây Khoai Mì (Mealwood) / Hom Giống / Củ Khoai Mì (Meal Lice)
            ApplyString("STRINGS.CREATURES.SPECIES.BASICSINGLEHARVESTPLANT.NAME", "Cây Khoai Mì (Sắn)");
            ApplyString("STRINGS.CREATURES.SPECIES.BASICSINGLEHARVESTPLANT.DESC",
                "Loại cây lương thực chủ lực chịu hạn tốt, được trồng ngụy trang quanh vùng đất Củ Chi.");
            STRINGS.CREATURES.SPECIES.BASICSINGLEHARVESTPLANT.NAME = "Cây Khoai Mì (Sắn)";

            ApplyString("STRINGS.CREATURES.SPECIES.SEEDS.BASICSINGLEHARVESTPLANT.NAME", "Hom Giống Khoai Mì");
            ApplyString("STRINGS.CREATURES.SPECIES.SEEDS.BASICSINGLEHARVESTPLANT.DESC",
                "Hom giống dùng để ươm trồng Cây Khoai Mì trong điều kiện thiếu ánh sáng.");
            STRINGS.CREATURES.SPECIES.SEEDS.BASICSINGLEHARVESTPLANT.NAME = "Hom Giống Khoai Mì";

            ApplyString("STRINGS.ITEMS.FOOD.BASICPLANTFOOD.NAME", "Củ Khoai Mì");
            ApplyString("STRINGS.ITEMS.FOOD.BASICPLANTFOOD.DESC",
                "Nguồn lương thực dẻo dai giúp các chiến sĩ bám trụ lâu dài dưới lòng địa đạo.");
            STRINGS.ITEMS.FOOD.BASICPLANTFOOD.NAME = "Củ Khoai Mì";

            // 3. Máy lọc khí Algae Terrarium -> Ụ Mối Thông Hơi Ngụy Trang
            ApplyString("STRINGS.BUILDINGS.PREFABS.ALGAETERRARIUM.NAME", "Ụ Mối Thông Hơi Ngụy Trang");
            ApplyString("STRINGS.BUILDINGS.PREFABS.ALGAETERRARIUM.DESC",
                "Hệ thống thông khí ngụy trang giống ụ mối tự nhiên, giúp đưa không khí sạch xuống tầng hầm bí mật.");
            STRINGS.BUILDINGS.PREFABS.ALGAETERRARIUM.NAME = "Ụ Mối Thông Hơi Ngụy Trang";

            // 4. Máy phát điện Manual Generator -> Máy Phát Điện Đạp Chân Dã Chiến
            ApplyString("STRINGS.BUILDINGS.PREFABS.MANUALGENERATOR.NAME", "Máy Phát Điện Đạp Chân Dã Chiến");
            ApplyString("STRINGS.BUILDINGS.PREFABS.MANUALGENERATOR.DESC",
                "Cơ cấu quay tay/đạp chân tự chế tận dụng sức người để thắp sáng và vận hành thiết bị trong địa đạo.");
            STRINGS.BUILDINGS.PREFABS.MANUALGENERATOR.NAME = "Máy Phát Điện Đạp Chân Dã Chiến";

            // 5. Thùng chứa Ration Box -> Hầm Chứa Lương Thực Bí Mật
            ApplyString("STRINGS.BUILDINGS.PREFABS.RATIONBOX.NAME", "Hầm Chứa Lương Thực Bí Mật");
            ApplyString("STRINGS.BUILDINGS.PREFABS.RATIONBOX.DESC",
                "Kho dự trữ lương thực được đào sâu và gia cố cẩn mật để tránh hư hỏng và bị phát hiện.");
            STRINGS.BUILDINGS.PREFABS.RATIONBOX.NAME = "Hầm Chứa Lương Thực Bí Mật";

            // 6. Giường ngủ Cot -> Võng Dã Chiến Trong Hầm
            ApplyString("STRINGS.BUILDINGS.PREFABS.BED.NAME", "Võng Dã Chiến Trong Hầm");
            ApplyString("STRINGS.BUILDINGS.PREFABS.BED.DESC",
                "Chiếc võng mắc gọn trong ngách hầm đất, giúp chiến sĩ nghỉ ngơi hồi phục thể lực giữa các ca đào.");
            STRINGS.BUILDINGS.PREFABS.BED.NAME = "Võng Dã Chiến Trong Hầm";
        }

        private static void ApplyString(string key, string value)
        {
            Strings.Add(key, value);
        }
    }
}
