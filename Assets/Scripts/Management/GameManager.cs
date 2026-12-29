using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public event Action<int> OnScoreChanged;

    // Composition Root: tạo GradeBook (GoF Factory/Registry + Strategy) ở lõi và
    // tiêm cho các MonoBehaviour dùng chung (DIP/DI) thay vì mỗi nơi tự new/hard-code.
    public HustJump.Core.GradeBook Grades { get; private set; }
    [SerializeField] private GameObject gameOverPanel;
    private Vector2 checkpoint;
    private PlayerCharacter player;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Score = 0;
        Grades = new HustJump.Core.GradeBook();   // tiêm luật điểm từ lõi (OCP: thêm/đổi luật qua Register)
        Time.timeScale = 1f;
    }

    private void Start()
    {
        player = FindFirstObjectByType<PlayerCharacter>();
        if (player != null) checkpoint = player.transform.position;

        // Nếu vừa bấm "Tiếp tục" có bản lưu dở -> khôi phục Điểm, Máu, Vị trí
        if (LevelManager.Instance != null &&
            LevelManager.Instance.TryConsumeSavedRun(out int savedScore, out int savedHp, out Vector2 savedPos))
        {
            Score = savedScore;
            OnScoreChanged?.Invoke(Score);

            if (player != null)
            {
                player.Health.SetHealth(savedHp);
                player.MoveTo(savedPos);
                checkpoint = savedPos;
            }
        }
    }

    public void AddScore(int value)
    {
        Score += value;
        OnScoreChanged?.Invoke(Score);
    }

    public void SetCheckpoint(Vector2 pos) => checkpoint = pos;

    public void OnPlayerFell(PlayerCharacter p)
    {
        p.Health.TakeDamage(1);
        if (p.Health.Current > 0) p.MoveTo(checkpoint);
    }

    public void OnPlayerDied(PlayerCharacter p)
    {
        if (LevelManager.Instance != null) LevelManager.Instance.ClearSavedRun();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else if (LevelManager.Instance != null)
        {
            LevelManager.Instance.ReloadLevel();
        }
    }

    public void CompleteLevel()
    {
        if (LevelManager.Instance != null) LevelManager.Instance.CompleteCurrentLevel();
    }
}