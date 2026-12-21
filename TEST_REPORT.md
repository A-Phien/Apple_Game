# Báo cáo kiểm thử

## Mốc 12 · 21/12/2026

Unity 6000.6.2f1 Play Mode trên bản sao, hồ sơ riêng OrchardM12Test_7717886. Spring map PASS. Lượt chính đạt 84 kiểm tra gồm cả tham chiếu và raycast nút. Mở lại bằng tiến trình Unity khác đạt 7 kiểm tra, trong đó có 2 kiểm tra môi trường lặp lại. Mã thử và nhật ký ở Logs/M12Tests.

| Nhóm | Quan sát |
|---|---|
| Menu | MainMenu đứng trước Gameplay. Bấm mở cửa hàng, cài đặt, kỷ lục, bắt đầu, xác nhận, hủy, chơi lại và về menu |
| Lưu | Dữ liệu mặc định, ID sai, số âm, sao lưu trước khi thay tệp, đọc lại bản dự phòng sau khi làm hỏng file thử. Khóa file tạm khiến giao dịch thất bại và giữ nguyên xu |
| Trang bị | Từ chối khi thiếu tiền, mua đủ tiền, không thu lại phí khi chọn. Thử cả hai nhân vật, hai giỏ và hai trang phục. Tốc độ 7,7 với Nhanh nhẹn, 8,4 sau một thẻ Thần tốc |
| Thưởng | 3.200 điểm và 2 Boss được 72 xu. Vượt bốn Boss với 5.000 điểm nhận 180 xu đúng một lần. Về menu giữa ván không nhận thưởng. Ván thua tiếp theo giữ kỷ lục |
| Khởi động lại | Đọc lại xu, trang bị, số Boss, chiến thắng, điểm cao, cấp cao nhất, âm lượng nhạc và chế độ hiển thị |

Dùng xu thử và lệnh Editor để kết thúc nhanh các mùa. Đã kiểm tra giá trị cài đặt, chưa nghe kiểm âm trên máy người chơi, kiểm tra thoát ứng dụng hay chuyển toàn màn hình trong bản Windows.

## Mốc 11 · 21/12/2026

Unity 6000.6.2f1, Play Mode trên bản sao dự án. Spring map PASS. Lần cuối đạt 61/61 điều kiện. Đã đối chiếu SHA-256 của 37 tệp trong Assets. Mã thử và nhật ký cục bộ ở Logs/M11Tests.

| Nhóm | Kết quả |
|---|---|
| Thời tiết | Gió báo trước và đổi chiều. Sét mùa hè dừng khi pause, chỉ gây sát thương trong vùng đang bật. Khi đánh Boss, sét của Boss có cảnh báo riêng. Thu thả thêm 2 táo, trọng số vàng tăng 1,5 lần. Đông trượt, giảm tốc đến dừng, giữ quán tính trong trận Boss |
| Bốn mùa | Kiểm tra lần sinh tự nhiên đầu tiên, tốc độ và chu kỳ mỗi mùa. HP Boss lần lượt 1.000, 1.200, 1.400, 1.600. Đạn R kết liễu cả bốn Boss |
| Chuyển mùa | Thưởng tích lũy 500, 1.500, 3.000, 5.000 khi không cộng điểm táo. Hồi HP, hồi khiên, giữ XP và hạng, dọn đạn và mana, đặt lại kỹ năng. Bảng kết quả 2 giây |
| Kết thúc | Victory chỉ sau mùa đông. Chơi lại về xuân, điểm và XP bằng 0. Hết máu trong mùa xuân thì tắt gió và kết thúc |

Thử tự động bằng bàn phím giả lập. Đã cấp sẵn thẻ, XP, mana, hạ HP Boss còn 100 trước khi đạn chạm, tăng tốc hoặc bỏ qua một phần thu hoạch và tắt sinh thường ở một số bước để đo riêng từng cơ chế. Chưa đo cân bằng bằng ván chơi tay trọn chiến dịch hoặc chạy bản Windows.

## Mốc 10 · 21/12/2026

Unity 6000.6.2f1, Play Mode trên bản sao dự án. Spring map PASS, 35/35 điều kiện đạt. Đối chiếu SHA-256 của 23 tệp Assets. Nhật ký và mã thử cục bộ ở Logs/M10Tests.

- Thử 701, 700, 401 và 400 HP. Qua ngưỡng trong bão vẫn giữ hướng gió và đủ 4 giây, sau đó nghỉ 2,5 giây trước cảnh báo khiên.
- Đo hướng lệch vật phẩm, cảnh báo bão 0,8 giây, tạm dừng, cảnh báo khiên 1 giây. Đạn đã bắn trúng khiên không trừ HP. R khi có khiên không tiêu mana.
- Kiểm tra 1,2 giây giữa hai táo sáng, tối đa 2 quả, bỏ lỡ qua vùng thu hồi không mất HP, thả bù cùng vật phẩm thường, lên cấp trong lúc có khiên.
- Phá khiên sau 3 lần hứng, hoặc 2 lần với Ánh sáng rực. Dọn táo thừa, dùng lại R, kiểm tra rễ và bão sau khiên, chiến thắng, chơi lại và thua trước Boss.

Bài thử điều chỉnh HP và mana, tắt sinh vật phẩm thường ở một số bước, đưa táo đến giỏ và mô phỏng bàn phím. Chưa chơi tay trọn ván, thử bản Windows hoặc triển khai các mùa tiếp theo.

## Mốc 9 · 21/12/2026

Unity 6000.6.2f1, Play Mode trên bản sao dự án. Spring map PASS, 35/35 điều kiện đạt. Đối chiếu SHA-256 của 46 tệp Assets với bản đã thử. Mã và nhật ký thử cục bộ trong Logs/M9Tests.

| Nhóm | Quan sát |
|---|---|
| Q và E | Q hút táo đỏ qua va chạm giỏ, bỏ qua tim, táo hỏng và táo ngoài vùng. E giảm quãng rơi từ 0,5 xuống 0,25 đơn vị trong 0,2 giây. Đồng hồ chạy bình thường |
| Thời gian | Đang hồi không dùng lại được. Pause và bảng chọn thẻ dừng hiệu lực lẫn hồi chiêu. Nâng cấp giữa lúc hồi giữ nguyên thời gian đã tính. Chơi lại xóa hiệu ứng |
| Magnet và Slow | Thả trực tiếp vào giỏ, cả hai có hiệu lực 5 giây. Không nhân đôi hiệu ứng. Thử 3.000 lần bốc khi khóa và 3.000 lần khi mở vật phẩm |
| Thẻ | 20 ID riêng. Khi đầy máu và chưa mở khiên Boss, có 18 thẻ hợp lệ. Thử nâng tối đa được 5 HP, 150 mana, tầm Dash 3,9, bán kính Q 4, hồi Q/E 8,4 và 10,5 giây. Khiên cá nhân chặn một lần |
| Boss | Q/E giữ nguyên mana. R trừ 70 ở hạng tiết kiệm tối đa, sát thương gốc 100. Bật thử điều kiện Ánh sáng rực cho kết quả 2 điểm thay vì 1 |

Thử tự động dùng bàn phím mô phỏng, thả vật phẩm có chủ đích, cấp trực tiếp một số thẻ và tăng tốc qua thời gian chờ. Chưa có khiên Boss hay chuyển mùa để thử tích hợp. Chưa đánh giá cân bằng qua ván chơi tay hoặc chạy bản Windows.

## Mốc 8 · 21/12/2026

Unity 6000.6.2f1, Play Mode trên bản sao dự án. Spring map PASS và 28/28 kiểm tra đạt. Đối chiếu SHA-256 của 33 tệp trong Assets với bản đã thử. Nhật ký và mã thử cục bộ ở Logs/M8Tests.

| Nhóm | Kết quả quan sát |
|---|---|
| XP | Thả táo vàng vào giỏ qua vật lý được 50 XP. Tổng 120 XP cho cấp 2 và dư 20/150. Cộng tiếp 340 được cấp 4, dư 10/250 và chờ hai lượt |
| Rút thẻ | 10.000 lượt không trùng ID trong cùng bộ ba. Thẻ đầu có 6.956 thường, 2.550 hiếm, 494 sử thi |
| Điều khiển | Tạm dừng thường, Esc khi chọn, nút đầu bằng chuột mô phỏng qua raycast, phím 2 và 3, chặn chọn liên tiếp. Đạn đang bay đứng yên khi chọn rồi tiếp tục |
| Hạng tối đa | Giỏ ×1,45, tốc độ 9,1, hồi Lướt 2,1 giây. Táo vàng khi combo 1 cho 65 điểm, 65 XP, 72 mana. Táo hỏng trừ 20 mana. R gây 225 sát thương |
| Kết thúc | Hết 22 hạng được 100 điểm thay thẻ. Thắng Boss và chơi lại trở về cấp 1, 0 XP, hạng 0. Hết máu cùng lúc lên cấp vẫn thua |

Bài thử chủ động cấp XP và mana, tắt sinh vật phẩm ở một số bước, tăng tốc qua phần chờ và áp thẻ trực tiếp để kiểm tra giới hạn. Chưa đánh giá cân bằng bằng một ván chơi tay hoặc chạy bản Windows.

## Mốc 7 · 21/12/2026

Play Mode, Unity 6000.6.2f1 trên bản sao dự án. Lần cuối đạt 31 điều kiện, gồm kiểm tra từng vật phẩm và nút chơi lại. Đã đối chiếu 14 tệp với dự án chính. Nhật ký và mã thử tạm ở Logs/M7Tests.

| Nhóm | Quan sát | Kết quả |
|---|---|---|
| Apple Rain | Không tấn công khi thu hoạch. Cảnh báo đo được 0,66 giây ở bước 0,02 giây. Đợt kiểm tra thả 6 vật xấu trong 3 giây. Đã thử riêng khi bật đồng thời sinh thường | PASS |
| Root Strike | Không gây sát thương lúc báo đỏ. Sau 1 giây, thân chạm rễ mất 1 HP và Combo. Bomb ngay sau đó không trừ thêm. Collider tắt sau khoảng 0,45 giây | PASS |
| Dash | Vùng đánh giữ X = −0,32. Người chơi lướt đến 2,68, vẫn còn 2 HP | PASS |
| Nghỉ giữa đòn | Đã kiểm tra 4 giây, 3 giây tại 700 HP và 2,5 giây tại 400 HP. Đổi HP không cắt ngang đòn đang chạy | PASS |
| Pause và kết thúc | Esc dừng lúc cảnh báo rễ và khi đang mưa. Thắng khi rễ đang bật hoặc đang mưa, chơi lại và thua giữa mưa đều dọn đòn | PASS |

Lần đầu đo đợt mưa kéo dài 3,12 giây. Đã dùng mốc thời gian tính từ đầu đợt. Đã tách vị trí đứng khỏi đường bom để kiểm tra né rễ. Phím được mô phỏng, một số bài thử tắt sinh thường và thay đổi HP Boss trực tiếp. Chưa đánh giá độ khó qua một ván chơi tay hoặc chạy bản build Windows.

## Mốc 6 · 19/12/2026

Unity 6000.6.2f1, Play Mode trong bản sao dự án, Direct3D 11. Lần chạy cuối đạt 30 điều kiện tự động. Đã đối chiếu 35 tệp với dự án chính. Nhật ký và mã thử tạm trong Logs/M6Tests.

| Nhóm | Kết quả quan sát | Trạng thái |
|---|---|---|
| Thu hoạch và chuyển cảnh | Bỏ lỡ táo tốt trừ HP, chưa nạp mana. Ngưng sinh, dọn vật còn lại, cảnh báo khoảng 2 giây, Boss 1000 HP và 8 điểm sinh | PASS |
| Trận Boss | Vật phẩm rơi từ tán mới. Giỏ hứng vàng nhận 50 mana, bỏ lỡ táo chỉ mất Combo. Táo tím trừ 20, kiểm tra giới hạn 0 và 100 | PASS |
| R | Thiếu mana không bắn. Bắn từ X = −7,75, mana về 0 trước khi Boss mất máu. Tạm dừng giữ nguyên vị trí đạn. Nạp đầy rồi bắn quá sớm không bị trừ mana | PASS |
| Sát thương | Lần đầu trúng còn 900 HP. Gọi lại với cùng mã đạn không mất thêm máu. Đủ 10 lần trúng thì hạ Boss | PASS |
| Kết thúc | Cộng 500 điểm, hồi 1 HP, xóa đạn và mana, chơi lại về mùa xuân. Hết HP khi đạn còn bay thì thua và không thưởng | PASS |

Bài thử dùng bàn phím mô phỏng, điều khiển việc sinh vật phẩm và gọi Resolve để tạo các tình huống xác định. Ảnh 1920 × 1080 có sắp sẵn vị trí táo. Chưa chơi trọn ván ngẫu nhiên bằng bàn phím thật hoặc chạy bản build Windows.

## Mốc 5 · 19/12/2026

Unity 6000.6.2f1, Play Mode trên bản sao dự án, Direct3D 11. Lần cuối đạt 32 điều kiện tự động gồm cả các lần kiểm tra liên kết và vùng bấm. Đã đối chiếu 77 tệp với dự án chính. Nhật ký và mã thử cục bộ trong Logs/M5Tests.

| Nội dung | Cách thử và kết quả | Kết quả |
|---|---|---|
| Khởi tạo | Gần 60 giây, 3 HP, 0 điểm. Gọi Resolve 5 táo đỏ, HUD hiện 55 điểm, Combo 5. Có vật phẩm tự rơi | PASS |
| Tạm dừng | Giả lập Esc giữa Dash. Thời gian, vị trí táo, hồi chiêu đứng yên, spawner tắt. Tiếp tục bằng nút và Esc | PASS |
| Nút và xác nhận | Kiểm tra raycast ở tâm nút và gửi sự kiện click. Mở xác nhận, quay lại, chơi tiếp và khởi động lại | PASS |
| Chơi lại | Sau tải lại scene, kiểm tra 3 HP, 0 điểm, đồng hồ, timeScale = 1, nhóm 24 vật phẩm | PASS |
| Hết máu | Gọi TakeDamage ba lần cách nhau hơn một giây. Dừng lượt, dọn táo, hiển thị kết quả, thử lại được | PASS |
| Hết giờ | Tắt sinh ngẫu nhiên để cô lập đồng hồ, mô phỏng 60 giây, thả một táo chậm. Hết thời gian chờ, dọn táo không trừ HP | PASS |
| Trùng thời điểm | Mất HP cuối ngay trước bước cập nhật hết giờ. Kết quả là hết máu | PASS |

Đã xem ảnh 1920 × 1080. Cảnh lưu dùng Screen Space Overlay. Khi chụp bằng camera, bài thử tạm chuyển Canvas sang Screen Space Camera. Kiểm tra thao tác liên tiếp thực hiện mỗi lần một khung hình sau khi bảng mới hiện. Chưa thử chuột vật lý ở Editor chính hoặc bản build Windows.

## Các mốc ngày 18/12/2026

## Mốc 4 · Thu hoạch

Unity 6000.6.2f1, Play Mode 16:9 trong bản sao dự án. Lần đầu thiếu liên kết dữ liệu khi mở lại scene. Đã nạp lại sáu asset, gắn vào Items, lưu và mở lại. Lần cuối đạt 18/18 kiểm tra. Đã đối chiếu 32 tệp với dự án chính. Nhật ký cục bộ ở Logs/HarvestPlayMode.log. Mã thử tạm ở Logs/M4Tests.

| Nhóm | Cách thử và kết quả | Trạng thái |
|---|---|---|
| Sinh | 24 đối tượng, chưa thả ở 1,3 giây, có vật rơi ở 1,46 giây | PASS |
| Chọn vật và điểm | 9.500 lượt với seed 421 cho 4.958 đỏ, 2.050 xanh, 475 vàng, 1.008 hỏng, 709 bom và 300 tim. Vị trí đúng vùng, không vượt khoảng cách đặt cho hai quả tốt liên tiếp | PASS |
| Hứng | Thả lần lượt đỏ, xanh, vàng qua giỏ bằng cùng một đối tượng. Điểm 10 → 30 → 80. Kiểm tra tốc độ xanh. Táo hỏng còn 60, trừ tiếp dừng ở 0 | PASS |
| Combo | Gọi Resolve cho 20 táo đỏ, kiểm tra từng mức nhân và tổng 345 | PASS |
| Bỏ lỡ | Bom rơi qua vùng thu hồi giữ HP và chuỗi. Táo qua thân rồi chạm vùng thu hồi trừ 1 HP. Bỏ lỡ khi miễn thương chỉ mất chuỗi | PASS |
| Hồi và sát thương | Tim hồi 1, giữ chuỗi. Bom chạm thân hoặc giỏ gây sát thương. HP về 0 dừng sinh và dọn vật đang rơi | PASS |

Đã xem [ảnh 1920 × 1080](Docs/ItemsPreview.png) với sáu loại cùng hiện trong bài thử. Chưa chạy trực tiếp trên cửa sổ Unity chính, chưa kiểm thử bản build hoặc giai đoạn Boss.

## Mốc 3 · Nhân vật

Unity 6000.6.2f1, Gameplay, Play Mode trong bản sao, tỷ lệ 16:9, thời gian mô phỏng 0,02 giây mỗi khung. Vì cửa sổ chạy nền không giữ trạng thái bàn phím, bài thử đặt trạng thái thiết bị ảo bằng InputState.Change trước Update. Gọi TakeDamage và Heal trực tiếp. Đã so khớp 9 tệp gồm scene, prefab, cấu hình layer, script và metadata với dự án chính. Nhật ký cục bộ nằm tại Logs/PlayerPlayMode.log.

| Nhóm | Kiểm tra | Thực tế | Kết quả |
|---|---|---|---|
| M3-01 | 3 HP và hai trigger đúng layer | Catch 7, PlayerHurt 6 | PASS |
| M3-02 | A/D, hai mũi tên, giỏ đổi hướng, biên và trục Y | A đi −1,68 trong 0,24 giây, biên ±7,93, Y = −3,80 | PASS |
| M3-03 | Space đứng yên, hồi chiêu, lướt sát biên, lướt lại | Quãng đường 2,999999 khi đủ chỗ, chặn lần nhấn sớm, lướt lại được sau hồi chiêu | PASS |
| M3-04 | Hai lần mất máu trong Dash, thử lại sau 1 giây, hồi máu và cạn HP | 3 → 2 → 2 → 1, hồi tối đa 3, dừng ở 0 | PASS |
| M3-05 | Phím vật lý trong Editor chính, bom va vào giỏ và thân | Chưa thử trực tiếp, bom thuộc mốc 4 | NOT RUN |

Tổng cộng 14 điều kiện tự động đạt trong lần chạy cuối. Kiểm tra map mốc 2 cũng đạt. Để thử tay, xem README mục Chạy thử và trình bày mốc 3.

## Mốc 2 · Vườn xuân

Chạy Unity 6000.6.2f1 ở chế độ batch trong bản sao dự án để giữ phiên Editor chính mở. Mở lại Gameplay sau khi lưu. Dùng Apple Harvest → Validate Spring Map để chạy lại kiểm tra tại vị trí hiện tại.

| ID | Thao tác và kỳ vọng | Kết quả |
|---|---|---|
| M2-01 | Biên dịch, mở scene, kiểm tra script, sprite, prefab và tham chiếu | PASS |
| M2-02 | Camera Size 5, 3 cây đúng vị trí, 9 điểm sinh trong vùng GDD, mốc biên và Y hợp lệ | PASS |
| M2-03 | Đặt Player tạm ở X = −7,92, 7,92 và 0. Kiểm tra bounds của người và giỏ nằm trong khung | PASS |
| M2-04 | Kiểm tra ánh sáng và [ảnh camera 1920 × 1080](Docs/Spring.png) sau khi mở lại trên Direct3D 11 và 12 | PASS |
| M2-05 | Play Mode, điều khiển, hứng táo và bản build Windows | NOT RUN |

Lần đầu ảnh đen do Global Light 2D chỉ áp dụng cho Default. Đã bổ sung các lớp và kiểm tra ánh sáng. Lần chụp ngay sau khi nhập lại sprite có lỗi hiển thị texture. Sau khi mở lại scene trong hai phiên Editor độc lập, cả hai ảnh đều hiển thị đúng. Chưa kiểm tra trực tiếp phiên Editor đang mở của người dùng.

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
