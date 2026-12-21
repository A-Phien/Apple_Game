# Luật chơi · GDD V2.0

## Mốc 12 · Trang bị và phần thưởng

Người chơi bắt đầu với 0 xu, nông dân cơ bản, giỏ tre và trang phục cổ điển. Mỗi nhóm chọn một món. Mở khóa chỉ trừ tiền một lần. Có thể đổi lại miễn phí từ cửa hàng.

| Nhóm | Món | Giá | Hiệu lực |
|---|---|---:|---|
| Nhân vật | Nhanh nhẹn | 200 | +10% tốc độ |
| Nhân vật | Bền bỉ | 250 | +1 HP tối đa, giới hạn 5 |
| Giỏ | Giỏ rộng | 100 | +10% vùng hứng |
| Giỏ | Giỏ ma thuật | 180 | +10% mana táo tốt |
| Trang phục | Hoa xuân | 80 | Đổi ngoại hình |
| Trang phục | Tuyết đông | 120 | Đổi ngoại hình |

Điểm chia 100 lấy phần nguyên, cộng 20 xu cho mỗi Boss đã hạ và 50 xu nếu thắng. Ví dụ 3.200 điểm với 2 Boss và thua được 72 xu. Chỉ kết thúc bằng chiến thắng hoặc hết HP mới ghi thưởng và kỷ lục. Chơi lại hay về menu giữa ván cần xác nhận và không có thưởng.

## Mốc 11 · Chiến dịch bốn mùa

Mỗi mùa thu hoạch 60 giây. Hạ Boss nhận 500, 1.000, 1.500 hoặc 2.000 điểm tùy mùa và hồi 1 HP trong giới hạn. Sau 2 giây hiện kết quả, đổi vườn hoặc thắng nếu vừa hạ Boss đông. Giữ điểm, XP, cấp, combo và hạng thẻ. Dọn đạn, vật phẩm, đòn đang chạy và mana. Hồi Khiên phép nếu đã chọn. Đầu mùa mới có thể dùng lại các kỹ năng.

- Xuân có gió nhẹ 0,35 đơn vị/giây, thông báo trước khi đổi hướng 1 giây, đổi mỗi 6 giây. Bão Boss tạm thay thế gió nhẹ.
- Hè mở Magnet và Slow cho các mùa còn lại. Sét báo trước 1,2 giây, vùng sát thương hoạt động 0,35 giây theo chu kỳ 12 giây. Trong trận Boss chỉ có đòn sét của Boss.
- Thu tăng trọng số táo vàng lên 1,5 lần và thả thêm một quả đỏ, một quả xanh mỗi 10 giây trong lúc thu hoạch.
- Đông tăng tốc 8 và giảm tốc 6 đơn vị/giây² khi chạy trên băng. Giữ quán tính trong trận Boss.

## Mốc 10 · Boss mùa xuân

| Máu | Trạng thái | Đòn và thời gian nghỉ |
|---|---|---|
| Trên 70% | Bình tĩnh | Mưa táo, rễ cây. Nghỉ 4 giây |
| Trên 40% đến 70% | Tức giận | Bão, mưa táo, rễ cây. Nghỉ 3 giây |
| Từ 40% trở xuống | Cuồng nộ | Khiên một lần, sau đó rễ cây, bão, mưa táo. Nghỉ 2,5 giây |

Boss kết thúc đòn hiện tại và khoảng nghỉ trước khi chuyển trạng thái. Bão báo hướng trước 0,8 giây rồi đẩy vật phẩm ngang 1,2 đơn vị/giây trong 4 giây. E giảm cả độ lệch ngang. Khiên báo trước 1 giây, khóa R và chặn sát thương cho đến khi nhận đủ 3 điểm ánh sáng.

Táo ánh sáng đầu tiên xuất hiện khi bật khiên. Mỗi 1,2 giây thử thả thêm nếu đang rơi dưới 2 quả. Vật phẩm thường vẫn xuất hiện. Hứng một quả được 15 điểm, 15 XP, 0 mana và 1 điểm phá khiên, hoặc 2 điểm phá khiên nếu có Ánh sáng rực. Bỏ lỡ không mất máu hay combo. Phá khiên dọn táo ánh sáng còn dư.

Dữ liệu thử cho mùa thu tăng 2 vật phẩm mỗi đợt mưa và đặt sức gió 1,5 đơn vị/giây. Các giá trị biến thể cần cân bằng khi làm mốc 11.

## Mốc 9 · Kỹ năng và 12 thẻ bổ sung

Q hút táo tốt trong bán kính 2,5 đơn vị về giỏ trong 3 giây, hồi 12 giây. E giảm một nửa tốc độ vật phẩm trong 3 giây, hồi 15 giây. Vật phẩm Magnet và Slow kích hoạt hiệu ứng tương ứng 5 giây, không tốn lượt kỹ năng. Khi trùng hiệu ứng, giữ mốc kết thúc xa hơn. Trọng số thu hoạch/Boss của Slow là 3/2, Magnet là 2/2 từ mùa hè.

| Thẻ | Mỗi hạng | Tối đa |
|---|---|---|
| Dash xa | +15% khoảng lướt | 2 |
| Tầm hút | +20% bán kính | 3 |
| Hút bền | +1 giây Q | 2 |
| Giọt thời gian | +1 giây E | 2 |
| Kho ma lực | +25 mana tối đa, giới hạn 150 | 2 |
| Tiết kiệm phép | Giảm 10 mana mỗi phát R, tối thiểu 60 | 3 |
| Hồi phục | Hồi ngay 1 HP, chỉ hiện khi thiếu máu | 3 |
| Thể lực | +1 HP tối đa và hồi 1 HP, tối đa 5 | 2 |
| Lốc phép | Giảm 15% thời gian hồi Q | 2 |
| Thời gian dừng | Giảm 15% thời gian hồi E | 2 |
| Khiên phép | Chặn một lần mất HP, hồi khi qua mùa từ mốc 11 | 1 |
| Ánh sáng rực | +1 điểm phá khiên mỗi táo ánh sáng, mở khi có khiên Boss | 1 |

## Mốc 8 · Kinh nghiệm và nâng cấp trong ván

Bắt đầu cấp 1, XP bằng 0. Táo đỏ, xanh, vàng lần lượt cho 10, 20, 50 XP trong cả hai pha, độc lập với combo. Ngưỡng đầu là 100, mỗi cấp sau tăng thêm 50. Giữ XP dư và nhận một lượt chọn mỗi cấp.

| Nhóm | Thẻ và tác dụng mỗi hạng | Hạng tối đa |
|---|---|---|
| Thường | Giỏ khổng lồ tăng 15% chiều rộng giỏ, Thần tốc tăng 10% tốc độ, Thở đều giảm 10% hồi Lướt | 3 |
| Thường | Mùa bội thu tăng 10% XP, Điểm thưởng tăng 10% điểm táo tốt | 3 |
| Hiếm | Giỏ tinh khiết tăng 15% mana từ táo tốt, Phép mạnh tăng 25% sát thương R | 3 |
| Sử thi | Song kích tăng 50% sát thương R | 1 |

Mỗi lần rút chọn nhóm theo trọng số 70/25/5 rồi chọn đều trong nhóm. Bỏ nhóm rỗng, thẻ đủ hạng và thẻ đã rút trong lượt. Nếu còn dưới ba thẻ thì hiện hết, nếu không còn thì cộng 100 điểm. Phần trăm cùng chỉ số cộng dồn trên giá trị gốc. Làm tròn xuống sau khi tính thưởng, riêng điểm tính cả combo trước khi làm tròn. Giới hạn tốc độ 12, giỏ 1,6 lần, hồi Lướt tối thiểu 1 giây, sát thương tối đa 300. Lượt lướt và viên đạn đã tạo giữ thông số cũ.

Mốc 7 bắt đầu bằng Apple Rain sau 4 giây chiến đấu. Tán sáng tím trước 0,65 giây, sau đó thêm 5–7 bom và táo hỏng trong 3 giây. Vật phẩm thường tiếp tục rơi. Root Strike lấy vị trí người chơi lúc báo đỏ, vùng rộng 2 đơn vị. Sau 1 giây, rễ gây sát thương trong 0,45 giây. Chạm thân trừ 1 HP và xóa Combo, áp dụng miễn sát thương chung với bom. Dash không tự miễn sát thương.

Hai đòn luân phiên. Boss còn trên 70% máu thì nghỉ 4 giây giữa hai đòn, trên 40% đến 70% nghỉ 3 giây, còn 40% trở xuống nghỉ 2,5 giây. Đổi nhịp sau đòn hiện tại. Bão và khiên thuộc mốc 10.

Mốc 6 thay bảng hoàn tất thu hoạch của mốc 5 bằng Cổ Thụ Hắc Ám. Sau cảnh báo 2 giây, mỗi giây sinh một vật phẩm từ tán Boss. Trọng số đỏ, xanh, vàng, hỏng, bom, tim lần lượt là 45, 23, 8, 10, 8, 2. Bỏ lỡ táo tốt chỉ mất Combo khi đánh Boss. Bom vẫn gây sát thương. R tiêu 100 mana cho một đạn tự tìm mục tiêu, chỉ gây 100 sát thương khi chạm Boss. Hạ Boss thưởng 500 điểm và hồi 1 HP trong giới hạn. Bản một mùa dừng ở chiến thắng mùa xuân. Các đòn chủ động của Boss thuộc mốc 7.

Mốc 5 bắt đầu ngay ở mùa xuân với 60 giây. Đồng hồ chuyển sang màu cam ở 10 giây cuối. Esc tạm dừng hoặc tiếp tục. Nếu hết HP cùng lúc hết giờ, người chơi thua. Khi hết giờ, không tạo thêm vật phẩm, vẫn có thể hứng hoặc bỏ lỡ vật đang rơi tối đa 3 giây. Dọn phần còn lại không phạt. Bảng “Thu hoạch hoàn tất!” tạm kết thúc lượt tại đây, chưa tính chiến thắng mùa hoặc thưởng tiền. Mốc 6 sẽ nối sang giới thiệu Boss.

Mốc 2 hiện thực bố cục mục 5 trong [Gameplay](Assets/Scenes/Gameplay.unity). Chín điểm sinh có X từ −6,68 đến 6,68 và Y từ 2,62 đến 3,18. Chân nhân vật ở Y = −3,8.

Mốc 3 dùng A/D hoặc ←/→ để di chuyển, Space để lướt 3 đơn vị trong 0,18 giây theo hướng nhìn. Thời gian hồi 3 giây tính từ lúc bắt đầu. Lướt không miễn sát thương. Khi mất máu, nhân vật chuyển đỏ trong 1 giây miễn sát thương. Màu đỏ là hiệu ứng tạm để minh họa luật này khi chưa có hoạt ảnh.

Nguồn chi tiết là [GDD V2](Apple_Harvest_Magical_Orchard_GDD_V2.docx), mục 1–15. Các giá trị dưới đây là cấu hình khởi điểm, chưa qua chơi thử.

Mốc 4 áp dụng luật thu hoạch mùa xuân. Đỏ, xanh, vàng, táo hỏng, bom và tim có trọng số 50, 20, 5, 10, 7 và 3 trên tổng 95. Táo xanh rơi nhanh gấp 1,25 lần và bom gấp 1,1 lần tốc độ cơ sở. Combo chỉ nhân điểm táo tốt. Tim giữ nguyên chuỗi. Bỏ lỡ táo tốt trong thời gian miễn sát thương vẫn mất chuỗi. XP và mana mới là dữ liệu cấu hình. Hết HP thì ngừng thả và dọn vật phẩm còn lại.

## Một ván chơi

1. Bắt đầu cấp 1, 3/3 HP, 0 điểm, XP, combo và mana. Thu hoạch 60 giây. Chỉ di chuyển ngang, tốc độ cơ sở 7 đơn vị/giây.
2. Ngừng sinh vật phẩm, chờ tối đa 3 giây rồi dọn phần còn lại không phạt. Báo trước Boss 2 giây.
3. Bắt đầu trận Boss với 0 mana. Hứng táo để nạp mana. R tiêu 100 mana, tạo một đạn tự tìm điểm trúng trên Boss và gây 100 sát thương khi chạm. Thời lượng 60–120 giây là dự kiến.
4. Hạ Boss cộng 500 × số thứ tự mùa, dừng nguy hiểm, hiện kết quả mùa 2 giây và hồi 1 HP có giới hạn. Giữ HP, XP, cấp, điểm và nâng cấp. Đặt lại mana, đòn Boss, khiên và hồi chiêu. Hạ Boss đông khi còn sống để thắng.
5. HP về 0 thì thua, kể cả khi Boss chết cùng lúc. Kết thúc ván mới ghi thưởng một lần. Thoát giữa ván không nhận tiền.

## Vật phẩm và tiến trình

| Vật phẩm | Điểm / XP | Mana khi đánh Boss | Hiệu ứng |
|---|---|---|---|
| Đỏ, xanh, vàng | Mỗi chỉ số lần lượt 10, 20, 50 | 10, 20, 50 | Tăng combo trước khi tính điểm |
| Táo hỏng | −20 / 0 | −20 | Mất combo |
| Bom | 0 / 0 | 0 | Mất 1 HP và combo |
| Tim | 0 / 0 | 0 | Hồi 1 HP trong giới hạn |
| Slow, Magnet | 0 / 0 | 0 | Từ mùa hè, làm chậm hoặc hút táo tốt 5 giây |
| Táo ánh sáng | 15 / 15 | 0 | Chỉ sinh khi có khiên, cộng 1 điểm phá khiên |

Bỏ lỡ táo tốt mất combo ở cả hai giai đoạn, chỉ mất 1 HP khi thu hoạch. Sau khi mất HP được miễn sát thương 1 giây. Bỏ qua vật xấu hoặc vật phẩm hỗ trợ không bị phạt. Điểm và mana không âm.

Combo 1–4, 5–9, 10–19 và từ 20 lần lượt nhân điểm ×1, ×1,5, ×2 và ×3. XP tính riêng. Cần 100 XP cho cấp 2 rồi tăng yêu cầu thêm 50 mỗi cấp. Giữ XP dư, xếp hàng từng lượt chọn. Tạm dừng để chọn 1 trong tối đa 3 thẻ khác nhau còn hợp lệ. Nếu hết thẻ, cộng 100 điểm. Trọng số Common/Rare/Epic là 70/25/5. Xem mục 12 của GDD cho đủ 20 thẻ và giới hạn.

## Từ MVP đến chiến dịch

Mốc 8 phải chơi được mùa xuân từ đầu đến kết quả, có Dash, R, Apple Rain, Root Strike, ít nhất 6 thẻ trong tập nâng cấp, tạm dừng và chơi lại. Mốc 9 bổ sung Q hút trong 3 giây, E giảm một nửa tốc độ vật phẩm trong 3 giây. Hồi chiêu Space/Q/E/R lần lượt là 3/12/15/0,5 giây.

| Mùa | Khoảng sinh thu hoạch / Boss (giây) | Tốc độ rơi | Môi trường | Boss / HP |
|---|---|---|---|---|
| Xuân | 1,4 / 1,0 | ×1 | Gió nhẹ | Hắc Ám / 1000 |
| Hè | 1,2 / 0,9 | ×1,15 | Sét | Lôi Điện / 1200 |
| Thu | 1,05 / 0,85 | ×1,3 | Thêm táo tốt và tăng trọng số vàng | Hoàng Kim / 1400 |
| Đông | 0,9 / 0,8 | ×1,45 | Mặt đất trơn | Băng Giá / 1600 |

Bản đầy đủ đổi hành vi Boss ở 70% và 40% HP. Thêm Magic Storm và Dark Shield theo biến thể. Khiên bật một lần, khóa R và chặn đạn đang bay. Hứng 3 táo ánh sáng để phá khiên ở chỉ số cơ sở. Tắt thời tiết gây sát thương độc lập trong trận Boss.

Tiền cuối ván bằng phần nguyên của điểm chia 100, cộng 20 mỗi Boss và 50 nếu thắng. Lưu tiền, kỷ lục, mở khóa, trang bị và cài đặt. Cấp và thẻ đặt lại mỗi ván. Endless là tùy chọn sau chiến dịch.
