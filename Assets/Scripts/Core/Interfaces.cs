// Interfaces.cs -- Các interface dùng chung (minh hoạ tính trừu tượng của OOP)
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Đối tượng có thể nhận sát thương / hồi máu (nhân vật, kẻ địch...).
public interface IDamageable
{
    void TakeDamage(int amount);
    void Heal(int amount);
}

/// Vật thể có thể bị người chơi thu thập (vật phẩm điểm A/B/C/A+/F...).
public interface ICollectible
{
    void Collect(PlayerCharacter player);
}
