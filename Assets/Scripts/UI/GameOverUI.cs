// GameOverUI.cs -- Nút trên màn hình Game Over
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;
using UnityEngine.SceneManagement;

/// Gắn vào panel Game Over. Nối 2 hàm này vào sự kiện OnClick của 2 nút.
/// Restart chạy được cả khi chưa có LevelManager (tải lại chính màn hiện tại).
public class GameOverUI : MonoBehaviour
{
    public void Restart()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null)
            LevelManager.Instance.ReloadLevel();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); // dự phòng
    }

    public void ToMenu()
    {
        Time.timeScale = 1f;
        if (LevelManager.Instance != null) LevelManager.Instance.GoToMenu();
    }
}
