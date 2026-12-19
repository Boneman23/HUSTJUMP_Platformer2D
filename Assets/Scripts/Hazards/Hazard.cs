// Hazard.cs -- Lớp cha trừu tượng cho vật gây hại (bẫy, gai...)
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Lớp cơ sở trừu tượng cho chướng ngại gây sát thương.
/// Bắt va chạm với bất kỳ IDamageable nào; cách gây hại để lớp con định nghĩa.
[RequireComponent(typeof(Collider2D))]
public abstract class Hazard : MonoBehaviour
{
    [SerializeField] protected int damage = 1;

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        var target = other.GetComponentInParent<IDamageable>();
        if (target != null) ApplyHazard(target, other);
    }

    protected abstract void ApplyHazard(IDamageable target, Collider2D other);
}
