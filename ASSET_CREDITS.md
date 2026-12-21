# Nguồn tài nguyên

## Mốc 12 · 21/12/2026

Assets/Art/Menu/Orchard.png và Outfits.png là ảnh tạm tạo bằng công cụ tạo ảnh OpenAI từ Farmer.png của dự án. Cửa hàng dùng lại các biểu tượng và giỏ có sẵn. OrchardTheme.wav là giai điệu tạm dài 24 giây, Pick.wav là âm bấm hai nốt. Cả hai được tổng hợp bằng sóng sin từ mã tự viết. Ảnh trong Docs/M12 chụp từ Play Mode với hồ sơ thử riêng.

## Mốc 11 · 21/12/2026

Dùng công cụ tạo ảnh OpenAI với các ảnh tham chiếu trong dự án Valley.png, Tree.png và DarkTree.png. Ba file tạm trong Assets/Art/Seasons gồm Valleys.png, Trees.png, Bosses.png. Unity tách mỗi file thành ba sprite cho hè, thu và đông. Tia sét dùng Line Renderer. Ảnh Docs/M11 chụp trong Unity Play Mode với dữ liệu thử.

## Mốc 10 · 21/12/2026

Khiên tím và táo ánh sáng dùng lại sprite Shield và Radiance trong SkillIcons.png của mốc 9. Quầng sáng dùng lại Purification.png, HUD dùng Round và Orchard. Ảnh Docs/M10 chụp từ Play Mode với dữ liệu thử.

## Mốc 9 · 21/12/2026

Assets/Art/UI/SkillIcons.png được tạo từ mô tả bằng chữ với công cụ tạo ảnh OpenAI. Unity tách 12 sprite cho thẻ. Nam châm, đồng hồ và khiên được dùng lại cho HUD hoặc vật phẩm. Vòng hút dùng Line Renderer. Ảnh trong Docs/M9 chụp từ Play Mode với dữ liệu thử.

## Mốc 8 · 21/12/2026

Assets/Art/UI/UpgradeIcons.png là ảnh tạm tạo bằng công cụ tạo ảnh OpenAI từ mô tả bằng chữ. Unity tách thành tám sprite. Giao diện dùng lại Orchard, Round và Solid. Các ảnh Docs/M8 chụp từ Unity Play Mode với dữ liệu thử.

## Mốc 7 · 21/12/2026

Sprite `Assets/Art/Bosses/RootStrike.png` được tạo riêng bằng công cụ tạo ảnh OpenAI từ mô tả bằng chữ. Cảnh báo trên tán dùng lại Purification, vùng đỏ dùng Solid, bảng thông báo dùng font Orchard và khung Round. Không thêm âm thanh.

## Mốc 6 · 19/12/2026

- `Assets/Art/Bosses/DarkTree.png` là sprite nền trong suốt tạo cho dự án bằng công cụ tạo ảnh OpenAI từ mô tả bằng chữ.
- `Assets/Art/Bosses/Purification.png` là ánh sáng hình sao dựng bằng công thức trong Unity, dùng cho giỏ và đạn. `Assets/Art/UI/Solid.png` là ô trắng dùng tô thanh máu và mana. Giao diện dùng lại font và khung mốc 5. Nền Valley đổi màu bằng SpriteRenderer.

## Mốc 5 · 19/12/2026

- Unity uGUI 2.6.0 cung cấp tài nguyên TextMesh Pro trong `Assets/TextMesh Pro`. Font Liberation Sans đi kèm [giấy phép SIL Open Font License](Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt).
- `Assets/Art/UI/Orchard.asset` là atlas TextMesh Pro tạo từ Liberation Sans, gồm chữ tiếng Việt. `Round.png` là mặt nạ tròn dựng bằng công thức khoảng cách trong Unity để tạo các khung bo góc.
- HUD dùng lại Heart và GoldenApple của mốc 4. Ảnh minh họa được chụp trong Play Mode với dữ liệu kiểm thử.

Mốc 4 dùng `Assets/Art/Items/SpringItems.png` do công cụ tạo ảnh OpenAI tạo cho dự án ngày 18/12/2026. Unity tách ảnh nền trong suốt thành 6 sprite theo lưới 3 × 2, mỗi ô 512 × 512, 720 pixel/đơn vị để phần hình nhìn thấy rộng khoảng nửa đơn vị. [Ảnh kiểm tra](Docs/ItemsPreview.png) do camera Unity chụp với sáu vật phẩm được đặt cùng lúc để đối chiếu.

Mốc 3 dùng lại Farmer và Basket của mốc 2. Màu đỏ khi mất máu được tạo bằng SpriteRenderer.color. Không thêm ảnh hoặc âm thanh mới.

| Tài nguyên | Nguồn | Trạng thái |
|---|---|---|
| Apple_Harvest_Magical_Orchard_GDD_V2.docx | A Phiên, tài liệu dự án | Sơ đồ tham khảo trong Word, chưa nhập làm sprite |
| Assets/Welcome, Assets/Settings, SampleScene | Mẫu Unity 2D có sẵn trong dự án | Giữ nguyên ở mốc 1 |

## Mốc 2 · 18/12/2026

Bốn ảnh PNG trong `Assets/Art/Spring` được tạo riêng cho dự án bằng công cụ tạo ảnh OpenAI theo mô tả bằng chữ, dùng làm đồ họa tạm. Không dùng ảnh tải ngoài. Valley là phong cảnh có sẵn đường đất và hoa tiền cảnh. Tree là cây táo nở hoa, dùng chung cho ba cây. Farmer và Basket là hai sprite độc lập, nền trong suốt. Kích thước hiển thị và hướng cây được chỉnh trong Unity, giữ nguyên PNG nguồn.
