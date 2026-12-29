// GameCoreSaveLoadRegressionTests.cs -- Integration (Save/Load) + Regression Test (NUnit)
// Game 2D Platformer "HUST Jump" (đồ án môn OOP)
//
// Bổ sung cho tiêu chí 5.2: (1) kiểm thử Save/Load vòng tròn (round-trip) trạng
// thái mở khóa màn + chịu lỗi dữ liệu hỏng; (2) 3 Regression Test tái hiện lỗi
// thực trong Bug Log để khóa hồi quy. Chạy Edit Mode, không mở scene.
using NUnit.Framework;
using HustJump.Core;

namespace HustJump.Tests
{
    /// Save/Load: lưu trạng thái mở khóa màn ra số nguyên (như PlayerPrefs
    /// "unlocked_levels") rồi nạp lại, phải khôi phục đúng 100%.
    public class SaveLoadIntegrationTests
    {
        // Giả lập 1 "ô lưu" kiểu PlayerPrefs (int) để test logic round-trip của lõi.
        private static int Save(LevelProgress p) => p.Unlocked;
        private static LevelProgress Load(int count, int savedUnlocked) => new LevelProgress(count, savedUnlocked);

        [Test] public void SaveLoad_RoundTrip_PreservesUnlockedState()
        {
            var progress = new LevelProgress(7);     // 7 màn, mở khóa màn 1
            progress.Complete(0);                    // qua màn 1 -> mở màn 2
            progress.Complete(1);                    // qua màn 2 -> mở màn 3
            int saved = Save(progress);

            var reloaded = Load(7, saved);           // tắt/mở app -> nạp lại
            Assert.AreEqual(3, reloaded.Unlocked, "Số màn mở khóa phải giữ nguyên sau Load");
            Assert.IsTrue(reloaded.IsUnlocked(2), "Màn 3 (index 2) phải vẫn mở");
            Assert.IsFalse(reloaded.IsUnlocked(3), "Màn 4 (index 3) chưa được mở");
        }

        [Test] public void Load_CorruptNegativeUnlocked_ClampsSafely()
        {
            // Tệp Save hỏng/thiếu trường -> giá trị âm. Không được crash, phải kẹp về >=1.
            var reloaded = Load(7, -5);
            Assert.AreEqual(1, reloaded.Unlocked, "Dữ liệu hỏng phải kẹp an toàn về 1");
            Assert.IsTrue(reloaded.IsUnlocked(0), "Màn đầu luôn mở kể cả khi Save hỏng");
        }

        [Test] public void Load_UnlockedBeyondCount_DoesNotOpenGhostLevel()
        {
            // Save ghi số lớn bất thường -> không được "mở" màn không tồn tại.
            var reloaded = Load(3, 99);
            Assert.IsFalse(reloaded.IsUnlocked(3), "Không tồn tại màn index 3 khi chỉ có 3 màn");
        }
    }

    /// Regression: mỗi test tái hiện 1 lỗi thực đã ghi trong Bug Log, khóa không tái phát.
    public class BugLogRegressionTests
    {
        [Test] public void B4_GradeBook_A_and_B_NotSwapped()
        {
            // Bug B4: thứ tự enum khác nhau giữa 2 file từng làm A <-> B bị hoán tác dụng.
            // Khóa hồi quy: A phải là (+10,+1), B phải là (+5,0) và KHÁC nhau.
            var book = new GradeBook();
            Assert.AreEqual(10, book.Get(GradeType.A).Score);
            Assert.AreEqual(1,  book.Get(GradeType.A).HealthDelta);
            Assert.AreEqual(5,  book.Get(GradeType.B).Score);
            Assert.AreEqual(0,  book.Get(GradeType.B).HealthDelta);
            Assert.AreNotEqual(book.Get(GradeType.A).Score, book.Get(GradeType.B).Score);
        }

        [Test] public void B6_RepeatedFatalPickup_NeverGoesBelowZeroHealth()
        {
            // Bug B6 (va chạm kích hoạt nhiều lần): nhặt F liên tục không được làm máu âm.
            var book = new GradeBook();
            var score = new ScoreModel();
            var hp = new HealthModel(2);
            for (int i = 0; i < 5; i++) book.ApplyPickup(GradeType.F, score, hp);
            Assert.AreEqual(0, hp.Current, "Máu phải kẹp ở 0, không âm dù nhặt F nhiều lần");
            Assert.IsTrue(hp.IsDead);
        }

        [Test] public void Regression_ScoreCanRecoverAfterNegative()
        {
            // Khóa lỗi điểm: sau khi bị âm (F), nhặt tiếp phải cộng dồn đúng, không "kẹt" ở 0.
            var book = new GradeBook();
            var score = new ScoreModel();
            var hp = new HealthModel(5);
            book.ApplyPickup(GradeType.F, score, hp);     // -10
            book.ApplyPickup(GradeType.APlus, score, hp); // +20
            Assert.AreEqual(10, score.Score, "Điểm phải phục hồi: -10 rồi +20 = 10");
        }
    }
}
