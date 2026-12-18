# Apple Harvest – The Magical Orchard

Đồ án Unity 2D của A Phiên cho Windows PC, khung hình 16:9, mục tiêu 1920 × 1080. [GDD V2.0](Apple_Harvest_Magical_Orchard_GDD_V2.docx) là đặc tả chính thức. V2 được ưu tiên khi có khác biệt với V1.

**Mốc 2/15 · Vườn xuân.** Scene Gameplay có bản đồ tĩnh, nhân vật và giỏ. Di chuyển thuộc mốc 3, táo rơi thuộc mốc 4. Các phím dưới đây mô tả thiết kế dự kiến.

## Mở và kiểm tra trong Unity

1. Trong Unity Hub, mở thư mục chứa `Assets`, `Packages` và `ProjectSettings` bằng Editor **6000.6.2f1**. Đợi Unity nhập tài nguyên và biên dịch xong.
2. Nếu Editor đang mở, chọn Assets → Refresh và chờ nhập xong. Mở `Assets/Scenes/Gameplay.unity` trong Project. SampleScene vẫn là bản mẫu gốc.
3. Chọn Game View 16:9 hoặc 1920 × 1080. Trong Scene View bật Gizmos để xem chín vòng tròn xanh dưới tán và hai đường đánh dấu mặt đất, vùng thu hồi.
4. Chọn **Apple Harvest → Validate Spring Map**. Xem kết quả trong Window → General → Console. Thông báo thành công bắt đầu bằng `Spring map PASS`.
5. Các prefab đã được đặt sẵn. Xem [hướng dẫn Inspector](ARCHITECTURE.md) trước khi sửa. Giữ nguyên Input System Package (New).

## Điều khiển dự kiến

A/D hoặc ←/→ di chuyển ngang, Space lướt, Q hút táo, E làm chậm vật phẩm, R bắn phép khi đánh Boss, Esc tạm dừng. Chọn thẻ bằng chuột hoặc 1/2/3.

## Tài liệu dự án

- [Luật chơi và phạm vi MVP](GAME_DESIGN.md)
- [Kiến trúc và hướng dẫn Inspector cho mốc 2](ARCHITECTURE.md)
- [Tiến độ 15 mốc](PROJECT_PROGRESS.md)
- [Kết quả kiểm tra](TEST_REPORT.md)
- [Nguồn tài nguyên](ASSET_CREDITS.md)
