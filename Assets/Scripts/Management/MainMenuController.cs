// MainMenuController.cs -- Cầu nối cho các nút ở màn hình menu
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;
using UnityEngine.UI;

/// Đặt trên 1 object thường trong scene MainMenu (KHÔNG DontDestroyOnLoad).
/// Nút bấm trỏ vào đây thay vì trỏ thẳng vào LevelManager, nhờ vậy khi quay
/// lại menu nhiều lần nút vẫn hoạt động (luôn gọi tới singleton đang sống).
public class MainMenuController : MonoBehaviour
{
    [Header("Chọn màn (tùy chọn)")]
    [Tooltip("Panel chứa LevelSelectUI. Để trống nếu chưa làm phần chọn màn.")]
    [SerializeField] private GameObject levelSelectPanel;

    [Header("Nút Tiếp tục (tùy chọn)")]
    [Tooltip("Gán nút 'Tiếp tục' vào đây để tự khoá khi chưa có tiến độ.")]
    [SerializeField] private Button continueButton;

    private void Start()
    {
        // Ẩn panel chọn màn lúc mới vào menu.
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);

        // Khoá nút "Tiếp tục" khi người chơi chưa qua màn nào.
        if (continueButton != null && LevelManager.Instance != null)
            continueButton.interactable = LevelManager.Instance.HasProgress;
    }

    /// Bắt đầu chơi MỚI từ màn đầu tiên.
    public void StartGame()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.LoadLevel(0);
    }

    /// Tiếp tục: vào màn mới nhất đã mở khoá.
    public void ContinueGame()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.ContinueGame();
    }

    /// Mở màn bất kỳ theo chỉ số (dùng nếu cần gọi trực tiếp từ nút).
    public void LoadLevel(int index)
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.LoadLevel(index);
    }

    /// Mở bảng chọn màn.
    public void OpenLevelSelect()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
    }

    /// Đóng bảng chọn màn (gán cho nút "Quay lại" trong panel).
    public void CloseLevelSelect()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
    }

    /// Thoát game (chỉ có tác dụng trong bản build, không chạy trong Editor).
    public void QuitGame()
    {
        Application.Quit();
    }
}