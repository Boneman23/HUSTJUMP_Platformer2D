// GameCoreIntegrationTests.cs -- Integration Test (NUnit) ghép nhiều thành phần lõi
// Game 2D Platformer "HUST Jump" (đồ án môn OOP) - Thành viên 2: Nguyễn Hồng Nhung
//
// Khác Unit Test (test 1 lớp): các test dưới đây ghép GradeBook + ScoreModel +
// HealthModel + ScoreSubject để kiểm "một lượt nhặt vật phẩm" chạy đúng từ đầu
// đến cuối. Chạy ở Edit Mode (Test Runner), không cần mở scene.
using NUnit.Framework;
using HustJump.Core;

namespace HustJump.Tests
{
    public class PickupIntegrationTests
    {
        [Test] public void Pickup_A_AddsScoreAndHeals()
        {
            var book = new GradeBook();
            var score = new ScoreModel();
            var hp = new HealthModel(5);
            hp.TakeDamage(3);                 // còn 2 máu
            book.ApplyPickup(GradeType.A, score, hp);
            Assert.AreEqual(10, score.Score);
            Assert.AreEqual(3, hp.Current);   // +1 máu
        }

        [Test] public void Pickup_F_ReducesScoreAndDamages()
        {
            var book = new GradeBook();
            var score = new ScoreModel();
            var hp = new HealthModel(5);
            book.ApplyPickup(GradeType.F, score, hp);
            Assert.AreEqual(-10, score.Score);
            Assert.AreEqual(4, hp.Current);   // -1 máu
        }

        [Test] public void Pickup_Sequence_C_then_F_NetResult()
        {
            var book = new GradeBook();
            var score = new ScoreModel();
            var hp = new HealthModel(5);
            book.ApplyPickup(GradeType.C, score, hp); // +2 điểm, 0 máu
            book.ApplyPickup(GradeType.F, score, hp); // -10 điểm, -1 máu
            Assert.AreEqual(-8, score.Score);
            Assert.AreEqual(4, hp.Current);
        }

        [Test] public void Pickup_FatalF_WhenLowHealth_Dies()
        {
            var book = new GradeBook();
            var score = new ScoreModel();
            var hp = new HealthModel(1);
            bool died = false;
            hp.OnDied += () => died = true;
            book.ApplyPickup(GradeType.F, score, hp); // -1 máu -> 0
            Assert.IsTrue(hp.IsDead);
            Assert.IsTrue(died);
        }

        [Test] public void Default_Rules_Match_GradeEffectTable()
        {
            // Strategy (GradeBook) phải khớp bảng GradeEffect.Of cũ -> không lệch cân bằng.
            var book = new GradeBook();
            foreach (GradeType g in System.Enum.GetValues(typeof(GradeType)))
            {
                var expect = GradeEffect.Of(g);
                var rule = book.Get(g);
                Assert.AreEqual(expect.score, rule.Score, $"score lệch ở {g}");
                Assert.AreEqual(expect.health, rule.HealthDelta, $"health lệch ở {g}");
            }
        }

        [Test] public void Register_NewOrOverrideRule_TakesEffect_WithoutEditingClass()
        {
            // Live-OCP: đổi luật điểm A thành +50/+3 chỉ bằng Register, không sửa GradeBook.
            var book = new GradeBook();
            book.Register(new GradeRule(GradeType.A, 50, 3));
            var score = new ScoreModel();
            var hp = new HealthModel(5);
            hp.TakeDamage(4);                 // còn 1
            book.ApplyPickup(GradeType.A, score, hp);
            Assert.AreEqual(50, score.Score);
            Assert.AreEqual(4, hp.Current);   // +3, clamp dưới Max
        }
    }

    public class ScoreObserverIntegrationTests
    {
        private class SpyObserver : IScoreObserver
        {
            public int Last = int.MinValue;
            public int Calls = 0;
            public void OnScoreChanged(int score) { Last = score; Calls++; }
        }

        [Test] public void Attach_ReceivesInitial_ThenUpdates()
        {
            var subject = new ScoreSubject();
            var hud = new SpyObserver();
            subject.Attach(hud);              // nhận ngay giá trị hiện tại (0)
            Assert.AreEqual(0, hud.Last);
            subject.Add(10);
            Assert.AreEqual(10, hud.Last);
        }

        [Test] public void Detach_StopsReceiving()
        {
            var subject = new ScoreSubject();
            var hud = new SpyObserver();
            subject.Attach(hud);
            subject.Detach(hud);
            subject.Add(7);
            Assert.AreEqual(0, hud.Last);     // vẫn là giá trị lúc Attach, không nhận 7
        }

        [Test] public void MultipleObservers_AllNotified()
        {
            var subject = new ScoreSubject();
            var a = new SpyObserver();
            var b = new SpyObserver();
            subject.Attach(a);
            subject.Attach(b);
            subject.Add(5);
            Assert.AreEqual(5, a.Last);
            Assert.AreEqual(5, b.Last);
        }

        [Test] public void Attach_SameObserverTwice_CountsOnce()
        {
            var subject = new ScoreSubject();
            var hud = new SpyObserver();
            subject.Attach(hud);
            subject.Attach(hud);
            Assert.AreEqual(1, subject.ObserverCount);
        }
    }
}
