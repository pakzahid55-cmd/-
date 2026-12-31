using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Orbit/inspect camera with mouse, touch and explicit UI rotation controls.</summary>
public sealed class Phase01LobbyCameraController : MonoBehaviour
{
    public Transform Target { get; private set; }
    public float Yaw = 0f;
    public float Pitch = 14f;
    public float Distance = 5.6f;

    private Camera controlledCamera;
    private int cameraTouchId = -1;
    private Vector2 lastTouchPosition;

    public void Initialize(Transform target, Camera camera)
    {
        Target = target;
        controlledCamera = camera;
        Apply();
    }

    public void RotateBy(float degrees)
    {
        Yaw += degrees;
        Apply();
    }

    public void ZoomBy(float amount)
    {
        Distance = Mathf.Clamp(Distance + amount, 3.2f, 10f);
        Apply();
    }

    public void Apply()
    {
        if (Target == null || controlledCamera == null) return;
        float yaw = Yaw * Mathf.Deg2Rad;
        float pitch = Mathf.Clamp(Pitch, 4f, 65f) * Mathf.Deg2Rad;
        float horizontal = Mathf.Cos(pitch) * Distance;
        Vector3 offset = new Vector3(Mathf.Sin(yaw) * horizontal, Mathf.Sin(pitch) * Distance, Mathf.Cos(yaw) * horizontal);
        controlledCamera.transform.position = Target.position + offset;
        controlledCamera.transform.LookAt(Target.position + Vector3.up * 0.85f);
    }

    private void Update()
    {
        ReadMouse();
        ReadTouch();
        Apply();
    }

    private void ReadMouse()
    {
        if (controlledCamera == null || IsPointerOverUI()) return;
        if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1)) return;
        float deltaX = Input.GetAxis("Mouse X");
        float deltaY = Input.GetAxis("Mouse Y");
        Yaw += deltaX * 18f;
        Pitch = Mathf.Clamp(Pitch - deltaY * 12f, 4f, 65f);
    }

    private void ReadTouch()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began && touch.position.x > Screen.width * 0.45f && !IsPointerOverUI(touch.fingerId))
            {
                cameraTouchId = touch.fingerId;
                lastTouchPosition = touch.position;
            }
            if (touch.fingerId != cameraTouchId) continue;
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                cameraTouchId = -1;
                continue;
            }
            Vector2 delta = touch.position - lastTouchPosition;
            lastTouchPosition = touch.position;
            Yaw += delta.x * 0.32f;
            Pitch = Mathf.Clamp(Pitch - delta.y * 0.20f, 4f, 65f);
        }
    }

    private static bool IsPointerOverUI(int fingerId = -1)
    {
        if (EventSystem.current == null) return false;
        return fingerId < 0 ? EventSystem.current.IsPointerOverGameObject() : EventSystem.current.IsPointerOverGameObject(fingerId);
    }
}
