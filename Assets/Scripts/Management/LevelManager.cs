using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Tooltip("Tên các scene màn chơi, đúng thứ tự chơi. Phải thêm vào Build Settings.")]
    [SerializeField] private string[] levelScenes;
    [Tooltip("Tên hiển thị (theo môn học), cùng thứ tự với levelScenes.")]
    [SerializeField] private string[] displayNames;
    [Tooltip("Tên scene menu chọn màn.")]
    [SerializeField] private string menuScene = "MainMenu";

    private const string KEY_UNLOCKED = "unlocked_levels";
    private const string KEY_HAS_SAVE = "has_saved_run";
    private const string KEY_SAVED_LEVEL = "saved_level";
    private const string KEY_SAVED_SCORE = "saved_score";
    private const string KEY_SAVED_HP = "saved_hp";
    private const string KEY_SAVED_X = "saved_pos_x";
    private const string KEY_SAVED_Y = "saved_pos_y";

    private bool pendingRestore;

    public int CurrentIndex { get; private set; }
    public int LevelCount => levelScenes != null ? levelScenes.Length : 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (!PlayerPrefs.HasKey(KEY_UNLOCKED)) PlayerPrefs.SetInt(KEY_UNLOCKED, 1);
    }

    public int UnlockedCount => PlayerPrefs.GetInt(KEY_UNLOCKED, 1);
    public bool IsUnlocked(int index) => index >= 0 && index < UnlockedCount;
    public bool HasSavedRun => PlayerPrefs.GetInt(KEY_HAS_SAVE, 0) == 1;

    /// Đã có tiến độ để "Tiếp tục" chưa (đã mở quá màn 1 HOẶC đang có màn chơi dở).
    public bool HasProgress => UnlockedCount > 1 || HasSavedRun;

    /// Tiếp tục: ưu tiên vào lại đúng màn đang chơi dở (kèm điểm/máu/vị trí); nếu không có thì vào màn mới nhất đã mở.
    public void ContinueGame()
    {
        if (LevelCount == 0) return;

        if (HasSavedRun)
        {
            pendingRestore = true;
            int idx = Mathf.Clamp(PlayerPrefs.GetInt(KEY_SAVED_LEVEL, 0), 0, LevelCount - 1);
            CurrentIndex = idx;
            SceneManager.LoadScene(levelScenes[idx]);
            return;
        }

        pendingRestore = false;
        int latestIdx = Mathf.Clamp(UnlockedCount - 1, 0, LevelCount - 1);
        LoadLevel(latestIdx);
    }

    public bool TryConsumeSavedRun(out int score, out int hp, out Vector2 pos)
    {
        if (!pendingRestore || !HasSavedRun)
        {
            score = 0; hp = 0; pos = Vector2.zero;
            return false;
        }

        pendingRestore = false;
        score = PlayerPrefs.GetInt(KEY_SAVED_SCORE, 0);
        hp = PlayerPrefs.GetInt(KEY_SAVED_HP, 5);
        pos = new Vector2(PlayerPrefs.GetFloat(KEY_SAVED_X, 0f), PlayerPrefs.GetFloat(KEY_SAVED_Y, 0f));
        return true;
    }

    public void SaveCurrentRun(int score, int hp, Vector2 pos)
    {
        PlayerPrefs.SetInt(KEY_HAS_SAVE, 1);
        PlayerPrefs.SetInt(KEY_SAVED_LEVEL, CurrentIndex);
        PlayerPrefs.SetInt(KEY_SAVED_SCORE, score);
        PlayerPrefs.SetInt(KEY_SAVED_HP, hp);
        PlayerPrefs.SetFloat(KEY_SAVED_X, pos.x);
        PlayerPrefs.SetFloat(KEY_SAVED_Y, pos.y);
        PlayerPrefs.Save();
    }

    public void ClearSavedRun()
    {
        pendingRestore = false;
        PlayerPrefs.SetInt(KEY_HAS_SAVE, 0);
        PlayerPrefs.Save();
    }

    public string DisplayName(int index)
    {
        if (displayNames != null && index >= 0 && index < displayNames.Length)
            return displayNames[index];
        return index >= 0 && index < LevelCount ? levelScenes[index] : "";
    }

    public void LoadLevel(int index)
    {
        if (index < 0 || index >= LevelCount || !IsUnlocked(index)) return;
        ClearSavedRun();
        CurrentIndex = index;
        SceneManager.LoadScene(levelScenes[index]);
    }

    public void ReloadLevel()
    {
        ClearSavedRun();
        SceneManager.LoadScene(levelScenes[CurrentIndex]);
    }

    public void CompleteCurrentLevel()
    {
        ClearSavedRun();
        int next = CurrentIndex + 1;

        if (next < LevelCount && next >= UnlockedCount)
        {
            PlayerPrefs.SetInt(KEY_UNLOCKED, next + 1);
            PlayerPrefs.Save();
        }

        if (next < LevelCount) LoadLevel(next);
        else SceneManager.LoadScene(menuScene);
    }

    public void GoToMenu()
    {
        // Nếu đang ở trong màn chơi và nhân vật còn sống -> lưu trạng thái chơi dở
        if (GameManager.Instance != null)
        {
            PlayerCharacter p = FindFirstObjectByType<PlayerCharacter>();
            if (p != null && p.Health.Current > 0)
                SaveCurrentRun(GameManager.Instance.Score, p.Health.Current, p.transform.position);
            else
                ClearSavedRun();
        }

        SceneManager.LoadScene(menuScene);
    }

    public void ResetProgress()
    {
        ClearSavedRun();
        PlayerPrefs.SetInt(KEY_UNLOCKED, 1);
        PlayerPrefs.Save();
    }
}