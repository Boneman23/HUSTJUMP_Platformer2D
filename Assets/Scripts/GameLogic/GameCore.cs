// GameCore.cs -- Lớp logic thuần C# (KHÔNG phụ thuộc UnityEngine) để kiểm thử
// Game 2D Platformer "HUST Jump" (đồ án môn OOP) 
//
// Đây là "tầng Miền" chứa luật chơi ở dạng thuần C#, tách khỏi Unity nên
// Unit Test chạy nhanh, không cần mở scene. Các MonoBehaviour (Health,
// GradeCollectible, LevelManager...) nên GỌI sang các lớp này thay vì tự
// tính, để test kiểm được đúng logic thật (xem hướng dẫn "wiring" ở báo cáo).
using System;

namespace HustJump.Core
{
    /// Loại vật phẩm điểm.
    public enum GradeType { A, APlus, B, C, F }

    /// Bảng tác động của từng loại vật phẩm: (điểm, máu).
    public static class GradeEffect
    {
        public static (int score, int health) Of(GradeType g) => g switch
        {
            GradeType.A     => (10, 1),
            GradeType.APlus => (20, 2),
            GradeType.B     => (5, 0),
            GradeType.C     => (2, 0),
            GradeType.F     => (-10, -1),
            _               => (0, 0)
        };
    }

    /// Mô hình máu: luôn giữ bất biến 0 <= Current <= Max.
    public class HealthModel
    {
        public int Max { get; }
        public int Current { get; private set; }
        public bool IsDead => Current == 0;

        public event Action<int, int> OnChanged; // (current, max)
        public event Action OnDied;

        public HealthModel(int max)
        {
            if (max < 1) max = 1;
            Max = max;
            Current = max;
        }

        public void TakeDamage(int amount)
        {
            if (amount < 0) amount = 0;
            Set(Current - amount);
            if (Current == 0) OnDied?.Invoke();
        }

        public void Heal(int amount)
        {
            if (amount < 0) amount = 0;
            Set(Current + amount);
        }

        /// Áp dụng delta máu của vật phẩm: dương thì hồi, âm thì trừ.
        public void Apply(int delta)
        {
            if (delta >= 0) Heal(delta);
            else TakeDamage(-delta);
        }

        private void Set(int value)
        {
            int clamped = value < 0 ? 0 : (value > Max ? Max : value);
            if (clamped == Current) return;
            Current = clamped;
            OnChanged?.Invoke(Current, Max);
        }
    }

    /// Mô hình điểm số.
    public class ScoreModel
    {
        public int Score { get; private set; }
        public event Action<int> OnScoreChanged;

        public void Add(int points)
        {
            Score += points;
            OnScoreChanged?.Invoke(Score);
        }
    }

    /// Mô hình mở khóa màn (tương ứng PlayerPrefs "unlocked_levels").
    public class LevelProgress
    {
        public int Count { get; }
        public int Unlocked { get; private set; }

        public LevelProgress(int count, int unlocked = 1)
        {
            Count = count;
            if (unlocked < 1) unlocked = 1;                        // save hỏng/thiếu -> tối thiểu mở màn 1
            if (count >= 1 && unlocked > count) unlocked = count;  // save hỏng số lớn -> không mở quá số màn
            Unlocked = unlocked;
        }

        public bool IsUnlocked(int index) => index >= 0 && index < Unlocked;

        /// Hoàn thành màn index: mở khóa màn kế nếu chưa mở.
        public void Complete(int index)
        {
            int next = index + 1;
            if (next < Count && next >= Unlocked)
                Unlocked = next + 1;
        }
    }
}
