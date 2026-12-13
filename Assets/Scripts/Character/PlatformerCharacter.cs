// PlatformerCharacter.cs -- Lớp cha trừu tượng cho mọi nhân vật trong game
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Lớp CƠ SỞ TRỪU TƯỢNG (abstract): gom phần chung của mọi nhân vật
/// (có vật lý + có máu). Người chơi hay kẻ địch đều kế thừa từ đây.
/// Minh hoạ: trừu tượng hoá + kế thừa trong OOP.
[RequireComponent(typeof(PhysicsController2D))]
[RequireComponent(typeof(Health))]
public abstract class PlatformerCharacter : MonoBehaviour
{
    protected PhysicsController2D physicsBody;
    protected Health health;

    public Health Health => health;

    protected virtual void Awake()
    {
        physicsBody = GetComponent<PhysicsController2D>();
        health = GetComponent<Health>();
    }

    protected virtual void OnEnable()  => health.OnDied += HandleDied;
    protected virtual void OnDisable() => health.OnDied -= HandleDied;

    /// Mỗi loại nhân vật tự quyết định chết thì làm gì (đa hình).
    protected abstract void HandleDied();
}
