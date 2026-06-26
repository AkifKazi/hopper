using UnityEngine;

public class OrbitCameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Tooltip("Optional offset from target center. Useful if the hopper center is too low.")]
    public Vector3 targetOffset = Vector3.zero;

    [Header("Distance / Zoom")]
    public float currentDistance = 8f;
    public float minDistance = 3f;
    public float maxDistance = 14f;
    public float zoomSpeed = 4f;
    public float buttonZoomSpeed = 3f;

    [Header("Orbit Rotation")]
    public float yaw = 0f;

    [Tooltip("Vertical angle. 0 = horizontal view, 55 = view from height.")]
    public float pitch = 25f;

    public float mouseOrbitSpeed = 4f;
    public float touchOrbitSpeed = 0.15f;

    [Header("Angle Limits")]
    public float minPitch = 8f;
    public float maxPitch = 55f;

    [Header("Input")]
    public bool enableMouseDrag = true;
    public bool enableTouchDrag = true;
    public bool enableKeyboardWS = true;
    public bool enableMouseWheelZoom = true;

    [Header("Mouse Settings")]
    public int mouseButton = 0;
    public bool ignoreMouseWhenPointerOverUI = true;

    [Header("Smoothing")]
    public bool smoothMotion = true;
    public float smoothSpeed = 12f;

    [Header("Debug")]
    public bool showDebug = false;

    private float desiredDistance;
    private float desiredYaw;
    private float desiredPitch;

    private bool zoomingIn;
    private bool zoomingOut;

    private Vector2 lastTouchPosition;
    private bool hasLastTouchPosition;

    private void Start()
    {
        desiredDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        desiredYaw = yaw;
        desiredPitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        currentDistance = desiredDistance;
        yaw = desiredYaw;
        pitch = desiredPitch;

        ApplyCameraPosition(true);
    }

    private void Update()
    {
        if (target == null)
            return;

        HandleKeyboardInput();
        HandleButtonZoomInput();
        HandleMouseWheelInput();
        HandleMouseDragInput();
        HandleTouchDragInput();

        ClampValues();
        ApplyCameraPosition(false);

        if (showDebug)
        {
            Debug.Log("Orbit Camera | Distance: " + desiredDistance.ToString("F2") +
                      " | Yaw: " + desiredYaw.ToString("F1") +
                      " | Pitch: " + desiredPitch.ToString("F1"));
        }
    }

    private void HandleKeyboardInput()
    {
        if (!enableKeyboardWS)
            return;

        if (Input.GetKey(KeyCode.W))
        {
            desiredDistance -= zoomSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.S))
        {
            desiredDistance += zoomSpeed * Time.deltaTime;
        }
    }

    private void HandleButtonZoomInput()
    {
        if (zoomingIn)
        {
            desiredDistance -= buttonZoomSpeed * Time.deltaTime;
        }

        if (zoomingOut)
        {
            desiredDistance += buttonZoomSpeed * Time.deltaTime;
        }
    }

    private void HandleMouseWheelInput()
    {
        if (!enableMouseWheelZoom)
            return;

        float scroll = Input.mouseScrollDelta.y;

        if (Mathf.Abs(scroll) > 0.001f)
        {
            desiredDistance -= scroll * zoomSpeed;
        }
    }

    private void HandleMouseDragInput()
    {
        if (!enableMouseDrag)
            return;

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        if (Input.touchCount > 0)
            return;

        if (Input.GetMouseButton(mouseButton))
        {
            if (ignoreMouseWhenPointerOverUI && UnityEngine.EventSystems.EventSystem.current != null)
            {
                if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                    return;
            }

            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            desiredYaw += mouseX * mouseOrbitSpeed;
            desiredPitch -= mouseY * mouseOrbitSpeed;
        }
#endif
    }

    private void HandleTouchDragInput()
    {
        if (!enableTouchDrag)
            return;

        if (Input.touchCount != 1)
        {
            hasLastTouchPosition = false;
            return;
        }

        Touch touch = Input.GetTouch(0);

        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            {
                hasLastTouchPosition = false;
                return;
            }
        }

        if (touch.phase == TouchPhase.Began)
        {
            lastTouchPosition = touch.position;
            hasLastTouchPosition = true;
            return;
        }

        if (touch.phase == TouchPhase.Moved && hasLastTouchPosition)
        {
            Vector2 delta = touch.position - lastTouchPosition;

            desiredYaw += delta.x * touchOrbitSpeed;
            desiredPitch -= delta.y * touchOrbitSpeed;

            lastTouchPosition = touch.position;
        }

        if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            hasLastTouchPosition = false;
        }
    }

    private void ClampValues()
    {
        desiredDistance = Mathf.Clamp(desiredDistance, minDistance, maxDistance);
        desiredPitch = Mathf.Clamp(desiredPitch, minPitch, maxPitch);
    }

    private void ApplyCameraPosition(bool instant)
    {
        Vector3 center = target.position + targetOffset;

        Quaternion rotation = Quaternion.Euler(desiredPitch, desiredYaw, 0f);
        Vector3 desiredPosition = center - rotation * Vector3.forward * desiredDistance;

        if (instant || !smoothMotion)
        {
            transform.position = desiredPosition;
            transform.rotation = rotation;
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * smoothSpeed);
        }

        transform.LookAt(center);

        currentDistance = desiredDistance;
        yaw = desiredYaw;
        pitch = desiredPitch;
    }

    // UI button functions

    public void StartZoomIn()
    {
        zoomingIn = true;
    }

    public void StopZoomIn()
    {
        zoomingIn = false;
    }

    public void StartZoomOut()
    {
        zoomingOut = true;
    }

    public void StopZoomOut()
    {
        zoomingOut = false;
    }

    // Optional direct functions for normal OnClick buttons

    public void StepZoomIn()
    {
        desiredDistance -= buttonZoomSpeed * 0.25f;
        ClampValues();
    }

    public void StepZoomOut()
    {
        desiredDistance += buttonZoomSpeed * 0.25f;
        ClampValues();
    }
}