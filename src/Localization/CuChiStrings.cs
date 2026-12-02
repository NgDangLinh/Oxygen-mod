using HarmonyLib;

namespace CuChiTunnelsMod.LocalizationPatches
{
    /// <summary>
    /// Bản địa hóa thế giới, địa tầng, vật liệu, công trình và cư dân sang bối cảnh Địa Đạo Củ Chi.
    /// </summary>
    [HarmonyPatch(typeof(global::Localization), nameof(global::Localization.Initialize))]
    public static class CuChiStrings
    {
        public static void Postfix()
        {
            ApplyWorldThemes();
            ApplySubworldThemes();
            ApplyElementThemes();
            ApplyColonistAndCropThemes();
            ApplyBuildingThemes();
        }

        private static void ApplyWorldThemes()
        {
            const string cuChiName = "Địa Đạo Củ Chi (1965)";
            const string cuChiDesc =
                "Vùng đất thép thành đồng dưới lòng đất sét kiên cố. Hãy đào mở hệ thống địa đạo liên hoàn, giấu khói bếp Hoàng Cầm và bám trụ lâu dài.";

            SetWorld("STRINGS.WORLDS.SANDSTONE_DEFAULT", cuChiName, cuChiDesc,
                ref STRINGS.WORLDS.SANDSTONE_DEFAULT.NAME, ref STRINGS.WORLDS.SANDSTONE_DEFAULT.DESCRIPTION);
            SetWorld("STRINGS.WORLDS.VANILLASANDSTONEDEFAULT", cuChiName, cuChiDesc,
                ref STRINGS.WORLDS.VANILLASANDSTONEDEFAULT.NAME, ref STRINGS.WORLDS.VANILLASANDSTONEDEFAULT.DESCRIPTION);
            SetWorld("STRINGS.WORLDS.TERRAMOONLET", "Tiểu Khu Địa Đạo Củ Chi", cuChiDesc,
                ref STRINGS.WORLDS.TERRAMOONLET.NAME, ref STRINGS.WORLDS.TERRAMOONLET.DESCRIPTION);

            const string forestName = "Chiến Khu Rừng Sác - Củ Chi";
            const string forestDesc =
                "Khu rừng rậm rạp che chở lối vào địa đạo, dồi dào gỗ củi và cây trồng bản địa nhưng cần khéo léo giữ nguồn oxy sạch.";

            SetWorld("STRINGS.WORLDS.FOREST_DEFAULT", forestName, forestDesc,
                ref STRINGS.WORLDS.FOREST_DEFAULT.NAME, ref STRINGS.WORLDS.FOREST_DEFAULT.DESCRIPTION);
            SetWorld("STRINGS.WORLDS.VANILLAFORESTDEFAULT", forestName, forestDesc,
                ref STRINGS.WORLDS.VANILLAFORESTDEFAULT.NAME, ref STRINGS.WORLDS.VANILLAFORESTDEFAULT.DESCRIPTION);
        }

        private static void ApplySubworldThemes()
        {
            SetNamedDesc("STRINGS.SUBWORLDS.SANDSTONE", "Tầng Đất Sét Củ Chi",
                "Lớp đất thịt pha sét dẻo dai đặc trưng vùng Củ Chi, lý tưởng để đào hầm không cần chống đỡ phức tạp.",
                ref STRINGS.SUBWORLDS.SANDSTONE.NAME, ref STRINGS.SUBWORLDS.SANDSTONE.DESC);

            SetNamedDesc("STRINGS.SUBWORLDS.FOREST", "Rừng Cao Su & Bụi Tre",
                "Tán rừng rậm giúp ngụy trang cửa hầm và cung cấp nguồn vật liệu sinh học tự nhiên.",
                ref STRINGS.SUBWORLDS.FOREST.NAME, ref STRINGS.SUBWORLDS.FOREST.DESC);

            SetNamedDesc("STRINGS.SUBWORLDS.SWAMP", "Vùng Bưng Bền",
                "Vùng đất ngập nước giàu bùn lầy, đòi hỏi hệ thống thoát nước và lọc khuẩn cẩn thận.",
                ref STRINGS.SUBWORLDS.SWAMP.NAME, ref STRINGS.SUBWORLDS.SWAMP.DESC);

            SetNamedDesc("STRINGS.SUBWORLDS.MARSH", "Đầm Lầy Ngụy Trang",
                "Địa hình ẩm ướt nhiều khí tù đọng, nhưng ẩn chứa nguồn rêu và nước hữu ích.",
                ref STRINGS.SUBWORLDS.MARSH.NAME, ref STRINGS.SUBWORLDS.MARSH.DESC);

            SetNamedDesc("STRINGS.SUBWORLDS.JUNGLE", "Tầng Đá Ong & Lưu Huỳnh",
                "Tầng đất sâu hơn với độ cứng cao và túi khí nóng cần thông gió hợp lý.",
                ref STRINGS.SUBWORLDS.JUNGLE.NAME, ref STRINGS.SUBWORLDS.JUNGLE.DESC);

            SetNamedDesc("STRINGS.SUBWORLDS.FROZEN", "Tầng Lạnh Sâu Lòng Đất",
                "Khu vực nhiệt độ thấp nằm sâu dưới lòng đất, giúp làm mát cho các hầm máy và bếp dã chiến.",
                ref STRINGS.SUBWORLDS.FROZEN.NAME, ref STRINGS.SUBWORLDS.FROZEN.DESC);

            SetNamedDesc("STRINGS.SUBWORLDS.OIL", "Tầng Dầu Thô Chiến Lược",
                "Mạch dầu thô sâu phục vụ chế tạo nhiên liệu và vật tư kỹ thuật cao.",
                ref STRINGS.SUBWORLDS.OIL.NAME, ref STRINGS.SUBWORLDS.OIL.DESC);

            SetNamedDesc("STRINGS.SUBWORLDS.MAGMA", "Tầng Nham Thạch Sâu",
                "Lớp đá nóng chảy tận đáy sâu, nguồn địa nhiệt cực lớn nhưng đầy hiểm trở.",
                ref STRINGS.SUBWORLDS.MAGMA.NAME, ref STRINGS.SUBWORLDS.MAGMA.DESC);

            SetNamedDesc("STRINGS.SUBWORLDS.SPACE", "Mặt Đất Chiến Trường",
                "Khu vực lộ thiên phía trên mặt đất; mọi hoạt động lên bề mặt cần cảnh giác và che chắn kỹ.",
                ref STRINGS.SUBWORLDS.SPACE.NAME, ref STRINGS.SUBWORLDS.SPACE.DESC);
        }

        private static void ApplyElementThemes()
        {
            SetNamedDesc("STRINGS.ELEMENTS.DIRT", "Đất Thịt Củ Chi",
                "Lớp đất màu mềm tơi xốp, dùng trồng khoai mì và đắp bờ ngụy trang.",
                ref STRINGS.ELEMENTS.DIRT.NAME, ref STRINGS.ELEMENTS.DIRT.DESC);

            SetNamedDesc("STRINGS.ELEMENTS.SANDSTONE", "Đất Sét Nện",
                "Đất sét cứng kết khối tự nhiên, giữ vững cấu trúc vòm hầm địa đạo.",
                ref STRINGS.ELEMENTS.SANDSTONE.NAME, ref STRINGS.ELEMENTS.SANDSTONE.DESC);

            SetNamedDesc("STRINGS.ELEMENTS.CLAY", "Đất Sét Dẻo",
                "Loại đất sét mịn dùng trát vách hầm và nung vật liệu cách nhiệt.",
                ref STRINGS.ELEMENTS.CLAY.NAME, ref STRINGS.ELEMENTS.CLAY.DESC);

            SetNamedDesc("STRINGS.ELEMENTS.ALGAE", "Rêu Sinh Khí",
                "Nguồn nguyên liệu sinh học giúp tạo dưỡng khí sạch cho các tầng hầm sâu.",
                ref STRINGS.ELEMENTS.ALGAE.NAME, ref STRINGS.ELEMENTS.ALGAE.DESC);

            SetNamedDesc("STRINGS.ELEMENTS.CARBON", "Than Củi Địa Đạo",
                "Than thu hồi dùng cho bếp dã chiến, lọc nước và máy phát điện.",
                ref STRINGS.ELEMENTS.CARBON.NAME, ref STRINGS.ELEMENTS.CARBON.DESC);

            SetNamedDesc("STRINGS.ELEMENTS.CUPRITE", "Quặng Đồng Thu Hồi",
                "Nguồn kim loại thu hồi phục vụ chế tạo dây dẫn và thiết bị thông tin.",
                ref STRINGS.ELEMENTS.CUPRITE.NAME, ref STRINGS.ELEMENTS.CUPRITE.DESC);

            SetNamedDesc("STRINGS.ELEMENTS.COPPER", "Đồng Thu Hồi",
                "Kim loại đồng tinh luyện để lắp đặt mạng điện và máy móc trong hầm.",
                ref STRINGS.ELEMENTS.COPPER.NAME, ref STRINGS.ELEMENTS.COPPER.DESC);

            SetNamedDesc("STRINGS.ELEMENTS.WATER", "Nước Giếng Ngầm",
                "Nguồn nước sạch khai thác từ mạch ngầm sâu dưới lòng địa đạo.",
                ref STRINGS.ELEMENTS.WATER.NAME, ref STRINGS.ELEMENTS.WATER.DESC);

            SetNamedDesc("STRINGS.ELEMENTS.OXYGEN", "Không Khí Sạch",
                "Dưỡng khí quý giá được dẫn lưu qua các ụ mối thông hơi xuống từng ngách hầm.",
                ref STRINGS.ELEMENTS.OXYGEN.NAME, ref STRINGS.ELEMENTS.OXYGEN.DESC);
        }

        private static void ApplyColonistAndCropThemes()
        {
            Strings.Add("STRINGS.DUPLICANTS.MODEL.STANDARD.NAME", "Chiến Sĩ Địa Đạo");
            Strings.Add("STRINGS.DUPLICANTS.MODEL.STANDARD.NAME_ADJECTIVE", "Chiến Sĩ");
            STRINGS.DUPLICANTS.MODEL.STANDARD.NAME = "Chiến Sĩ Địa Đạo";
            STRINGS.DUPLICANTS.MODEL.STANDARD.NAME_ADJECTIVE = "Chiến Sĩ";

            SetNamedDesc("STRINGS.CREATURES.SPECIES.BASICSINGLEHARVESTPLANT", "Cây Khoai Mì (Sắn)",
                "Loại cây lương thực chủ lực chịu hạn tốt, được trồng ngụy trang quanh vùng đất Củ Chi.",
                ref STRINGS.CREATURES.SPECIES.BASICSINGLEHARVESTPLANT.NAME,
                ref STRINGS.CREATURES.SPECIES.BASICSINGLEHARVESTPLANT.DESC);

            SetNamedDesc("STRINGS.CREATURES.SPECIES.SEEDS.BASICSINGLEHARVESTPLANT", "Hom Giống Khoai Mì",
                "Hom giống dùng để ươm trồng Cây Khoai Mì trong điều kiện thiếu ánh sáng.",
                ref STRINGS.CREATURES.SPECIES.SEEDS.BASICSINGLEHARVESTPLANT.NAME,
                ref STRINGS.CREATURES.SPECIES.SEEDS.BASICSINGLEHARVESTPLANT.DESC);

            SetNamedDesc("STRINGS.ITEMS.FOOD.BASICPLANTFOOD", "Củ Khoai Mì",
                "Nguồn lương thực dẻo dai giúp các chiến sĩ bám trụ lâu dài dưới lòng địa đạo.",
                ref STRINGS.ITEMS.FOOD.BASICPLANTFOOD.NAME,
                ref STRINGS.ITEMS.FOOD.BASICPLANTFOOD.DESC);
        }

        private static void ApplyBuildingThemes()
        {
            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.HEADQUARTERS",
                "Hầm Chỉ Huy & Trạm Tiếp Tế",
                "Trung tâm chỉ huy kiên cố giữa lòng địa đạo, nơi tiếp nhận chiến sĩ và chi viện vật tư.",
                ref STRINGS.BUILDINGS.PREFABS.HEADQUARTERS.NAME,
                ref STRINGS.BUILDINGS.PREFABS.HEADQUARTERS.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.TILE",
                "Vách Đất Gia Cố",
                "Vách hầm gia cố giúp chống sạt lở và phân chia các tầng địa đạo.",
                ref STRINGS.BUILDINGS.PREFABS.TILE.NAME,
                ref STRINGS.BUILDINGS.PREFABS.TILE.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.FARMTILE",
                "Luống Trồng Khoai Mì",
                "Luống đất canh tác dưới lòng hầm dùng trồng cây lương thực.",
                ref STRINGS.BUILDINGS.PREFABS.FARMTILE.NAME,
                ref STRINGS.BUILDINGS.PREFABS.FARMTILE.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.MESHTILE",
                "Sàn Thoát Nước Tre Nứa",
                "Sàn nan tre cho phép không khí và nước thải thoát xuống rãnh ngầm.",
                ref STRINGS.BUILDINGS.PREFABS.MESHTILE.NAME,
                ref STRINGS.BUILDINGS.PREFABS.MESHTILE.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.LADDER",
                "Thang Tre Địa Đạo",
                "Thang tre gọn nhẹ nối liền các tầng hầm sâu trong địa đạo.",
                ref STRINGS.BUILDINGS.PREFABS.LADDER.NAME,
                ref STRINGS.BUILDINGS.PREFABS.LADDER.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.DOOR",
                "Cửa Sập Ngụy Trang",
                "Cửa gỗ ngụy trang ngăn cách các khu vực hầm mà vẫn đi lại nhanh chóng.",
                ref STRINGS.BUILDINGS.PREFABS.DOOR.NAME,
                ref STRINGS.BUILDINGS.PREFABS.DOOR.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.MANUALPRESSUREDOOR",
                "Cửa Hầm Chống Khí Độc",
                "Cửa sập kín khí giúp cô lập tầng hầm khi có khói độc hoặc ngập nước.",
                ref STRINGS.BUILDINGS.PREFABS.MANUALPRESSUREDOOR.NAME,
                ref STRINGS.BUILDINGS.PREFABS.MANUALPRESSUREDOOR.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.ALGAEHABITAT",
                "Ụ Mối Thông Hơi Ngụy Trang",
                "Hệ thống thông khí ngụy trang giống ụ mối tự nhiên, giúp đưa không khí sạch xuống tầng hầm bí mật.",
                ref STRINGS.BUILDINGS.PREFABS.ALGAEHABITAT.NAME,
                ref STRINGS.BUILDINGS.PREFABS.ALGAEHABITAT.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.MINERALDEOXIDIZER",
                "Máy Tạo Dưỡng Khí Địa Đạo",
                "Thiết bị sinh oxy dã chiến cung cấp dưỡng khí cho các nhánh hầm sâu.",
                ref STRINGS.BUILDINGS.PREFABS.MINERALDEOXIDIZER.NAME,
                ref STRINGS.BUILDINGS.PREFABS.MINERALDEOXIDIZER.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.GASVENT",
                "Ống Thông Hơi Ụ Mối",
                "Cửa xả dẫn khí sạch từ ống thông hơi vào các phòng hầm.",
                ref STRINGS.BUILDINGS.PREFABS.GASVENT.NAME,
                ref STRINGS.BUILDINGS.PREFABS.GASVENT.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.MANUALGENERATOR",
                "Máy Phát Điện Đạp Chân Dã Chiến",
                "Cơ cấu quay tay/đạp chân tự chế tận dụng sức người để thắp sáng và vận hành thiết bị trong địa đạo.",
                ref STRINGS.BUILDINGS.PREFABS.MANUALGENERATOR.NAME,
                ref STRINGS.BUILDINGS.PREFABS.MANUALGENERATOR.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.RATIONBOX",
                "Hầm Chứa Lương Thực Bí Mật",
                "Kho dự trữ lương thực được đào sâu và gia cố cẩn mật để tránh hư hỏng và bị phát hiện.",
                ref STRINGS.BUILDINGS.PREFABS.RATIONBOX.NAME,
                ref STRINGS.BUILDINGS.PREFABS.RATIONBOX.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.STORAGELOCKER",
                "Kho Hầm Vật Tư",
                "Ngăn hầm chứa vật liệu xây dựng, khoáng sản và công cụ tác chiến.",
                ref STRINGS.BUILDINGS.PREFABS.STORAGELOCKER.NAME,
                ref STRINGS.BUILDINGS.PREFABS.STORAGELOCKER.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.BED",
                "Võng Dã Chiến Trong Hầm",
                "Chiếc võng mắc gọn trong ngách hầm đất, giúp chiến sĩ nghỉ ngơi hồi phục thể lực giữa các ca đào.",
                ref STRINGS.BUILDINGS.PREFABS.BED.NAME,
                ref STRINGS.BUILDINGS.PREFABS.BED.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.OUTHOUSE",
                "Hầm Vệ Sinh Dã Chiến",
                "Công trình vệ sinh kín đáo dưới lòng đất dùng đất thịt để ủ phân vi sinh.",
                ref STRINGS.BUILDINGS.PREFABS.OUTHOUSE.NAME,
                ref STRINGS.BUILDINGS.PREFABS.OUTHOUSE.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.WASHBASIN",
                "Chậu Rửa Nước Giếng",
                "Chậu rửa tay dã chiến giữ vệ sinh và phòng dịch bệnh trong điều kiện hầm kín.",
                ref STRINGS.BUILDINGS.PREFABS.WASHBASIN.NAME,
                ref STRINGS.BUILDINGS.PREFABS.WASHBASIN.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.RESEARCHCENTER",
                "Bàn Tác Chiến Kỹ Thuật",
                "Bàn bản đồ và nghiên cứu kỹ thuật đào hầm, thông gió và lọc nước.",
                ref STRINGS.BUILDINGS.PREFABS.RESEARCHCENTER.NAME,
                ref STRINGS.BUILDINGS.PREFABS.RESEARCHCENTER.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.COOKINGSTATION",
                "Bếp Hoàng Cầm Dã Chiến",
                "Bếp đào ngầm dẫn khói tản nhiệt dưới lớp đất ẩm, giúp nấu ăn không lộ dấu vết và ít tỏa nhiệt.",
                ref STRINGS.BUILDINGS.PREFABS.COOKINGSTATION.NAME,
                ref STRINGS.BUILDINGS.PREFABS.COOKINGSTATION.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.GOURMETCOOKINGSTATION",
                "Bếp Hoàng Cầm Cải Tiến",
                "Bếp Hoàng Cầm nâng cấp nhiều ngăn tản nhiệt, chế biến khẩu phần dinh dưỡng cho toàn đơn vị.",
                ref STRINGS.BUILDINGS.PREFABS.GOURMETCOOKINGSTATION.NAME,
                ref STRINGS.BUILDINGS.PREFABS.GOURMETCOOKINGSTATION.DESC);

            SetNamedDesc("STRINGS.BUILDINGS.PREFABS.DININGTABLE",
                "Bàn Sinh Hoạt Tổ Đội",
                "Nơi các chiến sĩ quây quần dùng bữa và trao đổi kế hoạch đào hầm.",
                ref STRINGS.BUILDINGS.PREFABS.DININGTABLE.NAME,
                ref STRINGS.BUILDINGS.PREFABS.DININGTABLE.DESC);
        }

        private static void SetWorld(string keyPrefix, string name, string description, ref LocString nameField, ref LocString descField)
        {
            Strings.Add($"{keyPrefix}.NAME", name);
            Strings.Add($"{keyPrefix}.DESCRIPTION", description);
            nameField = name;
            descField = description;
        }

        private static void SetNamedDesc(string keyPrefix, string name, string desc, ref LocString nameField, ref LocString descField)
        {
            Strings.Add($"{keyPrefix}.NAME", name);
            Strings.Add($"{keyPrefix}.DESC", desc);
            nameField = name;
            descField = desc;
        }
    }
}
