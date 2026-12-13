// PlayerCharacter.cs -- Nhân vật người chơi điều khiển
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Kế thừa PlatformerCharacter: đọc input bàn phím để di chuyển & nhảy.
/// Ghi đè HandleDied (đa hình) để báo GameManager xử lý khi hết máu.
public class PlayerCharacter : PlatformerCharacter
{
    private float horizontal;
    private SpriteRenderer sprite;
    private Animator animator;

    protected override void Awake()
    {
        base.Awake();
        sprite = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");           // A/D hoặc mũi tên
        if (Input.GetButtonDown("Jump")) physicsBody.Jump();   // phím Space

        if (sprite != null && horizontal != 0)
            sprite.flipX = horizontal < 0;                     // lật mặt theo hướng đi

        // Cập nhật tham số cho Animator (nếu có gắn).
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(horizontal));
            animator.SetBool("Grounded", physicsBody.IsGrounded);
            animator.SetFloat("VerticalVelocity", physicsBody.VerticalVelocity);
        }
    }

    private void FixedUpdate() => physicsBody.Move(horizontal);

    protected override void HandleDied()
    {
        GameManager.Instance.OnPlayerDied(this);
    }

    /// Hồi sinh tại vị trí checkpoint và nạp lại đầy máu (dùng khi vào màn).
    public void Respawn(Vector2 pos)
    {
        physicsBody.Teleport(pos);
        health.ResetHealth();
    }

    /// Chỉ dịch về checkpoint, GIỮ nguyên số máu hiện tại (dùng khi dính bẫy/rơi hố).
    public void MoveTo(Vector2 pos)
    {
        physicsBody.Teleport(pos);
    }
}
