// LevelSelectUI.cs -- Menu chọn màn, khoá/mở theo tiến độ
// Game 2D Platformer (đồ án môn OOP) 
using UnityEngine;
using UnityEngine.UI;

/// Sinh các nút chọn màn theo danh sách trong LevelManager. Màn chưa mở khoá
/// thì nút bị khoá (interactable = false) và hiện chữ "(Khoá)".
/// Dựng lại mỗi lần panel được bật (OnEnable) để trạng thái khoá luôn mới.
public class LevelSelectUI : MonoBehaviour
{
    [Tooltip("Prefab một nút (có component Button và một Text con).")]
    [SerializeField] private Button buttonPrefab;
    [Tooltip("Nơi chứa các nút (thường là một Panel có Layout Group).")]
    [SerializeField] private Transform container;

    [Header("Tuỳ biến thẻ màn chơi (tùy chọn)")]
    [Tooltip("Sprite riêng cho từng màn theo đúng thứ tự trong LevelManager.")]
    [SerializeField] private Sprite[] levelSprites;
    [Tooltip("Icon ổ khoá hiển thị trên thẻ chưa mở (nếu prefab có object con tên 'LockIcon').")]
    [SerializeField] private Sprite lockIconSprite;

    private void OnEnable()
    {
        Build();
    }

    private void Build()
    {
        var lm = LevelManager.Instance;
        if (lm == null || buttonPrefab == null || container == null) return;

        // Xoá nút cũ trước khi dựng lại (tránh nhân đôi khi mở panel nhiều lần).
        for (int i = container.childCount - 1; i >= 0; i--)
            Destroy(container.GetChild(i).gameObject);

        for (int i = 0; i < lm.LevelCount; i++)
        {
            int index = i; // tránh bẫy closure
            Button btn = Instantiate(buttonPrefab, container);

            bool unlocked = lm.IsUnlocked(index);
            string name = lm.DisplayName(index);

            if (levelSprites != null && index < levelSprites.Length && levelSprites[index] != null && btn.image != null)
            {
                btn.image.sprite = levelSprites[index];
                btn.image.type = Image.Type.Simple;
                btn.image.preserveAspect = true;
            }

            var lockTransform = btn.transform.Find("LockIcon");
            if (lockTransform != null)
            {
                lockTransform.gameObject.SetActive(!unlocked);
                if (lockIconSprite != null)
                {
                    var lockImg = lockTransform.GetComponent<Image>();
                    if (lockImg != null)
                    {
                        lockImg.sprite = lockIconSprite;
                        lockImg.preserveAspect = true;
                    }
                }
            }

            var label = btn.GetComponentInChildren<Text>();
            if (label != null)
            {
                bool hasLockIcon = lockTransform != null;
                label.text = (unlocked || hasLockIcon) ? name.ToUpper() : name + "  (Khoá)";
            }

            btn.interactable = unlocked;
            btn.onClick.AddListener(() => lm.LoadLevel(index));
        }
    }
}