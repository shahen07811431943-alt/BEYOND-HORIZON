using UnityEngine;
using BeyondHorizon.Realism;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace BeyondHorizon
{
public sealed class PrototypePlayerMotor : MonoBehaviour
{
    public Transform target;
    public SurvivalVitals vitals;
    public BeyondHorizon.Realism.PlayerResourceInventory inventory;
    private CharacterController controller;
    private float verticalVelocity;
    private Vector2 touchMove;
    private bool jumpQueued;
    private bool sprintHeld;

    private void Awake()
    {
        if (target) controller = target.GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (!target) return;
        if (!controller) controller = target.GetComponent<CharacterController>();
        if (!controller) return;

        float x = touchMove.x;
        float z = touchMove.y;
        bool sprint = sprintHeld;
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard != null)
        {
            x += (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
               - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
            z += (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
               - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
            if (keyboard.spaceKey.wasPressedThisFrame) jumpQueued = true;
            if (keyboard.eKey.wasPressedThisFrame) TryInteract();
            sprint |= keyboard.leftShiftKey.isPressed;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        x += Input.GetAxisRaw("Horizontal");
        z += Input.GetAxisRaw("Vertical");
        if (Input.GetButtonDown("Jump")) jumpQueued = true;
#endif
        Vector3 move = new Vector3(Mathf.Clamp(x, -1f, 1f), 0f, Mathf.Clamp(z, -1f, 1f));
        if (move.sqrMagnitude > 1f) move.Normalize();
        move = Quaternion.Euler(0f, Camera.main ? Camera.main.transform.eulerAngles.y : 0f, 0f) * move;

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (controller.isGrounded && jumpQueued && (!vitals || vitals.TryUseStamina(8f))) verticalVelocity = 6f;
        jumpQueued = false;
        bool canSprint = sprint && move.sqrMagnitude > 0.01f;
        if (canSprint && vitals) canSprint = vitals.TryUseStamina(16f * Time.deltaTime);
        float speed = canSprint ? 6.4f : 4.2f;
        verticalVelocity += Physics.gravity.y * Time.deltaTime;
        controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
        if (move.sqrMagnitude > 0.01f)
            target.rotation = Quaternion.Slerp(target.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);
    }

    private void TryInteract()
    {
        if (!target || !inventory) return;
        Collider[] nearby = Physics.OverlapSphere(target.position, 3.2f);
        GatherableResource nearest = null;
        float best = float.MaxValue;
        foreach (var hit in nearby)
        {
            if (!hit) continue;
            var resource = hit.GetComponentInParent<GatherableResource>();
            if (!resource) continue;
            float distance = resource.DistanceTo(target);
            if (distance < best) { best = distance; nearest = resource; }
        }
        if (nearest) nearest.TryCollect(inventory, target);
    }

    private void TryInteract()
    {
        if (!target || !inventory) return;
        Collider[] nearby = Physics.OverlapSphere(target.position, 3.2f);
        GatherableResource nearest = null;
        float best = float.MaxValue;
        foreach (var hit in nearby)
        {
            if (!hit) continue;
            var resource = hit.GetComponentInParent<GatherableResource>();
            if (!resource) continue;
            float distance = resource.DistanceTo(target);
            if (distance < best) { best = distance; nearest = resource; }
        }
        if (nearest) nearest.TryCollect(inventory, target);
    }

    private void OnGUI()
    {
        const int size = 64;
        float left = 24f;
        float bottom = Screen.height - 24f - size;
        GUIStyle button = new GUIStyle(GUI.skin.button) { fontSize = 24, fontStyle = FontStyle.Bold };
        GUIStyle label = new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.white } };
        GUI.Label(new Rect(20f, 16f, 360f, 30f), "BEYOND HORIZON | OFFLINE PROTOTYPE", label);

        touchMove = Vector2.zero;
        sprintHeld = GUI.RepeatButton(new Rect(Screen.width - 220f, Screen.height - 112f, 88f, 64f), "RUN", button);
        if (GUI.RepeatButton(new Rect(left + size, bottom - size - 8f, size, size), "UP", button)) touchMove.y += 1f;
        if (GUI.RepeatButton(new Rect(left + size, bottom + size + 8f, size, size), "DOWN", button)) touchMove.y -= 1f;
        if (GUI.RepeatButton(new Rect(left, bottom, size, size), "LEFT", button)) touchMove.x -= 1f;
        if (GUI.RepeatButton(new Rect(left + size * 2f, bottom, size, size), "RIGHT", button)) touchMove.x += 1f;
        if (GUI.Button(new Rect(Screen.width - 112f, Screen.height - 112f, 88f, 88f), "JUMP", button))
            jumpQueued = true;
        if (GUI.Button(new Rect(Screen.width - 220f, Screen.height - 190f, 196f, 58f), "COLLECT", button))
            TryInteract();
        if (GUI.Button(new Rect(Screen.width - 220f, Screen.height - 190f, 196f, 58f), "COLLECT", button))
            TryInteract();
    }
}

public sealed class PrototypeThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    [SerializeField] private float touchSensitivity = 0.16f;
    [SerializeField] private float mouseSensitivity = 2.2f;
    [SerializeField] private float pitch = 12f;
    [SerializeField] private float minPitch = -12f;
    [SerializeField] private float maxPitch = 55f;
    private float yaw;

    private void Start()
    {
        if (target) yaw = target.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (!target) return;
        Vector2 look = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        var screen = UnityEngine.InputSystem.Touchscreen.current;
        if (screen != null && screen.primaryTouch.press.isPressed)
        {
            Vector2 position = screen.primaryTouch.position.ReadValue();
            if (position.x > Screen.width * 0.35f && position.y > Screen.height * 0.22f)
                look += screen.primaryTouch.delta.ReadValue() * touchSensitivity;
        }
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
            look += mouse.delta.ReadValue() * mouseSensitivity * 0.1f;
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.position.x > Screen.width * 0.35f && touch.position.y > Screen.height * 0.22f && touch.phase == TouchPhase.Moved)
                look += touch.deltaPosition * touchSensitivity;
        }
        if (Input.GetMouseButton(1))
            look += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * mouseSensitivity * 10f;
#endif
        yaw += look.x;
        pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);
        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * 1.25f;
        Vector3 desired = focus + orbit * new Vector3(0f, 0.5f, -5.5f);
        transform.position = Vector3.Lerp(transform.position, desired, 10f * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
    }
}
}