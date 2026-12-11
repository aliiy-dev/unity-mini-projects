using UnityEngine;
using UnityEngine.InputSystem;

// O'yinchi (shar): ESDF / strelkalar bilan harakat, Space bilan sakrash.
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 15f;      // harakat kuchi
    public float jumpForce = 6f;   // sakrash kuchi

    Rigidbody rb;
    Vector2 moveInput;
    bool jumpQueued;
    Vector3 startPosition;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
    }

    // Update: har kadrda (frame) klaviaturani o'qiymiz
    void Update()
    {
        moveInput = Vector2.zero;

        var kb = Keyboard.current;
        if (kb != null)
        {
            // Boshqaruv bitta o'ngga surilgan: E = oldinga, S = chapga, D = orqaga, F = o'ngga
            if (kb.eKey.isPressed || kb.upArrowKey.isPressed) moveInput.y += 1;
            if (kb.dKey.isPressed || kb.downArrowKey.isPressed) moveInput.y -= 1;
            if (kb.fKey.isPressed || kb.rightArrowKey.isPressed) moveInput.x += 1;
            if (kb.sKey.isPressed || kb.leftArrowKey.isPressed) moveInput.x -= 1;
            if (kb.spaceKey.wasPressedThisFrame) jumpQueued = true;
        }

        var gp = Gamepad.current;
        if (gp != null)
        {
            moveInput += gp.leftStick.ReadValue();
            if (gp.buttonSouth.wasPressedThisFrame) jumpQueued = true;
        }

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }

    // FixedUpdate: fizika bilan ishlash uchun (doimiy vaqt oralig'ida chaqiriladi)
    void FixedUpdate()
    {
        if (!GameManager.IsPlaying)
        {
            jumpQueued = false;
            return;
        }

        // Kamera qayerga qarasa, "oldinga" o'sha tomon bo'ladi
        Vector3 forward = Vector3.forward, right = Vector3.right;
        if (Camera.main != null)
        {
            forward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
            right = Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up).normalized;
        }

        rb.AddForce((forward * moveInput.y + right * moveInput.x) * speed);

        if (jumpQueued && IsGrounded())
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        jumpQueued = false;

        // Maydondan tushib ketsa, boshiga qaytaramiz
        if (transform.position.y < -10f)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = startPosition;
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.6f);
    }
}
