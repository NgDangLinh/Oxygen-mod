# Địa Đạo Củ Chi (`CuChiTunnelsMod`)

Mod cho game **Oxygen Not Included** chuyển đổi bối cảnh sinh tồn lòng đất thành hệ thống địa đạo Củ Chi lịch sử.

## Cấu trúc dự án

```text
Oxygen-mod/
├── CuChiTunnelsMod.csproj        # Project chính (.NET Framework 4.7.1 + Harmony)
├── Directory.Build.props.example # Mẫu cấu hình cục bộ (GameLibsFolder, AutoDeployToGame)
├── mod.yaml                      # Metadata hiển thị trong menu Mods của game
├── mod_info.yaml                 # Phiên bản game hỗ trợ & APIVersion
├── src/
│   ├── Mod.cs                    # Điểm khởi chạy chính (UserMod2)
│   ├── Config/
│   │   └── CuChiConfig.cs        # Các hằng số cân bằng gameplay
│   ├── Localization/
│   │   └── CuChiStrings.cs       # Bản địa hóa tên & mô tả sang bối cảnh Củ Chi
│   ├── Patches/
│   │   └── CuChiSurvivalPatch.cs # Patch tốc độ đào (+20%) và tiêu thụ oxy (-15%)
│   └── Endings/
│       └── CuChiEndingPatch.cs   # Khung điều kiện chiến thắng (đang chờ mở rộng)
├── tests/
│   └── CuChiTunnelsMod.Tests/    # Unit test cho logic tính toán thuần
├── lib/                          # Stub Reference Assemblies để build không cần cài game
├── stubs/                        # Mã nguồn tạo stub (loại trừ khỏi bản build)
└── BuildOutput/CuChiTunnelsMod/  # Sản phẩm build sẵn sàng sử dụng
```

## Build & Tự động Deploy

1. Cài đặt **.NET SDK** (hỗ trợ build `net471`).
2. Chạy lệnh build tại thư mục `Oxygen-mod/`:

```powershell
dotnet build CuChiTunnelsMod.csproj -c Release
```

- Sản phẩm build sẽ được xuất ra `BuildOutput/CuChiTunnelsMod/`.
- Mặc định `AutoDeployToGame=true`: sau khi build xong, MSBuild sẽ tự động copy `CuChiTunnelsMod.dll`, `mod.yaml`, `mod_info.yaml` vào:
  `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\local\CuChiTunnelsMod\`
- Nếu muốn tùy chỉnh đường dẫn cài game hoặc tắt tự động deploy, hãy copy `Directory.Build.props.example` thành `Directory.Build.props` và chỉnh lại giá trị bên trong.

## Chạy Unit Tests

```powershell
dotnet test tests/CuChiTunnelsMod.Tests/CuChiTunnelsMod.Tests.csproj
```
