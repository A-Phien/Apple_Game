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

## Mốc 2 · Inspector của Gameplay

Scene Gameplay giữ Main Camera và Global Light 2D từ SampleScene. Dùng cùng scene cho trận Boss sau này. Mở Gameplay bằng cách nhấp đúp trong Assets/Scenes. Không cần kéo thêm prefab vào scene.

| GameObject | Cấu hình |
|---|---|
| Main Camera | Transform (0, 0, −10), Orthographic, Size 5. Khung 16:9 có X từ −8,889 đến 8,889 |
| EnvironmentRoot/Sky | SpriteRenderer dùng Valley, phủ khung hình. Bầu trời, núi, đường đất, hoa cùng một ảnh. Distant và Foreground để trống cho các lớp chuyển động sau này |
| Ground, DespawnZone | Transform đánh dấu chân nhân vật Y = −3,8 và vùng thu hồi Y = −4,3. Chưa gắn collider |
| Boundaries/Left và Right | Hai mép camera. Khi làm mốc 3 cần trừ phần nhân vật và giỏ nhô ra trước khi giới hạn di chuyển |
| OrchardTrees | Ba instance Tree tại X = −5, 0, 5, Y = 0. Chỉnh hình cây qua CrownAndTrunk để giữ nguyên tọa độ điểm sinh |
| Tree/SpawnPoints | Left (−1,68, 2,62), Middle (0, 3,18), Right (1,68, 2,62) theo gốc từng cây. Đổi tọa độ chung trong Prefab Mode |
| Player | Gốc ở chân (0, −3,8, 0). CharacterSprite hiển thị người, Basket giữ BasketSprite phía trước với Order in Layer = 1. Gắn trigger ở Basket trong mốc 3 |

Hai prefab đặt tại Assets/Prefabs/Environment/Tree.prefab và Assets/Prefabs/Player/Player.prefab. Nhấp đúp prefab để chỉnh tất cả instance. Đổi một instance riêng trong Hierarchy sẽ tạo override. Không cần Unpack.

Thứ tự Sorting Layer sau Default là Sky, Distant, Trees, Boss, Ground, Items, Player, Foreground. Cấu hình ảnh Sprite (2D and UI), Single, 100 pixels/unit. Tên các nút được công cụ Assets/Editor/SpringMapCheck.cs dùng để tìm tham chiếu. Công cụ chỉ chạy trong Editor. Bật Gizmos ở Scene View để xem mốc, dùng Apple Harvest → Validate Spring Map để kiểm tra.
