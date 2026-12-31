using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Phase = UnityEngine.InputSystem.TouchPhase;

[DefaultExecutionOrder(-100)]
public class TouchCameraController : MonoBehaviour
{
    [SerializeField] private Transform playerBody;
    [SerializeField] private Transform cameraBody;
    [SerializeField] private float touchSensitivity = 80f;
    [SerializeField] private float upperLookLimit = 80f;
    [SerializeField] private float lowerLookLimit = -80f;
    [SerializeField, Min(0f)] private float followTime = 0.12f;

    private PlayerMovementController movement;
    private int finger = -1;
    private float pitch, yaw, yawSpeed;
    private bool initialized;
#if UNITY_EDITOR
    private bool dragging;
#endif

    private void Awake()
    {
        if (playerBody != null)
            movement = playerBody.GetComponent<PlayerMovementController>();
        if (movement == null || cameraBody == null || playerBody.IsChildOf(cameraBody))
        {
            Debug.LogError("Assign Player Body (movement root) and a separate Camera Pivot under Player.", this);
            enabled = false;
            return;
        }
        pitch = Mathf.DeltaAngle(0f, cameraBody.localEulerAngles.x);
    }

    private void OnEnable() => EnhancedTouchSupport.Enable();

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
        finger = -1;
        initialized = false;
        yawSpeed = 0f;
#if UNITY_EDITOR
        dragging = false;
#endif
    }

    private readonly System.Collections.Generic.List<RaycastResult> hits = new System.Collections.Generic.List<RaycastResult>();

    private bool OverUI(Vector2 position)
    {
        var events = EventSystem.current;
        if (events == null) return false;
        events.RaycastAll(new PointerEventData(events) { position = position }, hits);
        foreach (var hit in hits)
            if (hit.module is UnityEngine.UI.GraphicRaycaster) return true;
        return false;
    }

    private void Update()
    {
        var touches = Touch.activeTouches;
        if (touches.Count == 0) finger = -1;
        foreach (var t in touches)
        {
            if (t.phase == Phase.Began && finger == -1 &&
                t.screenPosition.x > Screen.width * 0.5f &&
                !OverUI(t.screenPosition))
                finger = t.touchId;

            if (t.touchId != finger) continue;
            if (t.phase == Phase.Moved) RotateView(t.delta);
            if (t.phase == Phase.Ended || t.phase == Phase.Canceled) finger = -1;
        }
#if UNITY_EDITOR
        var mouse = Mouse.current;
        if (mouse == null || touches.Count > 0) { dragging = false; return; }
        if (mouse.leftButton.wasPressedThisFrame)
            dragging = mouse.position.ReadValue().x > Screen.width * 0.5f &&
                !OverUI(mouse.position.ReadValue());
        if (!mouse.leftButton.isPressed) dragging = false;
        if (dragging) RotateView(mouse.delta.ReadValue());
#endif
    }

    private void RotateView(Vector2 delta)
    {
        float scale = touchSensitivity / Mathf.Max(1, Screen.height);
        movement.Turn(delta.x * scale);
        pitch = Mathf.Clamp(pitch - delta.y * scale, lowerLookLimit, upperLookLimit);
    }

    private void LateUpdate()
    {
        if (!initialized || followTime <= 0f)
        {
            yaw = movement.Heading;
            yawSpeed = 0f;
            initialized = true;
        }
        else
            yaw = Mathf.SmoothDampAngle(yaw, movement.Heading, ref yawSpeed, followTime);

        cameraBody.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}

