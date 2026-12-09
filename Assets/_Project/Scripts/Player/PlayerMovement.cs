
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Animation Settings")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public PlayerSound playerSound;
    private bool groundSoundInitialized, wasGrounded;
    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;

    private PlayerKnockback playerKnockback;

    void OnEnable() { groundSoundInitialized = false; moveInput = 0f; }

    void Start()
    {
        if (playerSound == null) playerSound = GetComponent<PlayerSound>();
        playerKnockback = GetComponent<PlayerKnockback>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Nhan dieu khien trai va phai
        moveInput = Input.GetAxisRaw("Horizontal");

        // Kiem tra mat dat
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        ) && rb.linearVelocity.y <= 0.01f;

        if (groundSoundInitialized && isGrounded && !wasGrounded) playerSound?.PlayLandSound();
        wasGrounded = isGrounded;
        groundSoundInitialized = true;

        // Nhay
        if (Input.GetKeyDown(KeyCode.Space) &&
    isGrounded &&
    (playerKnockback == null ||
     !playerKnockback.isKnockedBack))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
            playerSound?.PlayJumpSound();
        }

        // Cap nhat animation
        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);

        // Doi huong nhan vat
        if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
        }


    }

    void FixedUpdate()
    {
        if (playerKnockback != null &&
    playerKnockback.isKnockedBack)
        {
            return;
        }

        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );

    }

    public void Attack()
    {
        GetComponent<PlayerAttack>()?.Attack();
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }
    }
}
