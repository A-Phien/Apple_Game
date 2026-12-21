# Tiến độ Apple Harvest

**21/12/2026 · Mốc 12/15** — Đã thêm menu, trang bị, lưu JSON và kỷ lục. Xem [báo cáo kiểm thử](TEST_REPORT.md). Chờ xác nhận trước khi triển khai mốc 13.

| Mốc | Đầu ra cần nghiệm thu | Trạng thái |
|---|---|---|
| 1 | Dự án mở được, xác định phạm vi, tài liệu nền và kế hoạch tài nguyên tạm | Hoàn thành |
| 2 | Vườn xuân 16:9, ba cây, điểm sinh, biên và nhân vật tạm | Hoàn thành |
| 3 | Di chuyển, giỏ, HP, Dash và giới hạn biên | Hoàn thành |
| 4 | Sinh vật phẩm, hứng và bỏ lỡ đúng một lần | Hoàn thành |
| 5 | Thu hoạch 60 giây, HUD, pause, thua và chơi lại | Hoàn thành |
| 6 | Boss 1000 HP, mana, R, đạn và chiến thắng | Hoàn thành |
| 7 | Apple Rain và Root Strike có cảnh báo, né được | Hoàn thành |
| 8 | XP và chọn thẻ, chơi trọn MVP mùa xuân | Hoàn thành |
| 9 | Q, E, 20 nâng cấp, vật phẩm hỗ trợ | Hoàn thành |
| 10 | Bão, khiên, táo ánh sáng, ba trạng thái Boss | Hoàn thành |
| 11 | Bốn mùa, thời tiết, biến thể Boss, kết thúc chiến dịch | Hoàn thành |
| 12 | Menu, cửa hàng, trang bị, lưu thưởng và kỷ lục | Hoàn thành |
| 13 | Hình ảnh, hoạt ảnh, âm thanh và hiệu ứng | Chưa làm |
| 14 | Kiểm thử hồi quy, cân bằng và đo hiệu năng | Chưa làm |
| 15 | Bản Windows, mã nguồn, báo cáo, video và slide | Chưa làm |

## Bàn giao mốc 12

Mở MainMenu trước Gameplay. Xem [cửa hàng](Docs/M12/M12Shop.png), [cài đặt](Docs/M12/M12Settings.png) và [cách trình bày](README.md). Chưa triển khai mốc 13.

## Bàn giao mốc 11

Chiến dịch từ xuân đến đông trong Gameplay, mỗi mùa có cấu hình, hình ảnh và Boss riêng. Xem [ảnh và cách thử](README.md). Mốc 12 sẽ thêm menu và lưu dữ liệu khi được duyệt.

## Bàn giao mốc 10

Boss mùa xuân có ba trạng thái và bốn kỹ năng. Đã mở thẻ Ánh sáng rực. Có dữ liệu cho bốn Boss, chưa triển khai chuyển mùa. Xem [cách thử và câu hỏi ôn tập](README.md).

## Bàn giao mốc 9

Q, E hoạt động trong thu hoạch và trận Boss. [Hướng dẫn thử vật phẩm](README.md). Thẻ Ánh sáng rực chờ khiên Boss ở mốc 10. Mốc 11 sẽ bật vật phẩm theo mùa và hồi Khiên phép lúc chuyển mùa.

## Bàn giao mốc 8

Đã nối XP từ thu hoạch đến Boss, chọn thẻ và đặt lại khi chơi lại. Xem [ảnh chọn thẻ](Docs/M8/M8Cards.png) và [hướng dẫn chạy thử](README.md). Chưa triển khai Q, E và các thẻ còn lại.

## Bàn giao mốc 7

Thêm BossController, RootStrike và prefab vùng nguy hiểm. Dùng lại nhóm vật phẩm và cơ chế miễn sát thương. Xem [mưa táo](Docs/M7/M7Rain.png), [vùng báo đỏ](Docs/M7/M7Warning.png), [né bằng Dash](Docs/M7/M7Dodge.png). Mốc 8 sẽ thêm XP, lên cấp và chọn thẻ.

## Bàn giao mốc 6

Gameplay dùng chung camera, người chơi và nhóm vật phẩm cho hai giai đoạn. Bổ sung hai prefab, bốn script và trọng số vật phẩm khi đánh Boss. Xem [cảnh báo](Docs/M6/M6Intro.png), [đầy mana](Docs/M6/M6Ready.png), [đạn bay](Docs/M6/M6Flying.png) và [chiến thắng](Docs/M6/M6Victory.png). Mốc 7 mới có Apple Rain và Root Strike.

## Bàn giao mốc 5

Thêm GameManager, Canvas và EventSystem vào Gameplay. Hai script mới điều phối trạng thái và hiển thị HUD. PlayerController cung cấp thời gian hồi Lướt. Dùng TextMesh Pro cho giao diện tiếng Việt. [Ảnh gameplay](Docs/M5/HUD.png), [tạm dừng](Docs/M5/Pause.png), [xác nhận](Docs/M5/Confirm.png), [hết máu](Docs/M5/GameOver.png), [hết giờ](Docs/M5/Clear.png). Mốc 6 sẽ thay bảng hoàn tất thu hoạch bằng chuyển cảnh sang Boss.

## Bàn giao mốc 4

Gameplay đã có Harvest và trigger thu hồi. Thêm 4 script, 6 asset dữ liệu, 1 prefab dùng chung và 1 ảnh chứa 6 sprite. Xem [cách chơi](README.md) và [cấu hình Inspector](ARCHITECTURE.md). Mốc 5 sẽ thêm đồng hồ 60 giây, giao diện, tạm dừng, kết quả thua và chơi lại.

## Bàn giao mốc 3

Player.prefab đã có Rigidbody2D, PlayerController, PlayerHealth và hai trigger. TagManager thêm PlayerHurt và Catch. Gameplay dùng lại instance prefab nên không cần sửa scene. Xem [cách trình bày và thử phím](README.md) và [Inspector](ARCHITECTURE.md). Mốc 4 sẽ thêm vật phẩm và xử lý hứng hoặc bỏ lỡ.

## Bàn giao mốc 1

Sáu tệp ở thư mục gốc gồm README.md, GAME_DESIGN.md, ARCHITECTURE.md, PROJECT_PROGRESS.md, TEST_REPORT.md và ASSET_CREDITS.md. Giữ nguyên thiết kế và cấu hình gameplay trong GDD. Không đổi tên sản phẩm Unity hiện có (Apple_Game).

Ngày 18/12/2026, đã khởi tạo kho Git cục bộ riêng tại Apple_Game trên nhánh main để lưu mốc 1. Giữ nguyên kho D:/ và cấu hình tin cậy của máy. Theo dõi Assets cùng các tệp .meta, Packages, ProjectSettings, GDD và tài liệu dự án. Loại trừ bộ nhớ đệm, log, cấu hình cá nhân và bản build. Chưa kết nối kho từ xa.

## Bàn giao mốc 2

Gameplay là scene đầu trong danh sách build, SampleScene được giữ nguyên và tắt trong danh sách. Có 4 PNG, 2 prefab, 9 điểm sinh, biên và vùng thu hồi tạm. Đã thêm Sorting Layer và công cụ kiểm tra Editor. Xem [ảnh camera](Docs/Spring.png) và [Inspector](ARCHITECTURE.md). Mốc 3 sẽ thêm di chuyển, Dash, HP và collider khi được duyệt.
