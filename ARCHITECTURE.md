# Kiến trúc Unity 2D

## Hiện trạng ngày 18/12/2026

- Editor 6000.6.2f1, revision 770e33f6875c. Cấu hình mặc định 1920 × 1080. URP 17.6.0, cả 6 mức Quality tham chiếu UniversalRP → Renderer2D. Sorting Layer hiện chỉ có Default.
- Input System 1.20.0, activeInputHandler = 1. Asset dự án là `Assets/Settings/InputSystem_Actions.inputactions`, gồm Player và UI. Có Move, chưa có action riêng cho bốn kỹ năng. Mốc 3 kiểm tra binding ngang và thêm Dash. Chỉ sử dụng Input System mới.
- Unity Test Framework 1.8.0, uGUI 2.6.0. Build Settings bật duy nhất SampleScene. URP2DSceneTemplate nằm trong Settings. Chưa có prefab hay script gameplay. Welcome2DScript chỉ mở trang giới thiệu Unity.

## Phân hệ dự kiến trong Assets/Scripts

| Thư mục | Trách nhiệm |
|---|---|
| Core | GameManager điều phối, GameClock quản lý thời gian, RunContext giữ trạng thái của ván |
| Player | PlayerController đọc input theo frame, di chuyển ở FixedUpdate. PlayerHealth quản lý máu. BasketController xử lý giỏ |
| Items | ItemSpawner bốc theo trọng số. FallingItem chỉ cho phép giải quyết một lần khi hứng hoặc qua DespawnZone. ItemPool tái sử dụng vật phẩm |
| Combat | ManaManager, SkillController và đạn có shotId riêng để tránh trừ máu lặp |
| Boss | BossController chạy Idle → Telegraph → Active → Recovery. BossHealth nhận sát thương. Dùng chung prefab và chiến lược đòn cho bốn biến thể |
| Progress | Điểm, combo, XP, hàng đợi chọn thẻ, cấp nâng cấp và StatService |
| World | SeasonManager áp SeasonData. WeatherController quản lý gió, sét và quán tính |
| UI | HUD, menu và panel nhận sự kiện. AudioManager và VFXManager phản hồi riêng, không quyết định luật chơi |
| Persistence | SaveManager, ShopManager và LoadoutData lưu JSON có phiên bản tại Application.persistentDataPath. Kiểm tra lastCommittedRunId trước khi cộng thưởng |

ScriptableObject trong Assets/ScriptableObjects lưu cấu hình Items, Skills, Upgrades, Seasons, Bosses. Không ghi trạng thái ván vào asset. Chỉ số cuối = (gốc + tổng cộng cố định) × (1 + tổng phần trăm), sau đó áp giới hạn theo GDD mục 12.

GameState gồm Ready, Running, Paused, SelectingUpgrade, Ended. RunPhase gồm Harvest, BossIntro, BossFight, SeasonClear, Victory, GameOver. Pause và chọn thẻ dừng đồng hồ, di chuyển, sinh vật phẩm, hồi chiêu và đòn đánh. UI dùng thời gian không scale.

Sau ItemResolved, cập nhật dữ liệu rồi phát C# events cho các thành phần hiển thị. Mỗi tick chỉ chuyển trạng thái một lần, ưu tiên người chơi chết → Boss chết → chọn nâng cấp → chuyển theo thời gian. Khi chơi lại, tạo runId mới, dọn hiệu ứng, pool, coroutine, đăng ký sự kiện và đặt timeScale về 1.

## Kế hoạch Inspector cho mốc 2 · chưa thực hiện

Sau khi duyệt, tạo bản sao SampleScene tại `Assets/Scenes/Gameplay.unity`. Giữ camera, ánh sáng và scene mẫu gốc. Dùng chung Gameplay cho thu hoạch và Boss. Khi có menu ở mốc 12, danh sách build dự kiến là MainMenu → Gameplay.

| GameObject | Component và cấu hình đề xuất |
|---|---|
| Main Camera | Camera Orthographic, Size 5, Transform (0, 0, −10). Vùng nhìn X khoảng ±8,89 ở 16:9 |
| Global Light 2D | Giữ Light 2D toàn cục từ scene mẫu |
| EnvironmentRoot | Transform gốc (0, 0, 0), scale (1, 1, 1). Tách Sky, Distant, OrchardTrees, Ground, Foreground |
| Ground | SpriteRenderer phủ ngang màn hình, mép trên Y = −3,8 |
| OrchardTrees/Tree | Tạo một cây bằng SpriteRenderer thân và tán. Kéo Tree vào Assets/Prefabs/Environment để tạo prefab. Đặt ba instance tại X = −5, 0, 5 |
| Tree/SpawnPoints | 2–4 Transform con dưới tán mỗi cây. Kiểm tra tọa độ thế giới X trong [−7,5, 7,5], Y trong [2,5, 3,5] |
| Boundaries và DespawnZone | Đánh dấu biên camera và mốc Y = −4,3. Chừa nửa chiều rộng nhân vật ở hai biên. Gắn trigger xử lý bỏ lỡ ở mốc 4 |
| Player và Basket | Đặt chân tại Y = −3,8. SpriteRenderer tạm cho người và giỏ. Lưu Player vào Assets/Prefabs/Player. Mốc 3 mới thêm Rigidbody2D, khóa Y và xoay Z, tách CatchCollider của giỏ khỏi HurtCollider của thân |

Giữ Player, giỏ và vật phẩm phía trước cây. Kiểm tra Game View 16:9 với nhân vật ở giữa và sát hai biên. Đảm bảo tán không che đường rơi, không có điểm sinh ngoài khung và không có Missing Script. Chưa cần sinh táo hoặc viết điều khiển để nghiệm thu mốc 2.
