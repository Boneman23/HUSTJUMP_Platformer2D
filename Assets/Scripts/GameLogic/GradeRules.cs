// GradeRules.cs -- Mẫu Strategy + Factory/Registry cho vật phẩm điểm (tầng lõi thuần C#)
// Game 2D Platformer "HUST Jump" (đồ án môn OOP) - Thành viên 2: Nguyễn Hồng Nhung
//
// Vì sao có file này:
//   GradeEffect.Of() cũ là một switch cố định -> muốn thêm loại điểm mới phải SỬA code cũ (vi phạm OCP).
//   Ở đây mỗi loại điểm là một "luật" (Strategy) đăng ký vào GradeBook (Factory/Registry),
//   nên thêm/đổi luật KHÔNG cần sửa lớp nào khác (Open/Closed + Live-OCP).
//   GradeBook.ApplyPickup là CẦU NỐI: nối luật điểm (TV2) với ScoreModel + HealthModel (lõi chung).
using System;
using System.Collections.Generic;

namespace HustJump.Core
{
    /// STRATEGY: trừu tượng "một loại điểm làm gì khi nhặt".
    public interface IGradeRule
    {
        GradeType Grade { get; }
        int Score { get; }        // điểm cộng (âm = trừ)
        int HealthDelta { get; }  // máu đổi (dương = hồi, âm = mất)
    }

    /// Một luật điểm cụ thể (dữ liệu hoá: có thể nạp từ JSON/Inspector).
    public sealed class GradeRule : IGradeRule
    {
        public GradeType Grade { get; }
        public int Score { get; }
        public int HealthDelta { get; }
        public GradeRule(GradeType grade, int score, int healthDelta)
        {
            Grade = grade;
            Score = score;
            HealthDelta = healthDelta;
        }
    }

    /// FACTORY + REGISTRY: nơi tạo & tra cứu luật điểm.
    /// Thêm loại điểm mới = Register(...) một luật mới -> KHÔNG sửa lớp này (OCP).
    public class GradeBook
    {
        private readonly Dictionary<GradeType, IGradeRule> _rules = new Dictionary<GradeType, IGradeRule>();

        /// Khởi tạo bảng mặc định (khớp GradeEffect.Of cũ -> không đổi cân bằng game).
        public GradeBook()
        {
            Register(new GradeRule(GradeType.A, 10, 1));
            Register(new GradeRule(GradeType.APlus, 20, 2));
            Register(new GradeRule(GradeType.B, 5, 0));
            Register(new GradeRule(GradeType.C, 2, 0));
            Register(new GradeRule(GradeType.F, -10, -1));
        }

        /// Đăng ký hoặc ghi đè một luật (đây chính là điểm mở rộng cho Live-OCP).
        public void Register(IGradeRule rule)
        {
            if (rule == null) throw new ArgumentNullException(nameof(rule));
            _rules[rule.Grade] = rule;
        }

        public bool Has(GradeType g) => _rules.ContainsKey(g);

        public IGradeRule Get(GradeType g)
        {
            if (_rules.TryGetValue(g, out var r)) return r;
            throw new KeyNotFoundException($"Chưa đăng ký luật cho loại điểm {g}");
        }

        /// CẦU NỐI: nhặt 1 vật phẩm -> cộng điểm vào ScoreModel và đổi máu HealthModel.
        public void ApplyPickup(GradeType g, ScoreModel score, HealthModel health)
        {
            if (score == null) throw new ArgumentNullException(nameof(score));
            if (health == null) throw new ArgumentNullException(nameof(health));
            var rule = Get(g);
            score.Add(rule.Score);
            health.Apply(rule.HealthDelta);
        }
    }
}
