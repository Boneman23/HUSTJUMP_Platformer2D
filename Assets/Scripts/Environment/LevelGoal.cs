// LevelGoal.cs -- Đích cuối màn: chạm vào thì cổng mở rồi qua màn
// Game 2D Platformer (đồ án môn OOP) 
using System.Collections;
using UnityEngine;

/// Cổng cuối màn. Người chơi chạm vào -> đổi sang hình cổng mở (+ hiệu ứng),
/// chờ 'delay' giây rồi mới hoàn thành & chuyển màn.
[RequireComponent(typeof(Collider2D))]
public class LevelGoal : MonoBehaviour
{
    [Tooltip("Hình cổng khi mở (kéo sprite cổng mở vào đây)")]
    [SerializeField] private Sprite openSprite;
    [Tooltip("Hiệu ứng khi mở, ví dụ hạt lấp lánh (tuỳ chọn, có thể để trống)")]
    [SerializeField] private GameObject openEffect;
    [Tooltip("Chờ bao lâu (giây) sau khi cổng mở rồi mới qua màn")]
    [SerializeField] private float delay = 0.8f;

    private SpriteRenderer spriteRenderer;
    private bool triggered;

    private void Awake() => spriteRenderer = GetComponent<SpriteRenderer>();

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;                       // chỉ kích hoạt một lần
        var player = other.GetComponentInParent<PlayerCharacter>();
        if (player == null) return;

        triggered = true;
        StartCoroutine(OpenThenComplete());
    }

    private IEnumerator OpenThenComplete()
    {
        if (spriteRenderer != null && openSprite != null)
            spriteRenderer.sprite = openSprite;      // đổi sang cổng mở

        if (openEffect != null)
            Instantiate(openEffect, transform.position, Quaternion.identity);

        yield return new WaitForSeconds(delay);
        GameManager.Instance.CompleteLevel();
    }
}
