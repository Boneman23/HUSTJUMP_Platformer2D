// HUD.cs -- Hiển thị điểm và máu trên màn chơi
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;
using UnityEngine.UI;

/// Gắn vào Canvas của màn chơi. Lắng nghe sự kiện đổi điểm/đổi máu để cập nhật.
/// Dùng UI Text cơ bản; nếu dùng TextMeshPro thì đổi kiểu trường cho phù hợp.
public class HUD : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    [SerializeField] private Text healthText;

    private PlayerCharacter player;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            UpdateScore(GameManager.Instance.Score);
        }

        player = FindFirstObjectByType<PlayerCharacter>();
        if (player != null)
        {
            player.Health.OnChanged += UpdateHealth;
            UpdateHealth(player.Health.Current, player.Health.Max);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnScoreChanged -= UpdateScore;
        if (player != null) player.Health.OnChanged -= UpdateHealth;
    }

    private void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = "Điểm: " + score;
    }

    private void UpdateHealth(int current, int max)
    {
        if (healthText != null) healthText.text = "Máu: " + current + "/" + max;
    }
}
