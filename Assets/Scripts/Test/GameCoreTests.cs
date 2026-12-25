// GameCoreTests.cs -- Unit Test (NUnit) cho tầng logic thuần, tách Unity
// Game 2D Platformer "HUST Jump" (đồ án môn OOP) 
//
// 28 test, chạy ở Edit Mode (Window > General > Test Runner > EditMode > Run All).
// Không cần mở scene vì chỉ test lớp thuần trong HustJump.Core.
using NUnit.Framework;
using HustJump.Core;

namespace HustJump.Tests
{
    public class HealthModelTests
    {
        [Test] public void NewHealth_IsFull()
        {
            var h = new HealthModel(5);
            Assert.AreEqual(5, h.Current);
            Assert.IsFalse(h.IsDead);
        }

        [Test] public void TakeDamage_Reduces()
        {
            var h = new HealthModel(5);
            h.TakeDamage(2);
            Assert.AreEqual(3, h.Current);
        }

        [Test] public void TakeDamage_ClampsAtZero()
        {
            var h = new HealthModel(5);
            h.TakeDamage(10);
            Assert.AreEqual(0, h.Current);
            Assert.IsTrue(h.IsDead);
        }

        [Test] public void TakeDamage_NegativeTreatedAsZero()
        {
            var h = new HealthModel(5);
            h.TakeDamage(-3);
            Assert.AreEqual(5, h.Current);
        }

        [Test] public void TakeDamage_WhenZero_StaysZero()
        {
            var h = new HealthModel(5);
            h.TakeDamage(5);
            h.TakeDamage(1);
            Assert.AreEqual(0, h.Current);
        }

        [Test] public void Heal_Increases()
        {
            var h = new HealthModel(5);
            h.TakeDamage(3);   // 2
            h.Heal(1);         // 3
            Assert.AreEqual(3, h.Current);
        }

        [Test] public void Heal_ClampsAtMax()
        {
            var h = new HealthModel(5);
            h.TakeDamage(1);   // 4
            h.Heal(10);        // clamp 5
            Assert.AreEqual(5, h.Current);
        }

        [Test] public void Heal_WhenFull_NoChange()
        {
            var h = new HealthModel(5);
            h.Heal(2);
            Assert.AreEqual(5, h.Current);
        }

        [Test] public void Apply_Positive_Heals()
        {
            var h = new HealthModel(5);
            h.TakeDamage(3);   // 2
            h.Apply(2);        // 4
            Assert.AreEqual(4, h.Current);
        }

        [Test] public void Apply_Negative_Damages()
        {
            var h = new HealthModel(5);
            h.Apply(-1);
            Assert.AreEqual(4, h.Current);
        }

        [Test] public void TakeDamage_ToZero_RaisesOnDied()
        {
            var h = new HealthModel(5);
            bool died = false;
            h.OnDied += () => died = true;
            h.TakeDamage(5);
            Assert.IsTrue(died);
        }

        [Test] public void TakeDamage_RaisesOnChanged_WithValues()
        {
            var h = new HealthModel(5);
            int cur = -1, max = -1;
            h.OnChanged += (c, m) => { cur = c; max = m; };
            h.TakeDamage(2);
            Assert.AreEqual(3, cur);
            Assert.AreEqual(5, max);
        }

        [Test] public void Heal_RaisesOnChanged()
        {
            var h = new HealthModel(5);
            h.TakeDamage(2);   // 3
            int cur = -1;
            h.OnChanged += (c, m) => cur = c;
            h.Heal(1);         // 4
            Assert.AreEqual(4, cur);
        }

        [Test] public void NoChange_DoesNotRaiseOnChanged()
        {
            var h = new HealthModel(5);
            bool raised = false;
            h.OnChanged += (c, m) => raised = true;
            h.Heal(0);
            Assert.IsFalse(raised);
        }
    }

    public class GradeEffectTests
    {
        [Test] public void A_Gives_10_And_1()
        {
            var e = GradeEffect.Of(GradeType.A);
            Assert.AreEqual(10, e.score);
            Assert.AreEqual(1, e.health);
        }

        [Test] public void APlus_Gives_20_And_2()
        {
            var e = GradeEffect.Of(GradeType.APlus);
            Assert.AreEqual(20, e.score);
            Assert.AreEqual(2, e.health);
        }

        [Test] public void B_Gives_5_And_0()
        {
            var e = GradeEffect.Of(GradeType.B);
            Assert.AreEqual(5, e.score);
            Assert.AreEqual(0, e.health);
        }

        [Test] public void C_Gives_2_And_0()
        {
            var e = GradeEffect.Of(GradeType.C);
            Assert.AreEqual(2, e.score);
            Assert.AreEqual(0, e.health);
        }

        [Test] public void F_Gives_Minus10_And_Minus1()
        {
            var e = GradeEffect.Of(GradeType.F);
            Assert.AreEqual(-10, e.score);
            Assert.AreEqual(-1, e.health);
        }

        [Test] public void A_PlusHealth_IsPositive()
        {
            Assert.Greater(GradeEffect.Of(GradeType.A).health, 0);
        }

        [Test] public void F_IsOnlyNegativeScore()
        {
            Assert.Less(GradeEffect.Of(GradeType.F).score, 0);
            Assert.GreaterOrEqual(GradeEffect.Of(GradeType.C).score, 0);
        }
    }

    public class ScoreModelTests
    {
        [Test] public void NewScore_IsZero()
        {
            Assert.AreEqual(0, new ScoreModel().Score);
        }

        [Test] public void Add_Accumulates()
        {
            var s = new ScoreModel();
            s.Add(10); s.Add(5);
            Assert.AreEqual(15, s.Score);
        }

        [Test] public void Add_Negative_CanReduce()
        {
            var s = new ScoreModel();
            s.Add(10); s.Add(-10);  // nhặt F
            Assert.AreEqual(0, s.Score);
        }

        [Test] public void Add_RaisesEvent()
        {
            var s = new ScoreModel();
            int got = -1;
            s.OnScoreChanged += v => got = v;
            s.Add(7);
            Assert.AreEqual(7, got);
        }
    }

    public class LevelProgressTests
    {
        [Test] public void Default_OnlyFirstUnlocked()
        {
            var p = new LevelProgress(3);
            Assert.IsTrue(p.IsUnlocked(0));
            Assert.IsFalse(p.IsUnlocked(1));
        }

        [Test] public void IsUnlocked_False_ForOutOfRange()
        {
            var p = new LevelProgress(3);
            Assert.IsFalse(p.IsUnlocked(-1));
            Assert.IsFalse(p.IsUnlocked(5));
        }

        [Test] public void Complete_UnlocksNext()
        {
            var p = new LevelProgress(3);
            p.Complete(0);
            Assert.IsTrue(p.IsUnlocked(1));
            Assert.AreEqual(2, p.Unlocked);
        }

        [Test] public void Complete_LastLevel_DoesNotOverflow()
        {
            var p = new LevelProgress(3, unlocked: 3);
            p.Complete(2);   // màn cuối
            Assert.AreEqual(3, p.Unlocked);
        }

        [Test] public void Complete_AlreadyUnlocked_NoDoubleCount()
        {
            var p = new LevelProgress(3, unlocked: 3);
            p.Complete(0);   // chơi lại màn đã mở
            Assert.AreEqual(3, p.Unlocked);
        }
    }
}
