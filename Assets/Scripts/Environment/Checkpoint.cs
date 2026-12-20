// Checkpoint.cs -- Điểm lưu vị trí hồi sinh
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Chạm vào thì ghi nhớ vị trí này làm điểm hồi sinh (CheckpointSystem đơn giản
/// do GameManager giữ). Có thể đặt nhiều checkpoint trong một màn.
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerCharacter>();
        if (player != null) GameManager.Instance.SetCheckpoint(transform.position);
    }
}
