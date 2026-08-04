# HyperGunner Online Template — Hướng dẫn dự án

Tài liệu này tóm tắt cách mở dự án, cấu trúc thư mục và các điểm cần chú ý khi bảo trì `HyperGunner Online Template`.

## Tổng quan

- **Engine:** Unity `2022.3.62f3` (LTS).
- **Multiplayer:** Photon Fusion.
- **Backend/xác thực/lưu dữ liệu:** Firebase.
- **Kiếm tiền:** AdsKit/Google Ads, Unity IAP và Battle Pass.
- **Render/UI:** Universal Render Pipeline (URP), TextMeshPro, uGUI, UI Toolkit và Visual Scripting.

## Mở dự án

1. Clone repository và mở thư mục gốc bằng Unity Hub.
2. Chọn đúng Unity Editor `2022.3.62f3`; Unity sẽ khôi phục package khi mở lần đầu.
3. Bảo đảm máy có Internet, vì `Packages/manifest.json` tham chiếu package Git `com.coplaydev.unity-mcp`.
4. Kiểm tra lại cấu hình Multiplayer, Firebase, Ads và IAP trước khi build sản phẩm mới.

## Việc cần làm trước khi build

`ProjectSettings/EditorBuildSettings.asset` hiện còn tham chiếu các scene cũ có tiền tố `Assets/BulletHellTemplate/...`. Các scene thực tế nằm tại `Assets/HGO/Res/Scenes/`.

Trong Unity, mở **File > Build Settings** rồi thực hiện:

1. Xóa các mục scene cũ `Assets/BulletHellTemplate/Res/Scenes/...`.
2. Thêm các scene thực tế theo thứ tự khởi chạy mong muốn, thường gồm:
   - `Assets/HGO/Res/Scenes/Login.unity`
   - `Assets/HGO/Res/Scenes/Home.unity`
   - `Assets/HGO/Res/Scenes/MapArena1.unity`
   - `Assets/HGO/Res/Scenes/MapArena2.unity`
   - `Assets/HGO/Res/Scenes/MapArena3.unity`
   - `Assets/HGO/Res/Scenes/MapArena4.unity`
   - `Assets/HGO/Res/Scenes/PVPArenaBR.unity`
   - `Assets/HGO/Res/Scenes/PVPArena2.unity`
3. Đặt `Login.unity` hoặc scene khởi động phù hợp ở vị trí đầu tiên.
4. Chỉ thêm `Assets/HGO/Res/Scenes/MapArena1 2.unity` nếu đây là scene được chủ đích sử dụng; tên có khoảng trắng cho thấy đây có thể là bản sao.

Không nên đưa scene demo của package bên thứ ba (`Assets/AdvancedPlayerPrefsWindow/DemoScene/Main.unity`) vào build phát hành.

## Cấu trúc dự án

| Đường dẫn | Vai trò |
| --- | --- |
| `Assets/HGO/Core/` | Mã runtime chính: gameplay, backend, UI, save, menu, analytics, skill và system. |
| `Assets/HGO/Res/` | Tài nguyên game: scene, prefab, animation, âm thanh, effect, material, skill, UI và dữ liệu. |
| `Assets/HGO/Addons/` | Add-on và thành phần mở rộng đi kèm dự án. |
| `Assets/HGO/Scripts/AI/` | Logic AI. |
| `Assets/HGO/ThirdPartyResources/` | Tài nguyên từ bên thứ ba. |
| `Assets/Photon/Fusion/` | Photon Fusion SDK, ví dụ và cấu hình mạng. |
| `Assets/Plugins/` | Plugin native, gồm cấu hình Firebase cho Android. |
| `Assets/StreamingAssets/` | Tệp cấu hình được đóng gói nguyên trạng, gồm cấu hình Firebase. |
| `Assets/Resources/` | Asset được nạp qua `Resources`, gồm cấu hình AdsKit. |
| `Packages/` | Danh sách package Unity và lock file phụ thuộc. |
| `ProjectSettings/` | Phiên bản Unity, build settings, input, graphics và cấu hình cấp dự án. |

## Các file quan trọng

| File/Thư mục | Mục đích |
| --- | --- |
| `Assets/HGO/Core/GameManager.cs` | Điều phối trạng thái và luồng game cấp cao. |
| `Assets/HGO/Core/GameplayManager.cs` | Quản lý vòng đời gameplay/trận đấu. |
| `Assets/HGO/Core/AuthManager.cs` | Luồng xác thực người chơi. |
| `Assets/HGO/Core/MainMenu/Lobby/FusionLobbyManager.cs` | Lobby, room và kết nối Photon Fusion. |
| `Assets/HGO/Core/DataHandler/BackendManager.cs` | Cổng điều phối truy cập backend. |
| `Assets/HGO/Core/DataHandler/BackendSettings.cs` | Thiết lập backend dùng bởi runtime. |
| `Assets/HGO/Core/Backend/FirebaseManager.cs` | Khởi tạo và điều phối Firebase. |
| `Assets/HGO/Core/GameAdsManager.cs` | Quản lý quảng cáo trong game. |
| `Assets/HGO/Core/IAPManager.cs` | Luồng mua hàng trong ứng dụng. |
| `Assets/HGO/Res/Scenes/` | Các scene Login, Home, Arena và PvP thực tế. |
| `Assets/Photon/Fusion/Resources/PhotonAppSettings.asset` | App ID/cấu hình Photon Fusion. |
| `Assets/Resources/AdsKitSettings.asset` | Thiết lập AdsKit và thông tin xác thực runtime. |
| `Packages/manifest.json` | Nguồn package Unity của dự án. |
| `ProjectSettings/ProjectVersion.txt` | Phiên bản Unity bắt buộc. |
| `ProjectSettings/EditorBuildSettings.asset` | Danh sách scene build; cần cập nhật theo phần trên. |

## Quy trình thay đổi thường gặp

- **Sửa logic game:** bắt đầu từ `Assets/HGO/Core/`, sau đó kiểm tra các prefab/scene liên quan trong `Assets/HGO/Res/`.
- **Thêm map hoặc mode:** tạo scene trong `Assets/HGO/Res/Scenes/`, đăng ký scene trong Build Settings và cập nhật luồng lobby/gameplay nếu cần.
- **Sửa networking:** kiểm tra `FusionLobbyManager.cs`, các network object trong prefab/scene và `PhotonAppSettings.asset`.
- **Sửa đăng nhập hoặc cloud save:** kiểm tra `AuthManager.cs`, `BackendManager.cs`, `FirebaseManager.cs` cùng cấu hình Firebase theo từng nền tảng.
- **Sửa monetization:** kiểm tra `GameAdsManager.cs`, `IAPManager.cs`, `MonetizationManager.cs`, `BattlePassManager.cs` và asset cấu hình tương ứng.

## Bảo mật cấu hình

Repository đang theo dõi một số tệp cấu hình dịch vụ, trong đó có Firebase, AdsKit và Photon. Không sao chép giá trị cấu hình hoặc khóa trong các tệp này vào tài liệu, log, ticket hay ảnh chụp màn hình.

- `Assets/Resources/AdsKitSettings.asset` có thông tin xác thực AdsKit; cần xoay vòng/đổi secret từ dashboard của nhà cung cấp nếu giá trị từng bị lộ ngoài ý muốn.
- Các tệp Firebase dưới `Assets/Plugins/Android/FirebaseApp.androidlib/` và `Assets/StreamingAssets/` cần được giới hạn theo package/bundle ID, SHA certificate, API restriction và môi trường phát hành.
- `Assets/Photon/Fusion/Resources/PhotonAppSettings.asset` chứa định danh ứng dụng Photon; dù app ID không luôn là secret, vẫn nên dùng dashboard Photon để áp dụng quota, vùng và kiểm soát ứng dụng phù hợp.
- Với bản phát hành production, ưu tiên đưa secret thực sự ra khỏi repository, nạp qua hệ thống CI/CD hoặc dịch vụ secret phù hợp. Nếu lịch sử Git từng chứa secret nhạy cảm, hãy xoay vòng trước rồi mới cân nhắc làm sạch lịch sử.

## Kiểm tra trước khi phát hành

1. Mở tất cả scene có trong Build Settings, đặc biệt `Login`, `Home` và các arena.
2. Kiểm tra kết nối Firebase, Photon Fusion, Ads và IAP trên môi trường thử nghiệm.
3. Xác nhận Android/iOS package identifier khớp với cấu hình Firebase và dashboard dịch vụ.
4. Build thử mục tiêu phát hành và kiểm tra log không chứa khóa, token hoặc dữ liệu người dùng.
