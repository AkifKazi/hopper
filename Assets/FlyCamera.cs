using UnityEngine;

public class FlyCamera : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public float turnSpeed = 60f;
    public float mouseSensitivity = 2f;
    public bool showDebugUI = true;

    // Touch button states — set by UI buttons
    [HideInInspector] public bool btnForward, btnBack, btnLeft, btnRight;

    private float yaw, pitch;
    private Vector3 lastMousePos;

    void Start()
    {
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    void Update()
    {
        // --- MOUSE DRAG TO LOOK ---
        if (Input.GetMouseButtonDown(0))
            lastMousePos = Input.mousePosition;

        if (Input.GetMouseButton(0))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            yaw   += delta.x * mouseSensitivity * Time.deltaTime * 30f;
            pitch -= delta.y * mouseSensitivity * Time.deltaTime * 30f;
            pitch  = Mathf.Clamp(pitch, -80f, 80f);
            lastMousePos = Input.mousePosition;
        }

        // --- ARROW KEYS TO LOOK ---
        if (Input.GetKey(KeyCode.LeftArrow))  yaw   -= turnSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.RightArrow)) yaw   += turnSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.UpArrow))    pitch -= turnSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.DownArrow))  pitch += turnSpeed * Time.deltaTime;

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // --- MOVEMENT (keyboard + touch buttons) ---
        Vector3 move = Vector3.zero;

        if (Input.GetKey(KeyCode.W) || btnForward) move += transform.forward;
        if (Input.GetKey(KeyCode.S) || btnBack)    move -= transform.forward;
        if (Input.GetKey(KeyCode.A) || btnLeft)    move -= transform.right;
        if (Input.GetKey(KeyCode.D) || btnRight)   move += transform.right;
        if (Input.GetKey(KeyCode.E)) move += Vector3.up;
        if (Input.GetKey(KeyCode.Q)) move -= Vector3.up;

        transform.position += move * moveSpeed * Time.deltaTime;
    }

    // --- THESE ARE CALLED BY UI BUTTONS ---
    public void PressW(bool state) { btnForward = state; }
    public void PressS(bool state) { btnBack    = state; }
    public void PressA(bool state) { btnLeft    = state; }
    public void PressD(bool state) { btnRight   = state; }

    // void OnGUI()
    // {
    //     if (!showDebugUI) return;
    //     GUI.Box(new Rect(10, 10, 250, 80), "");
    //     GUI.Label(new Rect(20, 15, 230, 20), "Drag = Look | WASD/Buttons = Move");
    //     GUI.Label(new Rect(20, 35, 230, 20), "Arrows = Look | Q/E = Up/Down");
    //     GUI.Label(new Rect(20, 55, 230, 20), "Pos: " + transform.position.ToString("F1"));
    // }
}