# Apple Harvest – The Magical Orchard

Đồ án Unity 2D của A Phiên cho Windows PC, khung hình 16:9, mục tiêu 1920 × 1080. [GDD V2.0](Apple_Harvest_Magical_Orchard_GDD_V2.docx) là đặc tả chính thức. V2 được ưu tiên khi có khác biệt với V1.

**Mốc 1/15 · Chuẩn bị.** Dự án hiện có scene mẫu. Chưa có vòng chơi, nhân vật hay Boss. Các phím dưới đây mô tả thiết kế dự kiến.

## Mở và kiểm tra trong Unity

1. Trong Unity Hub, mở thư mục chứa `Assets`, `Packages` và `ProjectSettings` bằng Editor **6000.6.2f1**. Đợi Unity nhập tài nguyên và biên dịch xong.
2. Trong Project, mở `Assets/Scenes/SampleScene.unity`. Chọn **Main Camera** trong Hierarchy. Trong Inspector kiểm tra Transform ở (0, 0, −10), Camera dùng Orthographic, Size 5. Giữ **Global Light 2D** hoạt động.
3. Chọn Game View 16:9 hoặc 1920 × 1080. Mở Window → General → Console để xem lỗi. Bấm Play ở mốc này chỉ để xem scene mẫu. Thoát Play trước khi chỉnh scene.
4. Giữ nguyên Input System Package (New) trong Player Settings. Không cần tạo GameObject, gắn script, tạo Prefab hoặc thay đổi Inspector ở mốc 1.

## Điều khiển dự kiến

A/D hoặc ←/→ di chuyển ngang, Space lướt, Q hút táo, E làm chậm vật phẩm, R bắn phép khi đánh Boss, Esc tạm dừng. Chọn thẻ bằng chuột hoặc 1/2/3.

## Tài liệu dự án

- [Luật chơi và phạm vi MVP](GAME_DESIGN.md)
- [Kiến trúc và hướng dẫn Inspector cho mốc 2](ARCHITECTURE.md)
- [Tiến độ 15 mốc](PROJECT_PROGRESS.md)
- [Kết quả kiểm tra](TEST_REPORT.md)
- [Nguồn tài nguyên](ASSET_CREDITS.md)
