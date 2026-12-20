// Collectible.cs -- Lớp cha trừu tượng cho mọi vật phẩm thu thập
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Lớp cơ sở trừu tượng cho vật phẩm. Tự bắt va chạm với người chơi,
/// còn "thu thập thì làm gì" để lớp con định nghĩa (đa hình).
[RequireComponent(typeof(Collider2D))]
public abstract class Collectible : MonoBehaviour, ICollectible
{
    // Khi gắn script, tự bật Is Trigger cho Collider.
    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerCharacter>();
        if (player != null) Collect(player);
    }

    public abstract void Collect(PlayerCharacter player);
}
