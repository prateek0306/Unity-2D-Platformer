using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles all core player gameplay mechanics including:
/// - Horizontal movement
/// - Jump, double jump, and wall jump
/// - Wall sliding
/// - Gravity control for better jump feel
/// - Collision detection with ground and walls
/// - Audio and visual feedback (SFX + VFX)
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    // -------------------- MOVEMENT --------------------

    [Header("Movement")]
    [SerializeField] private float speed = 6f;        // Horizontal movement speed
    [SerializeField] private float jumpForce = 12f;   // Force applied when jumping

    // -------------------- JUMP FEEL --------------------

    [Header("Jump Feel")]
    [SerializeField] private float coyoteTime = 0.15f; // Grace period to jump after leaving ground
    private float coyoteTimeCounter;                   // Runtime counter for coyote time

    // -------------------- DOUBLE JUMP --------------------

    [Header("Double Jump")]
    [SerializeField] private int maxJumps = 2;         // Total allowed jumps (ground + air)
    private int jumpsRemaining;                         // Jumps left before landing

    // -------------------- GROUND CHECK --------------------

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;     // Position to check for ground
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;     // Layer used for ground detection

    private bool isGrounded;                            // Whether the player is on ground
    private bool wasGrounded;                           // Used to detect landing

    // -------------------- WALL CHECK --------------------

    [Header("Wall Check")]
    [SerializeField] private Transform wallCheck;       // Position to raycast from
    [SerializeField] private float wallCheckDistance = 0.3f;
    [SerializeField] private LayerMask wallLayer;       // Layer used for wall detection

    private bool isTouchingWall;                        // Whether the player is touching a wall

    // -------------------- WALL MOVEMENT --------------------

    [Header("Wall Movement")]
    [SerializeField] private float wallSlideSpeed = 2f;       // Max downward speed while sliding
    [SerializeField] private Vector2 wallJumpForce = new Vector2(6f, 10f);

    private bool isWallSliding;                         // Whether wall slide is active

    // -------------------- GRAVITY CONTROL --------------------

    [Header("Gravity")]
    [SerializeField] private float baseGravity = 2f;    // Normal gravity scale
    [SerializeField] private float fallMultiplier = 2f; // Extra gravity when falling
    [SerializeField] private float maxFallSpeed = 18f;  // Terminal velocity

    // -------------------- AUDIO --------------------

    [Header("SFX")]
    [SerializeField] private AudioSource sfxSource;     // Central audio source
    [SerializeField] private AudioClip footstepClip;   // Footstep sound
    [SerializeField] private AudioClip jumpClip;        // Jump & wall jump sound
    [SerializeField] private AudioClip wallSlideClip;   // Looping wall slide sound
    [SerializeField] private AudioClip landClip;        // Landing sound

    // -------------------- VISUAL EFFECTS --------------------

    [Header("VFX")]
    [SerializeField] private GameObject dustPrefab;     // Dust effect prefab for landing

    // -------------------- COMPONENT REFERENCES --------------------

    private Rigidbody2D body;                           // Physics body
    private PlayerControls controls;                    // Input System controls
    private Animator animator;                           // Animator controller
    private bool isFacingRight = true;                  // Sprite facing direction

    // -------------------- INITIALIZATION --------------------

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        controls = new PlayerControls();
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        controls.Player.Jump.performed -= OnJump;
        controls.Player.Disable();
    }

    // -------------------- UPDATE (LOGIC & STATE) --------------------

    private void Update()
    {
        // ----- Ground detection using physics overlap -----
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Detect landing (transition from air to ground)
        if (isGrounded && !wasGrounded)
        {
            sfxSource.PlayOneShot(landClip);
            SpawnDust();
        }

        // Reset jumps and coyote timer when grounded
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            jumpsRemaining = maxJumps;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        wasGrounded = isGrounded;

        // ----- Wall detection using directional raycast -----
        Vector2 dir = isFacingRight ? Vector2.right : Vector2.left;
        isTouchingWall = Physics2D.Raycast(
            wallCheck.position,
            dir,
            wallCheckDistance,
            wallLayer
        );

        // Determine if wall sliding should occur
        bool shouldWallSlide =
            isTouchingWall &&
            !isGrounded &&
            body.linearVelocity.y < 0;

        // Handle wall slide state transitions and audio
        if (shouldWallSlide && !isWallSliding)
        {
            isWallSliding = true;
            StartWallSlideSFX();
        }
        else if (!shouldWallSlide && isWallSliding)
        {
            isWallSliding = false;
            StopWallSlideSFX();
        }

        // ----- Animator parameter updates -----
        animator.SetFloat("Speed", Mathf.Abs(controls.Player.Move.ReadValue<Vector2>().x));
        animator.SetFloat("VerticalVelocity", body.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsWallSliding", isWallSliding);
    }

    // -------------------- FIXED UPDATE (PHYSICS) --------------------

    private void FixedUpdate()
    {
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();

        // Apply horizontal movement (disabled while wall sliding)
        if (!isWallSliding)
        {
            body.linearVelocity = new Vector2(
                moveInput.x * speed,
                body.linearVelocity.y
            );
        }

        // Flip sprite based on movement direction
        if (moveInput.x > 0 && !isFacingRight)
            Flip();
        else if (moveInput.x < 0 && isFacingRight)
            Flip();

        ApplyGravity();

        // Clamp fall speed while wall sliding
        if (isWallSliding)
        {
            body.linearVelocity = new Vector2(
                body.linearVelocity.x,
                Mathf.Max(body.linearVelocity.y, -wallSlideSpeed)
            );
        }
    }

    // -------------------- JUMP HANDLING --------------------

    /// <summary>
    /// Handles ground jump, air jump, and wall jump logic
    /// </summary>
    private void OnJump(InputAction.CallbackContext context)
    {
        // Wall jump has highest priority
        if (isWallSliding)
        {
            int wallDirection = isFacingRight ? -1 : 1;

            StopWallSlideSFX();

            body.linearVelocity = Vector2.zero;
            body.AddForce(
                new Vector2(wallJumpForce.x * wallDirection, wallJumpForce.y),
                ForceMode2D.Impulse
            );

            sfxSource.PlayOneShot(jumpClip);
            return;
        }

        // Ground or coyote-time jump
        if (isGrounded || coyoteTimeCounter > 0f)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
            body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            jumpsRemaining--;
            coyoteTimeCounter = 0f;
            sfxSource.PlayOneShot(jumpClip);
            return;
        }

        // Air jump (double jump)
        if (jumpsRemaining > 0)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
            body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            jumpsRemaining--;
            sfxSource.PlayOneShot(jumpClip);
        }
    }

    // -------------------- AUDIO HELPERS --------------------

    /// <summary>
    /// Plays a footstep sound (called via animation event)
    /// </summary>
    public void PlayFootstep()
    {
        // Safety checks
        if (!isGrounded || isWallSliding) return;
        if (footstepClip == null || sfxSource == null) return;

        sfxSource.PlayOneShot(footstepClip);
    }


    /// <summary>
    /// Starts looping wall slide sound
    /// </summary>
    private void StartWallSlideSFX()
    {
        if (sfxSource.clip == wallSlideClip && sfxSource.isPlaying) return;

        sfxSource.clip = wallSlideClip;
        sfxSource.loop = true;
        sfxSource.Play();
    }

    /// <summary>
    /// Stops wall slide sound
    /// </summary>
    private void StopWallSlideSFX()
    {
        if (sfxSource.clip == wallSlideClip)
        {
            sfxSource.Stop();
            sfxSource.loop = false;
            sfxSource.clip = null;
        }
    }

    // -------------------- VISUAL EFFECTS --------------------

    /// <summary>
    /// Spawns dust effect on landing
    /// </summary>
    private void SpawnDust()
    {
        if (dustPrefab != null)
            Instantiate(dustPrefab, groundCheck.position, Quaternion.identity);
    }

    // -------------------- GRAVITY CONTROL --------------------

    /// <summary>
    /// Applies custom gravity for better jump feel
    /// </summary>
    private void ApplyGravity()
    {
        if (body.linearVelocity.y < 0)
        {
            body.gravityScale = baseGravity * fallMultiplier;
            body.linearVelocity = new Vector2(
                body.linearVelocity.x,
                Mathf.Max(body.linearVelocity.y, -maxFallSpeed)
            );
        }
        else
        {
            body.gravityScale = baseGravity;
        }
    }

    // -------------------- SPRITE FLIP --------------------

    /// <summary>
    /// Flips player sprite based on movement direction
    /// </summary>
    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
