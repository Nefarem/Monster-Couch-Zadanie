using UnityEngine;

public class ScreenBounds : MonoBehaviour
{
    public static Rect WorldRect { get; private set; }

    private void Awake()
    {
        UpdateWorldRect();
    }

    void Update()
    {
        UpdateWorldRect();
    }

    private static void UpdateWorldRect()
    {
        var mainCamera = Camera.main;
        
        if (!mainCamera) return;

        var size = mainCamera.orthographicSize;
        var halfW = size * mainCamera.aspect;
        var position = mainCamera.transform.position;

        WorldRect = new Rect(position.x - halfW, position.y - size, 2f * halfW, 2f * size);
    }

    public static Vector3 ClampInside(Vector3 pos, float padding)
    {
        var r = WorldRect;
        var x = Mathf.Clamp(pos.x, r.xMin + padding, r.xMax - padding);
        var y = Mathf.Clamp(pos.y, r.yMin + padding, r.yMax - padding);
        
        return new Vector3(x, y, pos.z);
    }
}
