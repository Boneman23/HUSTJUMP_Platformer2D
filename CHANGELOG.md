# Changelog

Mọi thay đổi quan trọng của dự án **HUST JUMP** được ghi lại trong tệp này theo chuẩn [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/).

## [1.0.0] - 2026-12-25

Phiên bản phát hành đầu tiên hoàn chỉnh cho đồ án học phần **MI4090 – Lập trình hướng đối tượng (K69)** tại Đại học Bách khoa Hà Nội.

### Added
- **Kiến trúc OOP & Nhân vật (Giai đoạn 1)**:
  - Thiết lập dự án Unity `6000.6.10f1` với Universal Render Pipeline (URP 2D) và Input System.
  - Hợp đồng lõi `IDamageable`, `ICollectible` và mô hình máu `Health` (`0 ≤ HP ≤ 5`, sự kiện `OnChanged`, `OnDied`).
  - Phân cấp nhân vật `PlatformerCharacter` (abstract) → `PlayerCharacter` kết hợp `PhysicsController2D`, bộ sprite + Animator (`idle`, `run`, `jump`, `land`), prefab `Player.prefab`.
  - Camera bám mượt (`CameraFollow`), nền cuộn đa lớp (`ParallaxBackground`), bộ 11 sprite nền tảng và `SampleScene.unity`.
- **Cơ chế Gameplay & Màn 1–2 (Giai đoạn 2)**:
  - Điều phối màn chơi với Singleton `GameManager` và `LevelManager` (`DontDestroyOnLoad`, lưu/khôi phục tiến độ chơi dở và mở khóa màn qua `PlayerPrefs`).
  - Hệ thống tương tác môi trường: `Checkpoint`, `LevelGoal` (đổi sprite cổng mở, chờ `0.8s` rồi qua màn), `MovingPlatform` (di chuyển tuần hoàn bằng `PingPong + Lerp`, gắn `SetParent` chở nhân vật).
  - Hệ thống vật phẩm điểm `Collectible` → `GradeCollectible` (`C`, `B`, `A`, `A+`, `F`) và hệ thống bẫy `Hazard` → `Trap`, `KillZone`.
  - Giao diện trong màn chơi: `HUD` (Observer Pattern), `PauseMenu` (`Esc`) và prefab `PauseCanvas.prefab`.
  - Hoàn thiện 2 màn chơi đầu: `GiaiTich1.unity` và `GiaiTich2.unity`.
- **Màn 3, Menu hoàn chỉnh, Unit Testing & Đóng gói (Giai đoạn 3)**:
  - Hoàn thiện màn chơi cuối `GiaiTich3.unity` và `MainMenu.unity`.
  - Hoàn thiện UI tổng thể: `MainMenuController`, `LevelSelectUI` (thẻ pixel-art + khóa màn theo tiến độ), `GameOverUI` và bộ 15 tài nguyên đồ họa menu/nền HUST.
  - Tách tầng logic thuần C# (`HustJump.Core.asmdef` – `GameCore.cs`, không phụ thuộc `UnityEngine`) và bổ sung **30 Unit Tests NUnit** (`HustJump.Tests.asmdef` – `GameCoreTests.cs`).
  - Cấu hình `Windows` Build Profile và đầy đủ `ProjectSettings` để đóng gói bản chạy Windows (`HUSTJUMP.exe`).
- **Tài liệu & Trình bày công khai**:
  - Bổ sung `README.md`, `LICENSE` (MIT), `CONTRIBUTING.md`, `CHANGELOG.md`, `.gitattributes`, GitHub templates và slide báo cáo `docs/report_OOP.pptx`.

## [Unreleased]

### Planned (Định hướng v2.0)
- Bổ sung ≥ 4 loại kẻ địch có AI (kế thừa `PlatformerCharacter`) và đặt vật phẩm `F` vào các màn chơi.
- Mở rộng ≥ 7 màn theo các học phần Bách khoa (Đại số, Xác suất thống kê, Vật lý đại cương...).
- Chuyển lưu trữ tiến độ từ `PlayerPrefs` sang tệp JSON có cấu trúc.
- Áp dụng `Object Pool`, `CustomException` và refactor các `MonoBehaviour` gọi trực tiếp sang tầng miền `HustJump.Core`.
