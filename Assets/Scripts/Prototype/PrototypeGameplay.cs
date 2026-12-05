using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace BeyondHorizon
{
public sealed class PrototypePlayerMotor : MonoBehaviour
{
    public Transform target;
    private CharacterController controller;
    private float verticalVelocity;
    private Vector2 touchMove;
    private bool jumpQueued;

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
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard != null)
        {
            x += (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
               - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
            z += (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
               - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
            if (keyboard.spaceKey.wasPressedThisFrame) jumpQueued = true;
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
        if (controller.isGrounded && jumpQueued) verticalVelocity = 6f;
        jumpQueued = false;
        verticalVelocity += Physics.gravity.y * Time.deltaTime;
        controller.Move((move * 4.2f + Vector3.up * verticalVelocity) * Time.deltaTime);
        if (move.sqrMagnitude > 0.01f)
            target.rotation = Quaternion.Slerp(target.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);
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
        if (GUI.RepeatButton(new Rect(left + size, bottom - size - 8f, size, size), "UP", button)) touchMove.y += 1f;
        if (GUI.RepeatButton(new Rect(left + size, bottom + size + 8f, size, size), "DOWN", button)) touchMove.y -= 1f;
        if (GUI.RepeatButton(new Rect(left, bottom, size, size), "LEFT", button)) touchMove.x -= 1f;
        if (GUI.RepeatButton(new Rect(left + size * 2f, bottom, size, size), "RIGHT", button)) touchMove.x += 1f;
        if (GUI.Button(new Rect(Screen.width - 112f, Screen.height - 112f, 88f, 88f), "JUMP", button))
            jumpQueued = true;
    }
}

public sealed class PrototypeThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    private void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.position + target.rotation * new Vector3(0f, 3.0f, -5.5f);
        transform.position = Vector3.Lerp(transform.position, desired, 8f * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1.1f);
    }
}
}
