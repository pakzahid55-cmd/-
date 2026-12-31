using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Local walk/run/jump controller for the Phase 01 waiting area.</summary>
public sealed class Phase01WaitingPlayerController : MonoBehaviour
{
    public CharacterController Controller { get; private set; }
    public Phase01CharacterPresentation Presentation { get; private set; }
    public Phase01LobbyCameraController CameraRig { get; set; }
    public bool LocalReady { get; set; }

    private float verticalVelocity;
    private bool jumpRequested;
    private bool runRequested;
    private int moveTouchId = -1;
    private Vector2 moveOrigin;
    private Vector2 touchMove = Vector2.zero;

    public void Initialize(Vector3 spawnPosition, CharacterDefinition definition)
    {
        transform.position = spawnPosition;
        Controller = gameObject.AddComponent<CharacterController>();
        Controller.height = 2f;
        Controller.radius = 0.35f;
        Controller.center = new Vector3(0f, 1f, 0f);
        Controller.stepOffset = 0.35f;

        GameObject model = CharacterFactory.Create(definition, Vector3.zero);
        model.name = definition.displayName + " waiting player";
        model.transform.SetParent(transform, false);
        model.transform.localPosition = Vector3.zero;
        Presentation = model.AddComponent<Phase01CharacterPresentation>();
        Presentation.Initialize();
    }

    public void RequestJump()
    {
        jumpRequested = true;
    }

    public void SetRun(bool value)
    {
        runRequested = value;
    }

    public void RotateModel(float degrees)
    {
        if (Presentation != null) Presentation.transform.Rotate(0f, degrees, 0f, Space.Self);
    }

    private void Update()
    {
        if (Controller == null) return;
        float deltaTime = Time.deltaTime;
        Vector2 input = ReadKeyboard();
        ReadTouchMovement();
        input += touchMove;
        input = Vector2.ClampMagnitude(input, 1f);
        bool sprint = runRequested || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        Vector3 direction = Vector3.zero;
        if (input.sqrMagnitude > 0.001f)
        {
            Camera camera = Camera.main;
            Vector3 forward = camera == null ? Vector3.forward : camera.transform.forward;
            Vector3 right = camera == null ? Vector3.right : camera.transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            direction = (forward * input.y + right * input.x).normalized;
            transform.rotation = Quaternion.LookRotation(direction);
        }

        if (Controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += -20f * deltaTime;
        if (jumpRequested && Controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(2f * 1.25f * 20f);
            jumpRequested = false;
        }

        float speed = sprint ? 6f : 3.2f;
        Vector3 motion = direction * speed * deltaTime;
        motion.y = verticalVelocity * deltaTime;
        Controller.Move(motion);
        if (Presentation != null) Presentation.Tick(deltaTime, direction.magnitude, sprint);
    }

    private Vector2 ReadKeyboard()
    {
        float horizontal = 0f;
        float vertical = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal += 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) vertical += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) vertical -= 1f;
        if (Input.GetKeyDown(KeyCode.Space)) RequestJump();
        return new Vector2(horizontal, vertical);
    }

    private void ReadTouchMovement()
    {
        touchMove = Vector2.zero;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began && touch.position.x < Screen.width * 0.45f && !IsPointerOverUI(touch.fingerId))
            {
                moveTouchId = touch.fingerId;
                moveOrigin = touch.position;
            }
            if (touch.fingerId != moveTouchId) continue;
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                moveTouchId = -1;
                touchMove = Vector2.zero;
            }
            else
            {
                Vector2 delta = (touch.position - moveOrigin) / 60f;
                touchMove = Vector2.ClampMagnitude(new Vector2(delta.x, -delta.y), 1f);
            }
        }
    }

    private static bool IsPointerOverUI(int fingerId)
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(fingerId);
    }
}
