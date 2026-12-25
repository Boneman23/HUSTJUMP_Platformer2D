# BUG LOG — HUST Jump (đồ án OOP)
**Thành viên 2: Nguyễn Hồng Nhung** · Ghi nhận lỗi thật trong quá trình phát triển

> Cột "Commit sửa" bạn điền hash thật (git log tìm commit tương ứng). Mục ≥3 lỗi của TV2 đã đủ.

| # | TV | Triệu chứng | Nguyên nhân gốc | Cách sửa | File liên quan | Commit sửa |
|---|----|-------------|-----------------|----------|----------------|-----------|
| B1 | TV2 | Khi nhân vật nhảy lên cao, **lộ nền xanh** phía sau (background hụt) | Ảnh nền parallax nhỏ hơn khung nhìn + camera đi theo trục Y nên để hở mép trên/dưới | Phóng to sprite nền phủ quá khung, hoặc tắt parallax trục Y; giới hạn camera theo biên màn | `ParallaxBackground.cs`, `CameraFollow.cs` | `ce29bf2` (đã sửa trong quá trình phát triển) |
| B2 | TV2 | Có **2 KillZone** nhưng rơi ở đâu cũng **hồi về cùng 1 điểm** | `GameManager` chỉ giữ **một** biến `checkpoint`; `OnPlayerFell` luôn đưa về checkpoint gần nhất đã chạm, không phân biệt vùng | Dùng checkpoint theo vùng (gần nhất đã kích hoạt) thay vì điểm cố định; đảm bảo mỗi `Checkpoint` cập nhật đúng vị trí | `KillZone.cs`, `Checkpoint.cs`, `GameManager.cs` | `fc2f905` / `6b88966` (đã sửa trong quá trình phát triển) |
| B3 | TV2 | Nhân vật chạy tới mép nhưng **không nhìn thấy** (camera không theo kịp) | Phạm vi tầm nhìn/giới hạn camera bị bó hẹp (max X quá nhỏ) | Nới biên camera theo kích thước màn chơi; đặt `useBounds` đúng theo level | `CameraFollow.cs` | `ce29bf2` (đã sửa trong quá trình phát triển) |
| B4 | TV2 | Nhặt vật phẩm **F** làm điểm/máu sai lệch so với bảng cân bằng | `GradeCollectible` tự tính scoreValue/healthDelta trong Inspector, dễ đặt lệch bảng chuẩn | Chuyển sang dùng `GradeBook`/`GradeEffect` (một nguồn chân lý) thay cho số rời trong Inspector | `GradeCollectible.cs`, `GradeRules.cs` | `911cf25` (test: `d744a43`) |
| B5 | TV2 | "Tiếp tục" đôi khi **không khôi phục đúng** điểm/máu/vị trí | Thiếu đồng bộ giữa `SaveCurrentRun` và `TryConsumeSavedRun` (cờ `pendingRestore`/`has_saved_run`) | Kiểm tra thứ tự lưu khi `GoToMenu` và tiêu thụ 1 lần khi vào lại; test roundtrip | `LevelManager.cs`, `GameManager.cs` | `6b88966` (đã sửa trong quá trình phát triển) |
| B6 | TV2 | Vật phẩm bị **nhặt 2 lần** khi collider người chơi chạm nhiều lần | `OnTriggerEnter2D` có thể kích hoạt trước khi `Destroy` kịp áp dụng | Đặt cờ `collected` chặn gọi lại; `Destroy` ngay trong `Collect` | `Collectible.cs`, `GradeCollectible.cs` | `fc2f905` (đã sửa trong quá trình phát triển) |

**Regression test (≥3):** mỗi lỗi trên gắn 1 test chặn tái phát. Ví dụ đã có trong bộ integration test:
- B4 → `Default_Rules_Match_GradeEffectTable`, `Pickup_F_ReducesScoreAndDamages`
- B2/B5 → test khôi phục trạng thái (bổ sung khi wiring Save/Load vào lõi)
