// GradeCollectible.cs -- Vật phẩm điểm A / B / C / A+ / F
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// 5 loại vật phẩm theo "điểm môn học".
public enum GradeType { A, B, C, APlus, F }

/// Kế thừa Collectible: ghi đè Collect để cộng điểm và thay đổi máu.
/// Giá trị điểm/máu đặt ngay trong Inspector -> đổi cân bằng game không cần sửa code.
public class GradeCollectible : Collectible
{
    [SerializeField] private GradeType grade = GradeType.A;
    [Tooltip("Điểm cộng (hoặc trừ nếu âm) khi nhặt")]
    [SerializeField] private int scoreValue = 10;
    [Tooltip("Máu thay đổi: dương = hồi máu, âm = mất máu")]
    [SerializeField] private int healthDelta = 1;
    [Tooltip("Hiệu ứng khi nhặt (tuỳ chọn, có thể để trống)")]
    [SerializeField] private GameObject collectEffect;

    public GradeType Grade => grade;

    // Bảng giá trị gợi ý (máu tối đa 5):
    //  A   : +10 điểm, +1 máu
    //  B   :  +5 điểm,  0 máu
    //  C   :  +2 điểm,  0 máu
    //  A+  : +20 điểm, +2 máu
    //  F   : -10 điểm, -1 máu
    public override void Collect(PlayerCharacter player)
    {
        GameManager.Instance.AddScore(scoreValue);

        if (healthDelta > 0) player.Health.Heal(healthDelta);
        else if (healthDelta < 0) player.Health.TakeDamage(-healthDelta);

        if (collectEffect != null)
            Instantiate(collectEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
