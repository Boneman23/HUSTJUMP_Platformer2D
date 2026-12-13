// PhysicsController2D.cs -- Xử lý di chuyển & va chạm nền của nhân vật
using UnityEngine;

/// Bọc Rigidbody2D: cung cấp Move / Jump / IsGrounded cho nhân vật.
/// Tách phần "vật lý" khỏi phần "điều khiển" để tái sử dụng cho mọi nhân vật.
[RequireComponent(typeof(Rigidbody2D))]
public class PhysicsController2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 14f;
    [Header("Kiểm tra chạm đất")]
    [SerializeField] private Transform groundCheck;      // đặt 1 object con ở chân nhân vật
    [SerializeField] private float groundRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;      // layer của nền/đất

    private Rigidbody2D rb;

    public bool IsGrounded { get; private set; }

    /// Vận tốc dọc: > 0 đang bay lên, < 0 đang rơi (dùng cho animation).
    public float VerticalVelocity => rb.linearVelocity.y;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        IsGrounded = groundCheck != null &&
                     Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }

    /// dir: -1 (trái), 0 (đứng), 1 (phải).
    public void Move(float dir)
    {
        // Unity 6 dùng linearVelocity. Bản cũ (2022 trở về trước) đổi thành velocity.
        rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
    }

    public void Jump()
    {
        if (IsGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    /// Dịch nhân vật tức thời (dùng khi hồi sinh về checkpoint).
    public void Teleport(Vector2 pos)
    {
        rb.linearVelocity = Vector2.zero;
        rb.position = pos;
        transform.position = pos;
    }

    // Vẽ vòng kiểm tra chạm đất trong Scene để dễ căn chỉnh.
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}
