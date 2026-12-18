# Apple Harvest – The Magical Orchard

Đồ án Unity 2D của A Phiên cho Windows PC, khung hình 16:9, mục tiêu 1920 × 1080. [GDD V2.0](Apple_Harvest_Magical_Orchard_GDD_V2.docx) là đặc tả chính thức. V2 được ưu tiên khi có khác biệt với V1.

**Mốc 3/15 · Nhân vật.** Mở Gameplay, bấm Play và nhấp vào cửa sổ Game để điều khiển. Táo rơi thuộc mốc 4.

## Mở và kiểm tra trong Unity

1. Trong Unity Hub, mở thư mục chứa `Assets`, `Packages` và `ProjectSettings` bằng Editor **6000.6.2f1**. Đợi Unity nhập tài nguyên và biên dịch xong.
2. Nếu Editor đang mở, chọn Assets → Refresh và chờ nhập xong. Mở `Assets/Scenes/Gameplay.unity` trong Project. SampleScene vẫn là bản mẫu gốc.
3. Chọn Game View 16:9 hoặc 1920 × 1080. Trong Scene View bật Gizmos để xem chín vòng tròn xanh dưới tán và hai đường đánh dấu mặt đất, vùng thu hồi.
4. Chọn **Apple Harvest → Validate Spring Map**. Xem kết quả trong Window → General → Console. Thông báo thành công bắt đầu bằng `Spring map PASS`.
5. Các prefab đã được đặt sẵn. Xem [hướng dẫn Inspector](ARCHITECTURE.md) trước khi sửa. Giữ nguyên Input System Package (New).

## Chạy thử và trình bày mốc 3

1. Giữ A/D hoặc ←/→ để đi. Thả phím rồi nhấn Space để lướt theo hướng nhìn. Thử lại trước và sau 3 giây để so sánh. Lướt sát mép sẽ dừng sớm.
2. Trong Hierarchy, chọn Player. Trong Inspector, mở menu ⋮ của **Player Health** rồi chọn **Test Damage** khi đang Play. Quan sát Current HP từ 3 xuống 2 và nhân vật đổi màu đỏ. Trong 1 giây đó, gọi lại sẽ không mất máu.
3. Khi HP bằng 0, nhân vật dừng. Dừng Play và bấm Play lại để thử từ đầu. Màn hình Game Over và HUD thuộc mốc 5.
4. Bật Gizmos trong Scene View. Chọn Player → Basket và Player → HurtCollider để xem hai vùng va chạm. Để xem rõ, dùng Edit Collider và thoát công cụ sau khi xem.

### Có thể giải thích trước lớp như sau

“Em dùng Update để đọc phím ở mỗi khung hình. Phím trái cho hướng −1, phím phải cho hướng 1. Trong FixedUpdate, em nhân hướng với tốc độ và thời gian một bước vật lý để tính quãng đường. Em dùng Mathf.Clamp để giữ cả giỏ trong màn hình. Khi lướt, nhân vật đi nhanh hơn trong 0,18 giây. Em lưu thời điểm được phép lướt tiếp và thời điểm được phép mất máu tiếp theo bằng hai biến riêng.”

Xem [PlayerController](Assets/Scripts/Player/PlayerController.cs) và [PlayerHealth](Assets/Scripts/Player/PlayerHealth.cs).

## Tài liệu dự án

- [Luật chơi và phạm vi MVP](GAME_DESIGN.md)
- [Kiến trúc và hướng dẫn Inspector cho mốc 2](ARCHITECTURE.md)
- [Tiến độ 15 mốc](PROJECT_PROGRESS.md)
- [Kết quả kiểm tra](TEST_REPORT.md)
- [Nguồn tài nguyên](ASSET_CREDITS.md)
