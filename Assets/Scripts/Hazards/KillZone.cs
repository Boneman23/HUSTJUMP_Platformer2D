// KillZone.cs -- Vùng "hố"/vực: rơi xuống thì quay về checkpoint
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Đặt một Collider2D (Is Trigger) kéo dài dưới đáy màn. Người chơi rơi vào
/// sẽ bị trừ 1 máu và hồi sinh tại checkpoint (hết máu thì GameManager xử lý).
[RequireComponent(typeof(Collider2D))]
public class KillZone : MonoBehaviour
{
    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerCharacter>();
        if (player != null) GameManager.Instance.OnPlayerFell(player);
    }
}
