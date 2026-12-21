# Kiến trúc Unity 2D

## Mốc 12 · MainMenu và Gameplay

| GameObject hoặc tệp | Kiểm tra trong Unity |
|---|---|
| File → Build Profiles → Scene List | MainMenu đứng đầu, Gameplay thứ hai, SampleScene tắt |
| MainMenu → Canvas | Main Menu tham chiếu MainMenuPanel, ShopPanel, HighScorePanel, SettingsPanel. Nút Bắt đầu gọi Play |
| ShopPanel → Shop Manager | 9 phần tử Slots. Mỗi phần tử chứa ID, giá, nút và nhãn. Giữ nguyên ID để hồ sơ cũ vẫn nhận đúng vật phẩm |
| Canvas ở cả hai scene | Game Settings điều khiển hai AudioSource và các nút cài đặt. Nhạc nền lặp lại, tiếng bấm phát một lần |
| Gameplay → Harvest → Upgrade Manager | Character trỏ tới Player/CharacterSprite. Spring Skin và Winter Skin là hai sprite từ Outfits.png. ApplyEquipment chạy một lần đầu ván |
| Gameplay → Canvas → Harvest HUD | Các bảng tạm dừng, xác nhận, cài đặt và kết quả. GameManager xử lý chuyển scene và gọi FinishRun khi kết thúc |

SaveData mô tả hồ sơ. SaveManager dùng JsonUtility và Application.persistentDataPath. Trên Windows với cấu hình hiện tại, tệp nằm ở %USERPROFILE%/AppData/LocalLow/DefaultCompany/Apple_Game/orchard.json. Khi thay thế, file trước được lưu thành orchard.json.bak. File lỗi được đổi tên kèm đuôi .invalid và dấu thời gian trước khi thử đọc dự phòng. Không lưu tiến độ giữa ván.

## Mốc 11 · Cấu hình bốn mùa trong Gameplay

| Vị trí | Cách kiểm tra |
|---|---|
| GameManager → Season Manager | Seasons gồm Spring, Summer, Autumn, Winter theo thứ tự. Sky và ba CrownAndTrunk đổi hình, giữ vị trí điểm sinh. Player, Spawner, Weather và các nhãn đã nối sẵn |
| Assets/ScriptableObjects/Seasons | Mỗi SeasonData tham chiếu ảnh nền, cây vườn, hình Boss, BossData, thời gian giữa các lần sinh, hệ số rơi và thông số thời tiết |
| GameManager → Game Manager | Harvest Duration 60, Finish Delay 3, Intro Duration 2, Boss Reward 500. CompleteSeason dọn trận và cộng thưởng, BeginSeason chuyển tiếp trong cùng scene |
| GameManager → Weather Controller | Hazard dùng lại RootStrike. Cảnh báo trước, bật collider khi sét đánh, tắt khi kết thúc. Sét thời tiết chỉ hoạt động trong Harvest |
| Harvest → Item Spawner | Red, Green và Gold tham chiếu ba ItemData. StartHarvest đặt lại chín điểm ở vườn sau khi dùng tám điểm trên Boss |
| Assets/Prefabs/Hazards/RootStrike.prefab | Warning và BoxCollider2D dùng chung. Lightning là tia sét mùa hè. Roots đổi màu xanh băng mùa đông |
| Canvas → HarvestHUD | Season hiện tên mùa, Weather báo gió hoặc sét, SeasonClear hiện kết quả 2 giây |

Đọc [SeasonData](Assets/Scripts/World/SeasonData.cs) để xem cấu hình, [SeasonManager](Assets/Scripts/World/SeasonManager.cs) để xem bước áp dụng và [WeatherController](Assets/Scripts/World/WeatherController.cs) để xem từng quy tắc. Chuyển động trên băng nằm trong PlayerController.FixedUpdate.

## Mốc 10 · Điều khiển Boss

| Vị trí | Inspector và nhiệm vụ |
|---|---|
| Assets/Prefabs/Bosses/DarkTree.prefab → Boss Health | Data là Spring, Shield Visual trỏ tới ShieldVisual đang ẩn. BossHealth giữ HP, điểm phá khiên và mã đạn đã xử lý |
| Assets/ScriptableObjects/Bosses | BossData lưu tên, HP, thứ tự đòn ở ba trạng thái và thông số biến thể. Mỗi danh sách phải có ít nhất một đòn. Chỉ Spring được đưa vào trận ở mốc này |
| GameManager → Boss Controller | Light Apple, Storm Warning 0,8, Storm Duration 4, Shield Warning 1, Light Interval 1,2. AttackLoop gọi từng đòn theo thứ tự |
| Harvest | Harvest Score trỏ tới Boss Health và Boss Controller. Upgrade Manager bật Boss Shield Available. Item Spawner dùng lại nhóm vật phẩm, LightApple không thuộc danh sách rơi thường |
| Combat → Mana Manager | Ready kiểm tra khiên trước khi cho phép bắn. BossHealth kiểm tra lại khi đạn chạm |
| Canvas → Boss HUD | BossBar/Name hiện trạng thái. MagicNotice hiện cảnh báo, hướng gió hoặc số điểm phá khiên. ManaBar/R giải thích khi R bị khóa |

## Mốc 9 · Kỹ năng và vật phẩm

Đã nối các tham chiếu trong scene Gameplay, dùng lại prefab Player và FallingItem. Không phải tạo prefab mới.

| Vị trí trong Inspector | Thiết lập |
|---|---|
| Harvest → Player Skills | GameManager, Upgrade Manager và Player/Basket. Radius 2,5, Pull Speed 8 đơn vị/giây (giá trị thử), thời gian hồi 12 và 15 giây |
| Harvest → Harvest Score | Skills dùng chung cho tất cả vật phẩm trong pool. FallingItem.FixedUpdate lấy vị trí tiếp theo từ PlayerSkills.NextPosition |
| Harvest → Item Spawner | Items có 8 phần tử. Power Ups Unlocked tắt trong mùa xuân. Có thể bật tạm trong Play Mode để thử tần suất mùa hè |
| Harvest → Upgrade Manager | 20 thẻ, Player Health trỏ tới Player. Boss Shield Available tắt đến mốc 10. LightPower trả về số điểm phá khiên mỗi táo ánh sáng |
| Canvas → Skill HUD | Hai dòng thời gian trong HarvestHUD/Gravity và Slow. GravityRing là Line Renderer hình tròn đơn vị, bán kính thay đổi theo kỹ năng |
| Canvas → Harvest HUD | Vitals có 5 tim. Chỉ hiện số tim tương ứng MaxHP. Shield hiển thị khi còn khiên cá nhân |
| Combat → Mana Manager | Max Mana và Cost trong Inspector là giá trị gốc. HUD đọc mức sau nâng cấp khi đánh Boss |

Trong UpgradeData, Percent là phần trăm cộng dồn và Amount là số cộng cố định. Thẻ tức thời do UpgradeManager.Apply gọi PlayerHealth xử lý. Khi triển khai chuyển mùa, gọi GiveShield nếu người chơi có thẻ Khiên phép.

## Mốc 8 · XP và thẻ nâng cấp

Scene Gameplay đã được cấu hình sẵn. Giữ nguyên Player.prefab và FallingItem.prefab.

| GameObject | Component và Inspector |
|---|---|
| Harvest | XP Manager giữ XP, cấp và số lượt chờ. Upgrade Manager có Player và Cards gồm 8 asset khác ID trong Assets/ScriptableObjects/Upgrades. Harvest Score tham chiếu cả hai |
| GameManager | Nhóm Level trỏ tới hai component trên Harvest và Upgrade Panel của Canvas. Trên GameObject Combat, Mana Manager dùng cùng Upgrade Manager để tính sát thương lúc bắn |
| Canvas | Harvest HUD tham chiếu XP Manager, LevelHUD/Level và LevelHUD/XP. Image XP dùng Filled, Horizontal, Left |
| Canvas/UpgradePanel | Tắt sẵn. Mỗi phần tử Views trỏ tới một nút, hình và các dòng chữ. Button On Click gọi UpgradePanel.Select với chỉ số 0, 1, 2 |
| Player/Basket | Scale X thay đổi khi chơi, cùng tác động lên hình giỏ và BoxCollider2D. Giữ tên Basket vì PlayerController tìm theo tên này |

HarvestScore.Resolve cộng XP khi hứng táo tốt. GameManager.LateUpdate xét kết quả rồi mới mở bảng. SelectingUpgrade giữ nguyên RunPhase và đặt Time.timeScale về 0. UpgradeManager.Draw bốc thẻ, Apply tăng hạng. Percent trả về 100 cộng tổng phần trăm của cùng một chỉ số. Ví dụ 125 nghĩa là dùng 125% giá trị gốc. Đổi Percent trong asset cần sửa cả Effect để khớp chữ trên thẻ.

## Mốc 7 · Điều khiển hai đòn Boss

Mở Gameplay, chọn GameManager trong Hierarchy. Component Boss Controller đã tham chiếu BossHealth, ItemSpawner, Player, RootStrike, đèn cảnh báo và hai bảng thông báo tiếng Việt. GameManager gọi StartAttacks khi bắt đầu BossFight và StopAttacks khi kết thúc lượt.

| Vị trí trong Unity | Cách kiểm tra |
|---|---|
| GameManager → Boss Controller | Rain Warning 0,65, Rain Duration 3, Root Warning 1, Root Duration 0,45. Các giá trị tính bằng giây |
| Cây Boss → RainGlow | Tám điểm sáng trên tán. Hiện khi báo đòn và trong đợt mưa |
| Canvas → HarvestHUD | rainNotice và rootNotice chỉ hiện theo trạng thái từng đòn |
| RootStrike trong scene | Layer Hazard. BoxCollider2D có Is Trigger, Size (2, 2), Offset (0, 1). Harvest liên kết đến HarvestScore trong scene |
| Assets/Prefabs/Hazards/RootStrike.prefab | Warning đánh dấu đúng khung va chạm. Roots là hình đòn đánh. Cả hai và collider đều tắt lúc bắt đầu |

AttackLoop chờ giữa hai đòn, sau đó chạy lần lượt AppleRain và RootAttack. WaitForSeconds và Time.time đều tính theo thời gian chơi, nên Esc dừng cả cảnh báo và đòn đánh. Mưa dùng lại ItemSpawner.DropAt và nhóm 24 vật phẩm hiện có. Nếu điểm sinh đã có vật ở gần, hệ thống tìm điểm trống để giảm chồng hình.

RootStrike.Warn ghi vị trí, Strike bật collider, Hide dọn đòn. Chỉ PlayerHurt mới tính trúng. Biến hitPlayer ngăn xử lý lặp trong một đòn. Bomb và RootStrike dùng chung HarvestScore.HitByHazard để xóa Combo và gọi PlayerHealth.TakeDamage.

## Mốc 6 · Boss mùa xuân

Mở Gameplay trong Unity. Tất cả tham chiếu đã được gắn sẵn. BossRoot tắt khi mở scene để chờ GameManager chuyển giai đoạn.

| Chọn trong Hierarchy | Cấu hình trong Inspector |
|---|---|
| GameManager | Boss trỏ đến BossRoot, Mana đến Combat, Orchard đến OrchardTrees, Sky đến nền Valley. Intro Duration = 2 giây, Boss Reward = 500 |
| BossRoot | Prefab DarkTree, BossHealth có Max HP = 1000, AncientTree ở Sorting Layer Boss, không có collider cản người chơi |
| BossRoot → BossSpawnPoints | 8 Transform từ X = −7 đến 7, Y từ 2,55 đến 3,15. BossHitPoint đặt ở mặt cây |
| Player → Basket → CastPoint | Điểm xuất phát của đạn, đi theo giỏ khi đổi hướng. ReadyGlow bật khi có thể bắn |
| Combat | ManaManager tham chiếu Boss, CastPoint, ReadyGlow và prefab PurificationShot. Mana tối đa 100, tiêu 100, sát thương 100, hồi 0,5 giây. Chỉ đặt đạn làm con của Combat |
| Harvest | ItemSpawner chuyển sang 8 điểm mới và Boss Interval = 1 giây. Mỗi ItemData có Weight và Boss Weight riêng |
| Canvas | BossHUD điều khiển thanh máu, bảng cảnh báo, thanh mana và hướng dẫn R. HarvestHUD tiếp tục quản lý tim, điểm, Combo, Dash và kết quả |

GameState điều khiển chạy, tạm dừng và kết thúc. RunPhase theo dõi Harvest → BossIntro → BossFight → Victory hoặc GameOver. Esc không đổi RunPhase. Trong BossFight, HarvestScore chuyển giá trị mana của vật hứng được cho ManaManager. Đạn dùng Vector3.MoveTowards với tốc độ 16 đơn vị/giây. BossHealth dùng HashSet để ghi nhớ mã đạn đã trúng. LateUpdate kiểm tra kết quả sau khi đạn cập nhật vị trí. Khi chơi lại, scene mới khởi tạo lại máu, mã đạn và điểm.

## Mốc 5 · Inspector của Gameplay

Các GameObject đã được gắn sẵn trong scene. Không cần tạo thêm Canvas hoặc EventSystem.

| Chọn trong Hierarchy | Kiểm tra trong Inspector |
|---|---|
| GameManager | Game Manager tham chiếu ItemSpawner và HarvestScore của Harvest cùng HarvestHUD của Canvas. Harvest Duration = 60, Finish Delay = 3 (giây) |
| Canvas | Screen Space Overlay, Canvas Scaler dùng Scale With Screen Size, 1920 × 1080, Match = 0,5. Graphic Raycaster nhận thao tác chuột |
| Canvas → HarvestHUD | Ba tim, điểm và Combo ở trái, mùa và đồng hồ ở giữa, nút Pause góc phải, hồi Lướt ở dưới |
| Canvas → pausePanel, confirmPanel, resultPanel | Các bảng ban đầu ẩn. Button → On Click liên kết trực tiếp với GameManager hoặc HarvestHUD |
| EventSystem | Input System UI Input Module cho các nút |

GameManager chạy trước các script có thứ tự mặc định. Running giảm TimeLeft theo Time.deltaTime. Paused đặt Time.timeScale về 0 và tắt ItemSpawner. Khi tiếp tục, chỉ bật sinh vật nếu vẫn còn thời gian. Ended chặn điều khiển, dọn các vật thuộc nhóm tái sử dụng dưới Harvest và hiện kết quả. Không đặt GameObject ngoài nhóm vật phẩm làm con của Harvest.

HarvestHUD đọc dữ liệu ở LateUpdate sau khi luật chơi đã được xử lý. PlayerController chỉ cung cấp thêm giá trị DashRemaining để hiển thị, không đổi luật lướt. Chơi lại tải scene hiện tại bằng SceneManager. Vì vậy Gameplay phải được bật trong danh sách build.

## Hiện trạng ngày 18/12/2026

- Editor 6000.6.2f1, revision 770e33f6875c. Cấu hình mặc định 1920 × 1080. URP 17.6.0, cả 6 mức Quality tham chiếu UniversalRP → Renderer2D. Các Sorting Layer được liệt kê ở mục bản đồ.
- Input System 1.20.0, activeInputHandler = 1. Asset dự án là `Assets/Settings/InputSystem_Actions.inputactions`, gồm Player và UI. Có Move, chưa có action riêng cho bốn kỹ năng. Mốc 3 dùng Keyboard.current của Input System để đọc trực tiếp các phím, giữ nguyên action Jump có sẵn trong mẫu. Chỉ sử dụng Input System mới.
- Unity Test Framework 1.8.0, uGUI 2.6.0. Build Settings bật Gameplay. URP2DSceneTemplate nằm trong Settings. Player và Tree là hai prefab hiện có. Welcome2DScript chỉ mở trang giới thiệu Unity.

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

## Mốc 3 · Player

Mở Assets/Prefabs/Player/Player.prefab trong Prefab Mode. Gameplay đã dùng prefab này. Các thành phần sau được gắn sẵn.

| Vị trí | Inspector | Mục đích |
|---|---|---|
| Player | Rigidbody2D Kinematic, Interpolate, Gravity Scale 0, Freeze Position Y và Rotation Z | Di chuyển ngang bằng MovePosition, giữ chân ở Y = −3,8 |
| Player | Player Controller, Move Speed 7, Half Width 0,96 | Tốc độ mỗi giây và khoảng chừa ở mép màn hình cho cả giỏ |
| Player | Dash Distance 3, Dash Duration 0,18, Dash Cooldown 3 | Nhấn Space để lướt theo hướng đang nhìn, không miễn sát thương |
| Player | Player Health, Max HP 3, Invincible Time 1, Character trỏ đến SpriteRenderer của CharacterSprite | Theo dõi Current HP khi chơi. TakeDamage trừ 1 HP và tô đỏ nhân vật, Heal hồi 1 HP khi còn sống |
| Player/Basket | Layer Catch, BoxCollider2D Is Trigger, Size (1,06, 0,16), Offset (0, 0,12) | Vùng hứng ở miệng giỏ |
| Player/HurtCollider | Layer PlayerHurt, CapsuleCollider2D Is Trigger, Size (0,72, 1,74), local Position (−0,27, 0,87) | Vùng nhận đòn trên thân |

Ở 16:9, nửa khung hình rộng 5 × 16 / 9 ≈ 8,89. Trừ 0,96 cho người và giỏ, X của gốc Player nằm trong khoảng ±7,93. Khi thay hình, cần kiểm tra lại Half Width và cả hai collider. Physics Layer Catch và PlayerHurt dùng cho va chạm, khác Sorting Layer Player dùng để hiển thị.

## Mốc 4 · Vật phẩm

Trong Gameplay, chọn **Harvest**. Các tham chiếu đã được gắn sẵn.

| Vị trí | Cấu hình trong Inspector |
|---|---|
| Harvest → Item Spawner | Prefab trỏ đến Assets/Prefabs/Items/FallingItem.prefab, Harvest trỏ đến HarvestScore. Items có 6 asset, Spawn Points có 9 Transform dưới OrchardTrees |
| Harvest → Harvest Score | Health trỏ đến PlayerHealth của Player. Score là tổng điểm, Combo là số quả tốt liên tiếp |
| FallingItem prefab | Layer Item, SpriteRenderer thuộc Sorting Layer Items, Rigidbody2D Kinematic và CircleCollider2D Is Trigger bán kính 0,24. Image và Body trỏ tới thành phần cùng đối tượng |
| EnvironmentRoot/DespawnZone | Layer Despawn, BoxCollider2D Is Trigger rộng 20, mép trên Y = −4,3 |
| Assets/ScriptableObjects/Items | Chọn một asset để xem Sprite, Weight, Speed Multiplier, Points, XP và Mana. Dữ liệu này dùng chung, không chứa trạng thái từng lần rơi |

ItemSpawner tạo sẵn 24 đối tượng con khi chơi. Cứ 1,4 giây, nó chọn một đối tượng đang tắt và gọi Drop. Tốc độ cơ sở 2,5 đơn vị/giây. Max Apple Gap = 5,2 giới hạn khoảng cách ngang giữa hai táo tốt liên tiếp, có thể chỉnh sau khi chơi thử.

FallingItem xử lý cả ba vùng Catch, PlayerHurt và Despawn tại một nơi để tránh tính hai lần. Finish đánh dấu resolved, gọi HarvestScore.Resolve rồi tắt vật phẩm. Drop đặt lại cờ này cho lần sau. Giỏ hiện dùng trigger đã gắn ở mốc 3. Khi mở rộng sang Boss và XP, cần phân biệt giai đoạn trước khi áp dụng luật bỏ lỡ và phát sự kiện cho các hệ thống mới.
