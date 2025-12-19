using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private InputManager input;

    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 8f;
    public float gravity = -9.81f * 2;
    public float jumpHeight = 3f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Camera Settings")]
    public float mouseSensitivity = 100f;

    Vector3 velocity;
    bool isGrounded;

    float xRotation = 0f;
    float yRotation = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<InputManager>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (PlayerStatus.Instance.isDead) return;
        HandleMovement();
        HandleLook();
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void HandleMovement()
    {
        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        Vector2 moveInput = input.MoveInput;
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        bool isMoving = moveInput.magnitude > 0.1f;

        float currentSpeed = walkSpeed;

        if (isMoving)
        {
            bool canSprint = input.SprintHeld && PlayerStatus.Instance.ConsumeStamina();

            if (canSprint)
            {
                currentSpeed = sprintSpeed;
                SoundManager.Instance.PlayRun();
            }
            else
            {
                currentSpeed = walkSpeed;
                SoundManager.Instance.PlayWalk();
            }
        }
        else
        {
            SoundManager.Instance.StopFootstep();
        }

        controller.Move(move * currentSpeed * Time.deltaTime);

        if (input.JumpPressed && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleLook()
    {
        if (UIManager.Instance.IsOpen || PauseMenuManager.IsPaused) return;
        LockCursor();
        Vector2 look = input.LookInput;
        float mouseX = look.x * mouseSensitivity * Time.deltaTime;
        float mouseY = look.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        yRotation += mouseX;
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}
