// ScoreSubject.cs -- Mẫu Observer tường minh cho điểm số (tầng lõi thuần C#)
// Game 2D Platformer "HUST Jump" (đồ án môn OOP) - Thành viên 2: Nguyễn Hồng Nhung
//
// Vì sao có file này:
//   Game đang thông báo đổi điểm bằng C# event (một dạng Observer ngầm). File này
//   nâng lên Observer TƯỜNG MINH với vai trò chuẩn GoF: Subject giữ danh sách Observer,
//   có Attach/Detach/Notify. HUD (UI - TV2) chỉ cần implement IScoreObserver -> đây là
//   CẦU NỐI giữa lõi logic và lớp hiển thị, và dễ test (observer giả trong Unit Test).
using System;
using System.Collections.Generic;

namespace HustJump.Core
{
    /// OBSERVER: ai muốn nhận thông báo đổi điểm thì implement interface này.
    public interface IScoreObserver
    {
        void OnScoreChanged(int score);
    }

    /// SUBJECT: giữ điểm và phát thông báo cho mọi observer đã đăng ký.
    public class ScoreSubject
    {
        private readonly List<IScoreObserver> _observers = new List<IScoreObserver>();

        public int Score { get; private set; }

        public void Attach(IScoreObserver o)
        {
            if (o != null && !_observers.Contains(o))
            {
                _observers.Add(o);
                o.OnScoreChanged(Score); // đồng bộ ngay giá trị hiện tại
            }
        }

        public void Detach(IScoreObserver o) => _observers.Remove(o);

        public int ObserverCount => _observers.Count;

        /// Cộng điểm rồi thông báo tất cả observer.
        public void Add(int points)
        {
            Score += points;
            // sao chép để observer có thể Detach trong lúc nhận thông báo mà không lỗi
            foreach (var o in _observers.ToArray())
                o.OnScoreChanged(Score);
        }
    }
}
