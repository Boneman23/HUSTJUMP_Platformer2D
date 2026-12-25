<div align="center">

<img src="Assets/Art/BackGround/hust%20jump.png" alt="HUST JUMP Banner" width="760" />

# HUST JUMP

**Game 2D Platformer pixel-art chủ đề sinh viên Đại học Bách khoa Hà Nội (HUST)**

*Đồ án học phần **MI4090 – Lập trình hướng đối tượng (K69)** · Unity (`6000.6.10f1`) & C#*

<p>
  <img src="https://img.shields.io/badge/Unity-6000.6.10f1-000000?logo=unity&logoColor=white" alt="Unity 6000.6.10f1" />
  <img src="https://img.shields.io/badge/C%23-.NET-239120?logo=csharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/Pipeline-URP%202D-5C2D91" alt="URP 2D" />
  <img src="https://img.shields.io/badge/Unit%20Tests-30%2F30%20PASS-2EA44F" alt="Unit Tests 30/30 PASS" />
  <img src="https://img.shields.io/badge/License-MIT-blue" alt="MIT License" />
  <img src="https://img.shields.io/badge/HUST-MI4090%20(K69)-B22222" alt="HUST MI4090" />
</p>

[Chơi ngay (Releases)](https://github.com/Boneman23/HUSTJUMP_Platformer2D/releases) · [Slide báo cáo](docs/report_OOP.pptx) · [Changelog](CHANGELOG.md) · [Hướng dẫn đóng góp](CONTRIBUTING.md)

</div>

---

## Giới thiệu

**HUST JUMP** là trò chơi 2D Platformer phong cách pixel-art lấy cảm hứng từ hành trình "vượt ải môn học" của sinh viên Bách khoa Hà Nội. Người chơi điều khiển nhân vật **Huster** chạy, nhảy qua các nền tảng tĩnh và di chuyển, thu thập vật phẩm điểm (`C`, `B`, `A`, `A+`), né tránh bẫy gai (`Trap`) và vực sâu (`KillZone`), lưu điểm hồi sinh tại cờ (`Checkpoint`) và mở cổng qua màn (`LevelGoal`) để chinh phục 3 màn **Giải Tích 1 → 3**.

Dự án được xây dựng bài bản theo tư duy **Lập trình hướng đối tượng (OOP)** với **3 tầng kiến trúc**, áp dụng **3 Design Pattern GoF**, tách riêng tầng logic thuần C# (`HustJump.Core`) khỏi Unity Engine và kiểm thử bằng **30 Unit Tests NUnit**.

---

## 3 Màn chơi (Giải Tích 1 → 3)

<div align="center">
<table>
  <tr>
    <td align="center">
      <img src="Assets/Art/BackGround/card_giaitich1.png" alt="Màn 1 - Giải Tích 1" width="240" /><br />
      <strong>Màn 1 · Giải Tích 1</strong>
    </td>
    <td align="center">
      <img src="Assets/Art/BackGround/card_giaitich2.png" alt="Màn 2 - Giải Tích 2" width="240" /><br />
      <strong>Màn 2 · Giải Tích 2</strong>
    </td>
    <td align="center">
      <img src="Assets/Art/BackGround/card_giaitich3.png" alt="Màn 3 - Giải Tích 3" width="240" /><br />
      <strong>Màn 3 · Giải Tích 3</strong>
    </td>
  </tr>
</table>
</div>

| Màn | Scene | Cơ chế & Chướng ngại | Vật phẩm đặt sẵn | Điểm tối đa |
| :---: | :--- | :--- | :--- | :---: |
| **1** | `Assets/Scenes/GiaiTich1.unity` | Nền di chuyển dọc ×2, gai (`Trap`), `Checkpoint`, cổng qua màn (chưa có hố) | 5 vật phẩm: `2C`, `1B`, `1A`, `1A+` | **39** |
| **2** | `Assets/Scenes/GiaiTich2.unity` | Nền di chuyển dọc, gai (`Trap`), thêm vùng hố (`KillZone`), `Checkpoint`, cổng | 6 vật phẩm: `2C`, `1B`, `2A`, `1A+` | **49** |
| **3** | `Assets/Scenes/GiaiTich3.unity` | Nền di chuyển dọc, gai (`Trap`), `KillZone`, `Checkpoint`, cổng (nhiều `A`/`A+` nhất) | 7 vật phẩm: `1C`, `1B`, `3A`, `2A+` | **77** |

> Các màn chơi được mở khóa tuần tự và lưu lại bằng `PlayerPrefs` (`unlocked_levels`). Người chơi có thể xem và chọn lại các màn đã mở ngay trong **Menu chọn màn (`LevelSelectUI`)**.

---

## Luật chơi & Hệ thống vật phẩm

### Bảng điểm vật phẩm (`GradeCollectible`)

| Vật phẩm | Điểm (`Score`) | Máu (`HP`) | Ghi chú |
| :---: | :---: | :---: | :--- |
| **`C`** (Xu) | `+2` | `0` | Nhặt xong tự hủy |
| **`B`** (4 xu) | `+5` | `0` | Nhặt xong tự hủy |
| **`A`** (Σ) | `+10` | `+1` | Hồi máu, không vượt quá `5` |
| **`A+`** (Sách) | `+20` | `+2` | Hồi máu, không vượt quá `5` |
| **`F`** | `-10` | `-1` | Đã cài đặt trong `GradeCollectible` & `GradeEffect`, dự kiến đặt vào màn ở v2.0 |

### Quy tắc cốt lõi
- **Máu (HP)**: luôn thỏa bất biến `0 ≤ HP ≤ 5`; nạp đầy khi vào màn mới, về `0` sẽ kích hoạt **Game Over**.
- **Bẫy gai (`Trap`)**: chạm vào trừ `1 HP` (`damage = 1`).
- **Rơi hố (`KillZone`)**: trừ `1 HP`; nếu còn máu sẽ hồi sinh tức thời về **`Checkpoint`** gần nhất (mặc định là vị trí xuất phát).
- **Nền di chuyển (`MovingPlatform`)**: dao động tuần hoàn giữa 2 điểm bằng `Mathf.PingPong` + `Vector2.Lerp`, gắn nhân vật làm con (`SetParent`) khi đứng lên.
- **Cổng đích (`LevelGoal`)**: chạm cổng → đổi sprite sang cổng mở → chờ `0.8s` → hoàn thành màn, mở khóa màn kế và tự chuyển scene (hết màn 3 quay về `MainMenu`).
- **Tạm dừng & Lưu tiến độ dở**: nhấn `Esc` để mở `PauseMenu`. Khi quay về `MainMenu` trong lúc nhân vật còn sống, `LevelManager` tự lưu điểm/máu/vị trí để nút **Tiếp tục (`ContinueGame`)** khôi phục đúng trạng thái chơi dở.

---

## Điều khiển

| Phím | Chức năng |
| :---: | :--- |
| `A` / `D` hoặc `←` / `→` | Di chuyển trái / phải |
| `Space` | Nhảy (chỉ khi chạm đất — `IsGrounded`) |
| `Esc` | Tạm dừng / Tiếp tục (`PauseMenu`) |

---

## Kiến trúc OOP & Design Patterns

### Kiến trúc 3 tầng

```mermaid
flowchart TD
    UI["Tầng Giao diện (UI)<br/>HUD · PauseMenu · MainMenuController · LevelSelectUI · GameOverUI"]
    MGMT["Tầng Điều phối (Management)<br/>GameManager · LevelManager"]
    CORE["Tầng Miền (Core Gameplay & HustJump.Core)<br/>Core · Character · Collectibles · Hazards · Environment · GameLogic"]

    UI --> MGMT
    UI --> CORE
    MGMT --> CORE
```

### Biểu đồ lớp chính

```mermaid
classDiagram
    class IDamageable {
        <<interface>>
        +TakeDamage(amount: int)
        +Heal(amount: int)
    }
    class ICollectible {
        <<interface>>
        +Collect(player: PlayerCharacter)
    }
    class Health {
        +int Max
        +int Current
        +event OnChanged
        +event OnDied
        +TakeDamage(amount: int)
        +Heal(amount: int)
        +SetHealth(value: int)
    }
    class PlatformerCharacter {
        <<abstract>>
        #PhysicsController2D physicsBody
        #Health health
        #HandleDied()*
    }
    class PlayerCharacter {
        +Respawn(pos: Vector2)
        +MoveTo(pos: Vector2)
        #HandleDied()
    }
    class Collectible {
        <<abstract>>
        -OnTriggerEnter2D(other)
        +Collect(player)*
    }
    class GradeCollectible {
        -GradeType grade
        -int scoreValue
        -int healthDelta
        +Collect(player)
    }
    class Hazard {
        <<abstract>>
        #int damage
        #OnTriggerEnter2D(other)
        #ApplyHazard(target, other)*
    }
    class Trap {
        #ApplyHazard(target, other)
    }
    class GameManager {
        +static Instance
        +int Score
        +event OnScoreChanged
        +AddScore(value: int)
        +SetCheckpoint(pos: Vector2)
        +CompleteLevel()
    }
    class LevelManager {
        +static Instance
        +LoadLevel(index: int)
        +ContinueGame()
        +CompleteCurrentLevel()
    }
    class HUD {
        -UpdateScore(score: int)
        -UpdateHealth(current: int, max: int)
    }

    IDamageable <|.. Health
    ICollectible <|.. Collectible
    PlatformerCharacter <|-- PlayerCharacter
    PlatformerCharacter *-- Health
    Collectible <|-- GradeCollectible
    Hazard <|-- Trap
    HUD ..> Health : subscribes
    HUD ..> GameManager : subscribes
    GameManager ..> LevelManager : coordinates
```

### 4 tính chất OOP & 3 Design Pattern GoF
- **Đóng gói (Encapsulation)**: `Health` giữ bất biến `0 ≤ Current ≤ Max`, chỉ thay đổi qua `Heal`, `TakeDamage`, `SetHealth`, `ResetHealth`; các trường cấu hình dùng `[SerializeField] private`.
- **Kế thừa (Inheritance)**: `PlayerCharacter : PlatformerCharacter`, `GradeCollectible : Collectible`, `Trap : Hazard`.
- **Đa hình (Polymorphism)**: override `HandleDied()`, `Collect()`, `ApplyHazard()`.
- **Trừu tượng (Abstraction)**: interface `IDamageable`, `ICollectible` và 3 lớp trừu tượng `PlatformerCharacter`, `Collectible`, `Hazard`.
- **Observer Pattern**: `Health` (`OnChanged`, `OnDied`) và `GameManager` (`OnScoreChanged`) phát sự kiện; `HUD` đăng ký trong `Start()` và hủy đăng ký trong `OnDestroy()` để lõi game hoàn toàn tách khỏi `UnityEngine.UI`.
- **Singleton Pattern**: `GameManager.Instance` (vòng đời theo từng màn) và `LevelManager.Instance` (`DontDestroyOnLoad` xuyên suốt các màn).
- **Template Method Pattern**: `Collectible` và `Hazard` định nghĩa khung bắt va chạm cố định trong `OnTriggerEnter2D`, ủy quyền bước xử lý cụ thể cho lớp con (`Collect()`, `ApplyHazard()`).

---

## Kiểm thử tự động (Unit Testing)

Tầng logic miền thuần C# được tách thành assembly riêng không phụ thuộc `UnityEngine` (`"noEngineReferences": true`):
- **Core Assembly**: [`Assets/Scripts/GameLogic/HustJump.Core.asmdef`](Assets/Scripts/GameLogic/HustJump.Core.asmdef) — [`GameCore.cs`](Assets/Scripts/GameLogic/GameCore.cs)
- **Test Assembly**: [`Assets/Scripts/Test/HustJump.Tests.asmdef`](Assets/Scripts/Test/HustJump.Tests.asmdef) — [`GameCoreTests.cs`](Assets/Scripts/Test/GameCoreTests.cs)

Tổng cộng **30 Unit Tests NUnit** (EditMode):

| Nhóm test | Số lượng | Nội dung kiểm thử |
| :--- | :---: | :--- |
| `HealthModelTests` | **14** | Khởi tạo đầy máu, trừ/hồi máu, chặn biên `[0, Max]`, xử lý số âm, sự kiện `OnChanged` & `OnDied` |
| `GradeEffectTests` | **7** | Bảng điểm & máu của `A`, `A+`, `B`, `C`, `F` và bất biến dấu |
| `ScoreModelTests` | **4** | Điểm khởi tạo, cộng dồn, trừ điểm khi nhặt `F`, sự kiện `OnScoreChanged` |
| `LevelProgressTests` | **5** | Khóa mặc định, kiểm tra ngoài biên, mở khóa màn kế, không tràn màn cuối / không cộng đúp |

> *Ghi chú*: Slide báo cáo đợt 1 ghi nhận 28 test; phiên bản mã nguồn hiện tại trong `GameCoreTests.cs` có đầy đủ **30** phương thức `[Test]`.

**Cách chạy Unit Tests trong Unity:**
1. Mở project bằng Unity `6000.6.10f1`.
2. Chọn menu `Window` → `General` → `Test Runner`.
3. Chuyển sang tab **EditMode** và bấm **Run All**.

---

## Cấu trúc dự án

```text
HUSTJUMP_Platformer2D/
├── Assets/
│   ├── Art/
│   │   ├── BackGround/          # Nền HUST, nút menu, 3 thẻ màn chơi, icon ổ khóa
│   │   ├── Charactor/           # Sprite sheet & Animator (idle, run, jump, land)
│   │   ├── Collectibles/        # Sprite vật phẩm điểm (C, B, A, A+)
│   │   ├── Environment/         # Sprite cổng đóng / cổng mở
│   │   ├── Hazards/             # Sprite gai, cờ checkpoint, biển báo, killzone
│   │   └── Platforms/           # 11 sprite nền tảng pixel-art
│   ├── PreFabs/                 # Player.prefab, PauseCanvas.prefab, LevelButtonPrefab.prefab
│   ├── Scenes/                  # MainMenu, GiaiTich1, GiaiTich2, GiaiTich3, SampleScene
│   ├── Scripts/
│   │   ├── Character/           # PlatformerCharacter, PhysicsController2D, PlayerCharacter
│   │   ├── Collectibles/        # Collectible, GradeCollectible
│   │   ├── Core/                # Interfaces (IDamageable, ICollectible), Health
│   │   ├── Environment/         # Checkpoint, LevelGoal, MovingPlatform
│   │   ├── GameLogic/           # HustJump.Core.asmdef, GameCore.cs (thuần C#)
│   │   ├── Hazards/             # Hazard, Trap, KillZone
│   │   ├── Management/          # GameManager, LevelManager, MainMenuController
│   │   ├── Test/                # HustJump.Tests.asmdef, GameCoreTests.cs (30 NUnit tests)
│   │   ├── UI/                  # HUD, PauseMenu, LevelSelectUI, GameOverUI
│   │   ├── CameraFollow.cs
│   │   └── ParallaxBackground.cs
│   └── Settings/                # URP 2D, Input System & Build Profiles/Windows.asset
├── Packages/                    # manifest.json, packages-lock.json
├── ProjectSettings/             # Cấu hình dự án Unity 6000.6.10f1
├── docs/
│   └── report_OOP.pptx          # Slide báo cáo đồ án MI4090
├── .github/                     # PR & Issue templates
├── .gitattributes
├── .gitignore
├── CHANGELOG.md
├── CONTRIBUTING.md
├── LICENSE                      # MIT License
└── README.md
```

---

## Hướng dẫn chơi & Cài đặt

### Cách 1: Chơi ngay trên Windows (khuyến nghị)
1. Tải tệp `HUSTJUMP_Build.zip` từ mục [GitHub Releases](https://github.com/Boneman23/HUSTJUMP_Platformer2D/releases).
2. Giải nén toàn bộ thư mục.
3. Chạy **`HUSTJUMP.exe`** để bắt đầu chơi (không cần cài Unity).

### Cách 2: Mở mã nguồn bằng Unity Editor
1. Cài đặt **Unity Hub** và phiên bản **Unity `6000.6.10f1`**.
2. Clone repository:
   ```bash
   git clone https://github.com/Boneman23/HUSTJUMP_Platformer2D.git
   ```
3. Mở Unity Hub → **Add** → **Add project from disk** → chọn thư mục `HUSTJUMP_Platformer2D`.
4. Chờ Unity import tài nguyên, mở scene `Assets/Scenes/MainMenu.unity` và nhấn **Play**.
5. Để build Windows: vào `File` → `Build Profiles`, chọn profile `Assets/Settings/Build Profiles/Windows.asset` → **Build**.

---

## Tài liệu báo cáo

- Slide thuyết trình đồ án MI4090: [`docs/report_OOP.pptx`](docs/report_OOP.pptx)

---

## Định hướng phát triển (v2.0 Roadmap)

- [ ] Bổ sung ≥ 4 loại kẻ địch có AI (kế thừa `PlatformerCharacter`) và đặt vật phẩm `F` vào các màn chơi.
- [ ] Mở rộng ≥ 7 màn học phần Bách khoa (Đại số, Xác suất thống kê, Vật lý đại cương...).
- [ ] Chuyển hệ thống lưu tiến trình từ `PlayerPrefs` sang JSON.
- [ ] Áp dụng `Object Pool`, `CustomException` và refactor các `MonoBehaviour` gọi trực tiếp sang tầng miền `HustJump.Core`.

---

## Nhóm phát triển

Học phần **MI4090 – Lập trình hướng đối tượng (K69)** · **Đại học Bách khoa Hà Nội (HUST)**

| Thành viên | MSSV | Vai trò chính |
| :--- | :---: | :--- |
| **Nguyễn Thanh Cương** | `202418857` | Core OOP, nhân vật & vật lý, quản lý màn chơi, màn `GiaiTich1` & `GiaiTich3`, tầng logic `HustJump.Core` + Unit Test, cấu hình build |
| **Nguyễn Việt Cường** | `202418861` | URP 2D & Input System, camera & parallax, đồ họa, vật phẩm/bẫy, màn `GiaiTich2`, toàn bộ UI (`HUD`, `PauseMenu`, `MainMenu`, `LevelSelectUI`, `GameOverUI`) |

---

## Giấy phép

Dự án được phát hành theo giấy phép **MIT** — xem chi tiết tại tệp [`LICENSE`](LICENSE).
