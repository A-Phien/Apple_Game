# Apple Harvest – The Magical Orchard

Đồ án Unity 2D của A Phiên cho Windows PC, khung hình 16:9, mục tiêu 1920 × 1080. [GDD V2.0](Apple_Harvest_Magical_Orchard_GDD_V2.docx) là đặc tả chính thức. V2 được ưu tiên khi có khác biệt với V1.

**Mốc 12/15 · Menu và lưu game.** Mở MainMenu, bấm Play rồi chọn Bắt đầu. Hứng táo và hạ lần lượt bốn Cổ Thụ để chiến thắng.

## Mở và kiểm tra trong Unity

1. Trong Unity Hub, mở thư mục chứa `Assets`, `Packages` và `ProjectSettings` bằng Editor **6000.6.2f1**. Đợi Unity nhập tài nguyên và biên dịch xong.
2. Nếu Editor đang mở, chọn Assets → Refresh và chờ nhập xong. Mở `Assets/Scenes/MainMenu.unity` trong Project. SampleScene vẫn là bản mẫu gốc.
3. Chọn Game View 16:9 hoặc 1920 × 1080. Để kiểm tra riêng bản đồ, mở scene Gameplay. Trong Scene View bật Gizmos để xem chín vòng tròn xanh dưới tán và hai đường đánh dấu mặt đất, vùng thu hồi.
4. Chọn **Apple Harvest → Validate Spring Map**. Xem kết quả trong Window → General → Console. Thông báo thành công bắt đầu bằng `Spring map PASS`.
5. Các prefab đã được đặt sẵn. Xem [hướng dẫn Inspector](ARCHITECTURE.md) trước khi sửa. Giữ nguyên Input System Package (New).

## Chạy thử và trình bày mốc 12

1. Từ [menu chính](Docs/M12/M12Home.png), chọn **Cài đặt** để xem phím và thử âm lượng. Toàn màn hình được lưu trong Editor và áp dụng khi chạy bản Windows.
2. Để thử nhanh phần thưởng, vào **Bắt đầu**, dùng hai lệnh thử của mốc 11 cho cả bốn mùa. Các ván dùng lệnh thử trong Editor cũng ghi thưởng thật vào hồ sơ cục bộ. Nếu chỉ có 5.000 điểm thưởng Boss, chiến thắng nhận 180 xu.
3. Từ kết quả, chọn **Về menu → Cửa hàng**. Thử mở Giỏ rộng giá 100 xu rồi nhấn **Trang bị**. Ở ván tiếp theo, xem Player → Basket → Scale X bằng 1,1 trước khi chọn thẻ. Tắt Play và mở lại để kiểm tra lựa chọn được lưu.
4. Mở **Kỷ lục** để xem điểm, cấp cao nhất, tổng số Boss đã hạ và số lần chiến thắng. Esc trong ván để tạm dừng. Nếu về menu giữa ván, tiến độ ván đó bị bỏ và không nhận xu.

### Ba câu hỏi dễ gặp khi bảo vệ

- **Vì sao bấm Chơi lại không cộng thưởng lần hai?** Mỗi lần bắt đầu ván, GameManager tạo một mã mới. FinishRun kiểm tra mã ván vừa lưu trước khi cộng xu.
- **Vì sao mua giỏ một lần mà dùng được nhiều ván?** File JSON chứa danh sách mã đã mở và mã giỏ đang chọn. Khi bắt đầu ván, ApplyEquipment đọc lựa chọn rồi áp dụng chỉ số.
- **Nếu không lưu được thì sao?** Cửa hàng chỉ báo thành công sau khi ghi file. SaveManager ghi vào file tạm trước khi thay thế file cũ và giữ một bản dự phòng.

## Chạy thử và trình bày mốc 11

1. Mở Gameplay và nhấn Play. Mỗi mùa có 60 giây thu hoạch. Để xem nhanh bản đồ, trong Play Mode chọn GameManager → Game Manager → ⋮ → **Test Finish Harvest**.
2. Đợi hết cảnh báo Boss. Trong Hierarchy tìm t:BossHealth, chọn cây đang hoạt động. Tại Boss Health → ⋮ chọn **Test Defeat Boss**. Sau bảng kết quả 2 giây, mùa tiếp theo tự bắt đầu. Hai lệnh này chỉ có trong Unity Editor.
3. Để xem thời tiết, ở lại mùa xuân 6 giây, mùa hè 12 giây và mùa thu 10 giây. Mùa đông thử chạy rồi nhả phím. Dùng Space khi cần né nhanh.
4. Hạ Boss cuối để xem [chiến thắng](Docs/M11/M11Victory.png). Chơi lại sẽ bắt đầu từ mùa xuân.

| Mùa | Vườn | Boss |
|---|---|---|
| Xuân | [Gió nhẹ](Docs/M11/M11Map0.png) | [Hắc Ám](Docs/M11/M11Boss0.png) |
| Hè | [Vườn hè](Docs/M11/M11Map1.png) và [sét](Docs/M11/M11Thunder.png) | [Lôi Điện](Docs/M11/M11Boss1.png) |
| Thu | [Lá đỏ](Docs/M11/M11Map2.png) | [Hoàng Kim](Docs/M11/M11Boss2.png) |
| Đông | [Mặt băng](Docs/M11/M11Map3.png) | [Băng Giá](Docs/M11/M11Boss3.png) |

### Nếu cô hỏi vì sao chuyển mùa mà vẫn giữ được điểm

“Em dùng chung một scene Gameplay. Khi Boss hết máu, hàm CompleteSeason dọn vật phẩm, cộng thưởng và hồi một tim. Sau hai giây, BeginSeason lấy cấu hình tiếp theo trong danh sách. Em chỉ thay hình và thông số cần thiết nên đối tượng đang giữ điểm, XP và thẻ vẫn còn. Sau mùa đông, game chuyển sang Victory.”

## Chạy thử và trình bày mốc 10

1. Mở Gameplay và bấm Play. Để thử nhanh, trước khi Play tạm đổi GameManager → Harvest Duration từ 60 về 1. Sau khi thử nhớ đặt lại 60.
2. Khi trận Boss bắt đầu, tìm t:BossHealth trong Hierarchy. Chọn cây Boss, mở menu ⋮ của Boss Health và chọn **Test Boss 70%**. Chờ đòn hiện tại và khoảng nghỉ kết thúc, xem [hướng gió](Docs/M10/M10Storm.png).
3. Chọn **Test Boss 40%**. Khi thấy [khiên tím](Docs/M10/M10Shield.png), nhấn R lúc đầy mana để thử khóa. Hứng 3 táo ánh sáng, hoặc 2 nếu có Ánh sáng rực. [Sau khi phá khiên](Docs/M10/M10Broken.png), bắn R như bình thường.
4. Hai lệnh thử chỉ giảm máu trong Play Mode. Muốn thử lại từ đầu, chọn Chơi lại.

### Ba hàm nên đọc trước khi bảo vệ

| Câu hỏi | Hàm | Cách giải thích |
|---|---|---|
| Khi nào Boss đổi trạng thái? | [PhaseByHP](Assets/Scripts/Boss/BossHealth.cs) | Em so sánh máu hiện tại với 40% trước rồi mới xét 70%. Nếu xét 70% trước thì 30% cũng thỏa và có thể bị xếp nhầm nhóm. |
| Vì sao hai đòn không chồng nhau? | [AttackLoop](Assets/Scripts/Boss/BossController.cs) | Vòng lặp dùng yield return để đợi đòn trước kết thúc. Biến usedShield ghi nhớ Boss đã dùng khiên trong trận này. |
| Tại sao đạn đang bay cũng bị chặn? | [TakeDamage](Assets/Scripts/Boss/BossHealth.cs) | Em kiểm tra khiên thêm một lần khi đạn chạm cây. Nếu khiên đang bật, hàm kết thúc trước khi trừ máu. |

## Chạy thử và trình bày mốc 9

1. Trong Gameplay bấm Play. Khi táo tốt đến gần, nhấn **Q** để hút táo trong vòng xanh về giỏ. Nhấn **E** để giảm một nửa tốc độ vật phẩm. Hai kỹ năng dùng được cả lúc thu hoạch và đánh Boss, không tiêu mana.
2. Thử Esc khi đang hút. Thời gian hiệu lực và hồi chiêu sẽ dừng. Thử lại bằng **Harvest → XP Manager → ⋮ → Test Level Up** và chọn thẻ để tiếp tục.
3. Trong Play Mode chọn **Harvest → Item Spawner → ⋮ → Test Magnet** hoặc **Test Slow**, rồi di chuyển giỏ hứng vật phẩm. Mỗi món có hiệu lực 5 giây. Theo GDD chúng bắt đầu rơi ngẫu nhiên từ mùa hè.
4. Xem [Q và E](Docs/M9/M9Skills.png), [thẻ nâng cấp](Docs/M9/M9Cards.png), [khiên và 5 tim](Docs/M9/M9Ready.png) hoặc [trận Boss](Docs/M9/M9Boss.png).

### Giải thích trước lớp

“Em lưu hai mốc thời gian riêng cho mỗi kỹ năng. Ví dụ khi nhấn Q ở giây thứ 10, lực hút hết ở giây thứ 13 và đến giây thứ 22 mới dùng lại được. Mỗi bước vật lý, em kiểm tra loại vật và khoảng cách đến giỏ. Táo tốt trong vùng hút đi về giỏ, còn vật khác tiếp tục rơi. Với E, em giảm quãng đường vật di chuyển mỗi bước để đồng hồ và Boss vẫn chạy bình thường.”

Xem [PlayerSkills.cs](Assets/Scripts/Player/PlayerSkills.cs) và [SkillHUD.cs](Assets/Scripts/UI/SkillHUD.cs).

## Chạy thử và trình bày mốc 8

1. Hứng táo tốt để đầy thanh XP ở góc trên bên phải. Muốn trình bày nhanh, khi đang Play chọn **Harvest → XP Manager → ⋮ → Test Level Up**. Đây là lệnh thử trong Editor.
2. Đọc tên, tác dụng và hạng sắp nhận. Nhấp một thẻ hoặc nhấn 1, 2, 3 ở hàng phím số. Esc không bỏ qua lựa chọn. Nếu lên hai cấp thì chọn lần lượt hai lần.
3. Thử chọn Giỏ khổng lồ khi xuất hiện. Trong Hierarchy xem Player → Basket. Scale X tăng từ 1 lên 1,15 ở hạng đầu. Chơi lại để kiểm tra giỏ về 1, cấp về 1 và XP về 0.
4. [Xem thanh XP](Docs/M8/M8HUD.png) · [Chọn thẻ](Docs/M8/M8Cards.png) · [Đánh Boss](Docs/M8/M8Boss.png) · [Kết quả](Docs/M8/M8Win.png)

### Giải thích trước lớp

“Em để mỗi loại táo có sẵn lượng kinh nghiệm riêng. Ví dụ em đang có 70 XP và hứng táo vàng được 50 XP. Em trừ 100 để lên cấp 2, còn 20 XP cho cấp sau. Game dừng để em chọn một thẻ. Em lưu số lần chọn trong ván, nên khi chơi lại em có thể dùng lại dữ liệu thẻ ban đầu.”

Các ví dụ ở mốc 6 và 7 dùng chỉ số gốc trước khi nhận thẻ.

## Chạy thử và trình bày mốc 7

1. Để xem Boss nhanh, tạm đặt GameManager → Harvest Duration = 1 trước khi Play. Đặt lại 60 sau khi thử.
2. Khi tán cây sáng tím, tránh bom và táo hỏng. Táo tốt vẫn rơi để bạn nạp mana. Thử Esc giữa đợt mưa để kiểm tra tạm dừng.
3. Khi thấy khung đỏ dưới chân, chạy ra ngoài bằng A/D hoặc nhấn hướng và Space. Đứng yên trong lần tiếp theo để quan sát mất 1 HP, mất Combo và miễn sát thương 1 giây.
4. Nhấn R khi đầy mana. Theo dõi khoảng nghỉ giữa hai đòn khi máu Boss giảm qua 700 và 400.

### Giải thích trước lớp

“Em dùng một vòng lặp để Boss lần lượt thả mưa táo và đánh bằng rễ. Coroutine cho phép em viết các bước theo thứ tự và chờ giữa từng bước. Với đòn rễ, em lưu vị trí người chơi ngay khi báo đỏ. Sau một giây em mới bật vùng va chạm. Nếu người chơi kịp chạy đi thì sẽ né được. Em dùng một biến đánh dấu để mỗi đòn chỉ trừ máu một lần.”

Hai file chính là [BossController.cs](Assets/Scripts/Boss/BossController.cs) và [RootStrike.cs](Assets/Scripts/Boss/RootStrike.cs).

## Chạy thử và trình bày mốc 6

1. Sau 60 giây, chờ vật phẩm còn lại rơi xong và xem cảnh báo Boss trong 2 giây. Giữ nguyên điểm và HP. Mana bắt đầu ở 0.
2. Hứng táo đỏ (+10), xanh (+20), vàng (+50). Ví dụ, một quả vàng, hai quả xanh và một quả đỏ nạp đủ 100 mana. Táo tím trừ 20 mana. Bỏ lỡ táo tốt trong trận Boss mất Combo nhưng giữ nguyên HP.
3. Khi giỏ sáng, nhấn R một lần. Đạn tự bay đến mặt Boss. Theo dõi máu giảm từ 1.000 xuống 900 lúc trúng đích. Mười lần trúng sẽ kết thúc trận. Bom vẫn làm mất máu.
4. Để thử nhanh trong Editor, chọn GameManager trước khi Play, đổi Harvest Duration thành 1 rồi chạy. Khi thử xong, đặt lại 60 trước khi lưu scene. Không cần thay đổi mã.

### Giải thích trước lớp

“Em dùng hai biến để phân biệt trò chơi đang ở giai đoạn nào và có đang tạm dừng hay không. Trong trận Boss, mỗi quả táo tốt nạp mana cho giỏ. Khi người chơi nhấn R, em kiểm tra mana và thời gian hồi. Nếu đủ điều kiện thì em trừ mana và tạo một viên đạn. Mỗi khung hình, đạn tiến về một điểm trên thân cây. Đến đích mới trừ máu Boss. Mỗi viên có mã riêng để tránh trừ hai lần.”

Đọc [ManaManager](Assets/Scripts/Combat/ManaManager.cs), [PurificationShot](Assets/Scripts/Combat/PurificationShot.cs), [BossHealth](Assets/Scripts/Boss/BossHealth.cs) và [BossHUD](Assets/Scripts/UI/BossHUD.cs).

## Chạy thử và trình bày mốc 5

1. Nhìn góc trái để xem tim, điểm và chuỗi Combo. Giữa phía trên là mùa và thời gian còn lại. Nhấn Space và xem thời gian hồi Lướt ở góc dưới bên phải.
2. Khi táo đang rơi, nhấn Esc hoặc bấm nút tạm dừng góc trên bên phải. Bấm Tiếp tục hoặc Esc để chơi tiếp. Chọn Chơi lại sẽ mở hộp xác nhận. Quay lại giữ nguyên lượt đang tạm dừng.
3. Hết máu thì lượt chơi dừng ngay. Nếu vẫn còn máu khi hết giờ, game ngừng thả vật phẩm và chờ tối đa 3 giây để xử lý vật còn rơi rồi mới hiện Boss.
4. Bấm Chơi lại trên bảng kết quả để bắt đầu với 3 HP, 0 điểm, 0 Combo và 60 giây.

### Giải thích trước lớp

“Em chia lượt chơi thành ba trạng thái là đang chơi, tạm dừng và kết thúc. GameManager trừ thời gian từng khung hình. Khi tạm dừng, em đặt Time.timeScale bằng 0 để vật lý và thời gian trong game đứng lại. Giao diện vẫn nhận nút bấm. Khi chơi lại, em đưa timeScale về 1 và tải lại scene để các đối tượng trở về trạng thái ban đầu.”

Đọc [GameManager](Assets/Scripts/Core/GameManager.cs) để xem luật chuyển trạng thái và [HarvestHUD](Assets/Scripts/UI/HarvestHUD.cs) để xem phần hiển thị.

## Chạy thử và trình bày mốc 4

1. Mở lại Gameplay nếu Unity đang giữ phiên bản scene cũ. Chọn **Harvest** trong Hierarchy để xem **Score** và **Combo** trong Inspector khi chơi. Chọn **Player → Player Health** để xem **Current HP**.
2. Dùng A/D hoặc ←/→ và Space. Đưa miệng giỏ đến dưới quả táo. Táo chạm người vẫn có thể rơi xuống đất. Bom chạm giỏ hoặc người đều gây sát thương.
3. Hứng liên tiếp 5 táo tốt để thấy điểm quả thứ 5 được nhân 1,5. Né bom và táo tím. Hứng tim để hồi máu. Khi hết máu, dừng Play rồi bấm Play lại.

### Giải thích trước lớp

“Em lưu thông số của mỗi loại vật phẩm trong một tệp dữ liệu. Trò chơi bốc thăm theo trọng số, chọn một điểm trên cây rồi lấy một vật đang rảnh để thả xuống. Khi vật chạm giỏ hoặc rơi xuống đất, em đánh dấu nó đã được xử lý trước khi tính điểm hoặc trừ máu. Nhờ vậy một quả bom chạm cả giỏ và người cũng chỉ được tính một lần. Sau đó em ẩn vật để dùng lại.”

Đọc lần lượt [ItemData](Assets/Scripts/Items/ItemData.cs), [ItemSpawner](Assets/Scripts/Items/ItemSpawner.cs), [FallingItem](Assets/Scripts/Items/FallingItem.cs) và [HarvestScore](Assets/Scripts/Progress/HarvestScore.cs).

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
- [Kiến trúc và hướng dẫn Inspector](ARCHITECTURE.md)
- [Tiến độ 15 mốc](PROJECT_PROGRESS.md)
- [Kết quả kiểm tra](TEST_REPORT.md)
- [Nguồn tài nguyên](ASSET_CREDITS.md)
