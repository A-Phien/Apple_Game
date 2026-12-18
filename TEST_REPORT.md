# Báo cáo kiểm thử · 18/12/2026

## Mốc 1 · Unity 6000.6.2f1 trên Windows

Điều kiện chạy Editor ở chế độ nền là không có Editor khác mở cùng dự án. Trong lúc chạy, yêu cầu mở lần thứ hai bị Unity chặn. Phiên kiểm tra đã kết thúc và đã xác minh khóa được giải phóng. Không xóa UnityLockfile.

| ID | Thao tác | Kỳ vọng | Thực tế | Kết quả |
|---|---|---|---|---|
| M1-01 | So sánh dependencies trong manifest.json với packages-lock.json | Phiên bản khớp | 54/54 khớp | PASS |
| M1-02 | Mở project bằng Editor đúng phiên bản với -batchmode -nographics -quit -executeMethod M1Verify.Run | Biên dịch thành công và thoát bình thường | Tundra build success, Unity ghi return code 0 | PASS |
| M1-03 | Dùng EditorSceneManager mở SampleScene, duyệt cả đối tượng inactive, đếm script bị thiếu | Scene tải được, 0 script thiếu | Main Camera và Global Light 2D, 0 script thiếu | PASS |
| M1-04 | Kiểm tra Camera.main và GraphicsSettings.currentRenderPipeline trong Editor | Orthographic, Size 5, có pipeline | UniversalRP, camera ở (0, 0, −10), đúng loại và kích thước | PASS |
| M1-05 | Chạy git status và xác định thư mục gốc | Đọc được trạng thái | Git báo dubious ownership tại D:/, chưa xác minh thay đổi bằng Git | FAIL |
| M1-05 · kiểm tra lại 18/12/2026 | Chạy git rev-parse --show-toplevel, git status và git check-ignore sau khi tạo kho riêng | Git nhận đúng dự án, bỏ qua tệp sinh tự động | Đúng Apple_Game trên main, không bỏ sót tệp trong Assets, Packages và ProjectSettings | PASS |
| T01–T14 | Các kịch bản gameplay, Play Mode, build và hiệu năng theo mục 22 GDD | Đối chiếu khi có chức năng tương ứng | Chưa triển khai | NOT RUN |

Log cục bộ ở [Logs/M1Verify.log](Logs/M1Verify.log). Mã kiểm tra tạm đã chuyển khỏi Assets sang [Logs/M1VerifyEditor](Logs/M1VerifyEditor/M1Verify.cs) sau khi Editor thoát. Kiểm tra không dùng GPU nên chưa xác minh hình ảnh Game View. Chưa chạy bộ Unity Test Runner. Mốc 2 sẽ kiểm tra hiển thị vườn xuân.
