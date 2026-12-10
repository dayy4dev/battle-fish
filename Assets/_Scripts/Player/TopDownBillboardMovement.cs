using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class TopDownBillboardMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = -20f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool flipByHorizontalInput = true;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        Vector2 moveInput = ReadMoveInput();
        float h = moveInput.x;
        float v = moveInput.y;

        Vector3 moveDir = GetCameraRelativeMoveDirection(h, v);

        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 finalVelocity = moveDir * moveSpeed + Vector3.up * verticalVelocity.y;
        controller.Move(finalVelocity * Time.deltaTime);

        if (flipByHorizontalInput && spriteRenderer != null && Mathf.Abs(h) > 0.01f)
        {
            spriteRenderer.flipX = h < 0f;
        }
    }

    private Vector2 ReadMoveInput()
    {
        float x = 0f;
        float y = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
        }

        return new Vector2(x, y);
    }

    private Vector3 GetCameraRelativeMoveDirection(float horizontal, float vertical)
    {
        Vector3 inputDir = new Vector3(horizontal, 0f, vertical);
        if (inputDir.sqrMagnitude < 0.001f)
            return Vector3.zero;

        if (cameraTransform == null)
            return inputDir.normalized;

        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = cameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 worldDir = camForward * vertical + camRight * horizontal;
        return worldDir.sqrMagnitude > 1f ? worldDir.normalized : worldDir;
    }
}