// CameraFollow.cs -- Camera bám theo nhân vật (2D), tầm nhìn giữ nguyên
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Gắn vào Main Camera, kéo Player vào ô Target. Camera trượt mượt theo nhân
/// vật thay vì phải zoom out (tăng tầm nhìn). Có thể bật Giới hạn để camera
/// không trôi ra ngoài rìa màn chơi.
public class CameraFollow : MonoBehaviour
{
    [Header("Mục tiêu")]
    [SerializeField] private Transform target;              // Kéo Player vào đây
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
    [SerializeField] private bool followY = true;           // Bỏ tick nếu chỉ muốn đi ngang
    [SerializeField, Range(0f, 1f)] private float smoothTime = 0.15f; // 0 = dính cứng

    [Header("Giới hạn camera (tuỳ chọn)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private float minX, maxX, minY, maxY;

    private Vector3 velocity = Vector3.zero;

    private void Start()
    {
        // Tự tìm Player nếu quên gán (object có tag "Player")
        if (target == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float x = target.position.x + offset.x;
        float y = followY ? target.position.y + offset.y : transform.position.y;

        if (useBounds)
        {
            x = Mathf.Clamp(x, minX, maxX);
            y = Mathf.Clamp(y, minY, maxY);
        }

        Vector3 goal = new Vector3(x, y, transform.position.z); // giữ nguyên Z camera
        transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
    }
}