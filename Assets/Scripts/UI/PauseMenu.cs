// PauseMenu.cs -- Tạm dừng trong màn chơi + về màn hình chính
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;

/// Đặt trên Canvas của mỗi màn chơi. Nhấn phím (mặc định Esc) hoặc nút Tạm
/// dừng để mở panel; dừng game bằng Time.timeScale = 0. Có nút Tiếp tục,
/// Chơi lại, và Về màn hình chính.
public class PauseMenu : MonoBehaviour
{
    [Tooltip("Panel tạm dừng (ẩn sẵn trong Inspector cũng được, script sẽ tự ẩn khi Start).")]
    [SerializeField] private GameObject pausePanel;
    [Tooltip("Phím bật/tắt tạm dừng.")]
    [SerializeField] private KeyCode toggleKey = KeyCode.Escape;

    public bool IsPaused { get; private set; }

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        IsPaused = false;
    }

    private void Update()
    {
        // Không cho tạm dừng khi đang ở màn Game Over (timeScale đã = 0 do chết).
        if (Input.GetKeyDown(toggleKey))
        {
            if (IsPaused) Resume();
            else Pause();
        }
    }

    /// Tạm dừng: hiện panel, dừng mọi chuyển động.
    public void Pause()
    {
        IsPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    /// Tiếp tục chơi.
    public void Resume()
    {
        IsPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    /// Chơi lại màn hiện tại.
    public void RestartLevel()
    {
        Time.timeScale = 1f; // phải trả lại trước khi đổi scene
        if (LevelManager.Instance != null) LevelManager.Instance.ReloadLevel();
    }

    /// Về màn hình chính (dừng game dở).
    public void ToMainMenu()
    {
        Time.timeScale = 1f; // QUAN TRỌNG: trả lại timeScale, nếu không menu sẽ bị "đứng"
        if (LevelManager.Instance != null) LevelManager.Instance.GoToMenu();
    }
}