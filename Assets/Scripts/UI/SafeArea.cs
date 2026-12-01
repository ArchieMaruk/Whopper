using UnityEngine;

// Fits this RectTransform inside Screen.safeArea (camera cut-out, rounded corners,
// gesture bar). Put it on a full-screen panel that holds the UI. Re-applies if the
// safe area or screen size changes, e.g. on rotation.
[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    RectTransform rt;
    Rect lastArea;
    Vector2Int lastSize;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        Apply();
    }

    void Update()
    {
        if (Screen.safeArea != lastArea || Screen.width != lastSize.x || Screen.height != lastSize.y)
            Apply();
    }

    void Apply()
    {
        Rect area = Screen.safeArea;
        lastArea = area;
        lastSize = new Vector2Int(Screen.width, Screen.height);
        if (Screen.width == 0 || Screen.height == 0) return;

        Vector2 min = area.position;
        Vector2 max = area.position + area.size;
        min.x /= Screen.width;  min.y /= Screen.height;
        max.x /= Screen.width;  max.y /= Screen.height;

        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
