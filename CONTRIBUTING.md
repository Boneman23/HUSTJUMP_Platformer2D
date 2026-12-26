# Hướng dẫn Đóng góp (Contributing)

Cảm ơn bạn đã quan tâm đến dự án **HUST JUMP**! Dưới đây là quy chuẩn phát triển để đảm bảo mã nguồn Unity luôn sạch, không lỗi GUID và dễ bảo trì.

## 1. Môi trường phát triển
- **Unity Editor**: `6000.6.10f1` (bắt buộc đúng phiên bản trong `ProjectSettings/ProjectVersion.txt` để tránh sinh diff không cần thiết trong `.asset`/`.unity`).
- **IDE khuyến nghị**: Visual Studio 2022 hoặc JetBrains Rider.

## 2. Quy trình Git & Pull Request
1. Luôn kéo nhánh `main` mới nhất trước khi tạo nhánh mới:
   ```bash
   git checkout main
   git pull origin main
   git checkout -b feature/<ten-chuc-nang>
   ```
2. Không commit trực tiếp vào `main`; mọi thay đổi nên đi qua **Pull Request**.
3. Đặt commit message ngắn gọn, mô tả rõ phạm vi thay đổi (ví dụ: `feat: them ke dich tuan tra ke thua PlatformerCharacter`).

## 3. Quy tắc bắt buộc với dự án Unity
- **Giữ nguyên tệp `.meta`**: Mọi tệp và thư mục bên trong `Assets/` đều có tệp `.meta` lưu GUID tham chiếu. Luôn di chuyển/đổi tên/xóa tài nguyên **bên trong Unity Editor** để `.meta` được đồng bộ tự động.
- **Không commit thư mục tạm & bản build**: `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `HUSTJUMP_Build/` đã được loại trừ trong `.gitignore`.
- **Tách logic thuần**: Với logic tính toán không phụ thuộc khung hình Unity, ưu tiên đặt vào assembly `HustJump.Core` (`Assets/Scripts/GameLogic/`) kèm Unit Test trong `HustJump.Tests` (`Assets/Scripts/Test/`).

## 4. Kiểm tra trước khi mở Pull Request
- Mở Unity Editor và đảm bảo Console không có lỗi biên dịch (compile errors).
- Chạy toàn bộ Unit Test trong `Window > General > Test Runner > EditMode > Run All` — tất cả **30/30 tests** (và các test mới thêm) phải **PASS**.
- Kiểm tra `git status` để chắc chắn không commit nhầm tệp cấu hình cá nhân hoặc `.meta` rác.
