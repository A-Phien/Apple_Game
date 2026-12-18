# Nguồn tài nguyên

Mốc 4 dùng `Assets/Art/Items/SpringItems.png` do công cụ tạo ảnh OpenAI tạo cho dự án ngày 18/12/2026. Unity tách ảnh nền trong suốt thành 6 sprite theo lưới 3 × 2, mỗi ô 512 × 512, 720 pixel/đơn vị để phần hình nhìn thấy rộng khoảng nửa đơn vị. [Ảnh kiểm tra](Docs/ItemsPreview.png) do camera Unity chụp với sáu vật phẩm được đặt cùng lúc để đối chiếu.

Mốc 3 dùng lại Farmer và Basket của mốc 2. Màu đỏ khi mất máu được tạo bằng SpriteRenderer.color. Không thêm ảnh hoặc âm thanh mới.

| Tài nguyên | Nguồn | Trạng thái |
|---|---|---|
| Apple_Harvest_Magical_Orchard_GDD_V2.docx | A Phiên, tài liệu dự án | Sơ đồ tham khảo trong Word, chưa nhập làm sprite |
| Assets/Welcome, Assets/Settings, SampleScene | Mẫu Unity 2D có sẵn trong dự án | Giữ nguyên ở mốc 1 |

## Mốc 2 · 18/12/2026

Bốn ảnh PNG trong `Assets/Art/Spring` được tạo riêng cho dự án bằng công cụ tạo ảnh OpenAI theo mô tả bằng chữ, dùng làm đồ họa tạm. Không dùng ảnh tải ngoài. Valley là phong cảnh có sẵn đường đất và hoa tiền cảnh. Tree là cây táo nở hoa, dùng chung cho ba cây. Farmer và Basket là hai sprite độc lập, nền trong suốt. Kích thước hiển thị và hướng cây được chỉnh trong Unity, giữ nguyên PNG nguồn.
