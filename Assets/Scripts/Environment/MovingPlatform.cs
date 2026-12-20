// MovingPlatform.cs -- Nền di chuyển qua lại giữa hai điểm
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Nền chạy đi-về theo offset. Khi người chơi đứng lên, gắn làm con để
/// được "chở" theo; rời khỏi thì tách ra.
/// Cần một Collider2D thường (để đứng) + 1 Collider2D Is Trigger phía trên
/// để nhận biết người chơi (xem hướng dẫn).
public class MovingPlatform : MonoBehaviour
{
    [Tooltip("Độ dịch từ vị trí ban đầu đến điểm kia")]
    [SerializeField] private Vector2 offset = new Vector2(3f, 0f);
    [SerializeField] private float speed = 2f;

    private Vector2 pointA, pointB;

    private void Start()
    {
        pointA = transform.position;
        pointB = pointA + offset;
    }

    private void Update()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);
        transform.position = Vector2.Lerp(pointA, pointB, t);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerCharacter>();
        if (player != null) player.transform.SetParent(transform);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerCharacter>();
        if (player != null) player.transform.SetParent(null);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 a = Application.isPlaying ? (Vector3)pointA : transform.position;
        Vector3 b = a + (Vector3)offset;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawWireCube(b, Vector3.one * 0.3f);
    }
}
