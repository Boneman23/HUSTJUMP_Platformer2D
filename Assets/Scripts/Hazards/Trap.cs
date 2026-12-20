// Trap.cs -- Bẫy gây sát thương khi chạm (gai, cưa, dung nham...)
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Kế thừa Hazard: chạm vào thì trừ máu người chơi.
public class Trap : Hazard
{
    protected override void ApplyHazard(IDamageable target, Collider2D other)
    {
        target.TakeDamage(damage);
    }
}
