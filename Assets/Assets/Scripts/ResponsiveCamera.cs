using UnityEngine;

[ExecuteAlways]
public class ResponsiveCamera : MonoBehaviour
{
    public float targetWidth = 9f;
    public float unitsPerPixel = 0.01f;

    void Update()
    {
        float currentAspect = (float)Screen.width / Screen.height;
        Camera cam = GetComponent<Camera>();
        cam.orthographicSize = targetWidth / (2f * currentAspect);
    }
}
