using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxBackground : MonoBehaviour
{
    [Tooltip("0 = đứng yên, 0.3~0.7 = trôi chậm tạo chiều sâu, 1 = đi cùng camera")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxEffectX = 0.5f;

    [Tooltip("Chiều dọc: 1 = bám theo camera khi nhảy cao/xuống thấp, 0 = đứng yên")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxEffectY = 1f;

    private Transform cam;
    private float basePosX, basePosY;
    private float camStartX, camStartY;
    private float length;
    private float wrapOffset;

    private void Start()
    {
        if (Camera.main == null) return;
        cam = Camera.main.transform;

        basePosX = transform.position.x;
        basePosY = transform.position.y;
        camStartX = cam.position.x;
        camStartY = cam.position.y;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        length = sr.bounds.size.x;

        // Tự tạo thêm 2 tấm bên trái và bên phải để lặp vô tận không bị hở nền
        float localWidth = sr.sprite.bounds.size.x;
        CreateSideCopy(sr, -localWidth, "LeftCopy");
        CreateSideCopy(sr, localWidth, "RightCopy");
    }

    private void CreateSideCopy(SpriteRenderer source, float offsetX, string copyName)
    {
        GameObject copy = new GameObject(copyName);
        copy.transform.SetParent(transform, false);
        copy.transform.localPosition = new Vector3(offsetX, 0f, 0f);

        SpriteRenderer sr = copy.AddComponent<SpriteRenderer>();
        sr.sprite = source.sprite;
        sr.color = source.color;
        sr.sortingLayerID = source.sortingLayerID;
        sr.sortingOrder = source.sortingOrder;
        sr.flipX = source.flipX;
        sr.flipY = source.flipY;
    }

    private void LateUpdate()
    {
        if (cam == null || length <= 0.01f) return;

        float camDeltaX = cam.position.x - camStartX;
        float camDeltaY = cam.position.y - camStartY;

        float temp = camDeltaX * (1f - parallaxEffectX);
        while (temp - wrapOffset > length) wrapOffset += length;
        while (temp - wrapOffset < -length) wrapOffset -= length;

        float newX = basePosX + wrapOffset + (camDeltaX * parallaxEffectX);
        float newY = basePosY + (camDeltaY * parallaxEffectY);
        transform.position = new Vector3(newX, newY, transform.position.z);
    }
}