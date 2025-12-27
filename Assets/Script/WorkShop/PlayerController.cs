using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float rotationSmoothTime = 0.15f;

    [Header("Jump & Gravity")]
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = -30f;
    [SerializeField] private float groundedStickForce = -5f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.25f;

    private CharacterController controller;
    private Transform cam;
    private Animator animator;

    private Vector3 velocity;
    private float rotationVelocity;
    private bool isSprinting;
    private bool isJumpStarting;
    private bool isGrounded;

    private InputSystem_Actions input;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main.transform;
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        input = new InputSystem_Actions();
        input.Player.Enable();

        input.Player.Jump.performed += _ => Jump();
        input.Player.Sprint.performed += _ => isSprinting = true;
        input.Player.Sprint.canceled += _ => isSprinting = false;
    }

    private void OnDisable()
    {
        input.Player.Disable();
    }

    private void Update()
    {
        GroundCheck();
        HandleMovement();
        ApplyGravity();
        if(!isGrounded)
        {
            
            animator.SetBool("JumpAir", true);
        }
        
        controller.Move(velocity * Time.deltaTime);

        
    }

    // =========================
    // Ground Check (NO FAIL)
    // =========================
    private void GroundCheck()
    {
        Vector3 footPosition = new Vector3(
            controller.bounds.center.x,
            controller.bounds.min.y + 0.05f,
            controller.bounds.center.z
        );

        isGrounded = Physics.CheckSphere(
            footPosition,
            groundCheckRadius,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = groundedStickForce;
        }
    }

    // =========================
    // Jump
    // =========================
    private void Jump()
    {
        Debug.Log("[JUMP] pressed | grounded=" + isGrounded);

        if (!isGrounded) return;

        velocity.y = jumpForce;
        animator.SetBool("Jump", true);
        isGrounded = false;

        Debug.Log("[JUMP] SUCCESS");
    }
    public void OnJumpStartEnd()
    {
        isJumpStarting = false;
        animator.SetBool("JumpStart", false);
        animator.SetBool("JumpAir", true);
    }

    // =========================
    // Gravity
    // =========================
    private void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
    }

    // =========================
    // Movement
    // =========================
    private void HandleMovement()
    {
        Vector2 inputDir = input.Player.Move.ReadValue<Vector2>();
        Vector3 direction = new Vector3(inputDir.x, 0f, inputDir.y);

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            float speed = isSprinting ? sprintSpeed : moveSpeed;

            velocity.x = moveDir.x * speed;
            velocity.z = moveDir.z * speed;
        }
        else
        {
            velocity.x = 0;
            velocity.z = 0;
        }

        animator.SetFloat("Speed", direction.magnitude);
    }

    // =========================
    // Gizmos (Debug Visual)
    // =========================
    private void OnDrawGizmos()
    {
        if (controller == null) return;

        Vector3 footPosition = new Vector3(
            controller.bounds.center.x,
            controller.bounds.min.y + 0.05f,
            controller.bounds.center.z
        );

        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(footPosition, groundCheckRadius);
    }
}
