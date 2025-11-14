using UnityEngine;

[ExecuteAlways]
public class SafeArea : MonoBehaviour
{
    RectTransform panel;
    Rect lastSafe = new Rect(0, 0, 0, 0);

    void Start()
    {
        panel = GetComponent<RectTransform>();
        ApplySafeArea(Screen.safeArea);
    }

    void Update()
    {
        if (Screen.safeArea != lastSafe)
            ApplySafeArea(Screen.safeArea);
    }

    void ApplySafeArea(Rect safe)
    {
        lastSafe = safe;

        Vector2 min = safe.position;
        Vector2 max = safe.position + safe.size;

        min.x /= Screen.width;
        min.y /= Screen.height;
        max.x /= Screen.width;
        max.y /= Screen.height;

        panel.anchorMin = min;
        panel.anchorMax = max;
    }
}
