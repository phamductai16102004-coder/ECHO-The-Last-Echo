
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    public enum EnemyState
    {
        Patrol,
        Chase,
        Attack
    }

    [Header("References")]
    public Transform player;
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public EnemySound enemySound;

    [Header("Animation Settings")]
    public bool spriteFacesRight = false;

    [Header("Movement Settings")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 2.5f;
    public float patrolDistance = 1.5f;

    [Header("Detection Settings")]
    public float detectionRange = 4f;
    public float attackRange = 0.9f;

    [Header("Attack Settings")]
    public int attackDamage = 1;
    public float attackCooldown = 1.5f;
    public float attackWindup = 0.4f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckDistance = 0.4f;
    public LayerMask groundLayer;

    [Header("Runtime Status")]
    public EnemyState currentState;
    public float distanceToPlayer;
    public bool isPreparingAttack;

    private Rigidbody2D rb;
    private PlayerHealth playerHealth;
    private EnemyHealth enemyHealth;

    private float startX;
    private int direction = 1;

    private float moveDirection;
    private float moveSpeed;

    private float nextAttackTime;
    private float attackTimer;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();

        if (enemySound == null)
        {
            enemySound = GetComponent<EnemySound>();
        }

        startX = transform.position.x;

        Transform visual = transform.Find("Visual");

        if (visual != null)
        {
            if (spriteRenderer == null ||
                spriteRenderer.transform == transform)
            {
                spriteRenderer =
                    visual.GetComponent<SpriteRenderer>();
            }

            if (animator == null)
            {
                animator =
                    visual.GetComponent<Animator>();
            }
        }

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        if (animator == null)
        {
            animator =
                GetComponentInChildren<Animator>();
        }
    }

    void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player != null)
        {
            playerHealth =
                player.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if (enemyHealth != null && enemyHealth.isDead)
        {
            StopEnemy();
            return;
        }

        if (player != null &&
            (playerHealth == null || !playerHealth.isDead))
        {
            distanceToPlayer = Vector2.Distance(
                transform.position,
                player.position
            );
        }
        else
        {
            distanceToPlayer = Mathf.Infinity;
        }

        UpdateState();

        // Huy don danh neu Player roi khoi tam.
        if (currentState != EnemyState.Attack &&
            isPreparingAttack)
        {
            CancelAttack();
        }

        switch (currentState)
        {
            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;
        }

        UpdateVisual();
    }

    void FixedUpdate()
    {
        if (enemyHealth != null && enemyHealth.isDead)
            return;

        float velocityX =
            moveDirection * moveSpeed;

        if (moveDirection != 0 &&
            !HasGroundAhead(moveDirection))
        {
            velocityX = 0;
        }

        rb.linearVelocity = new Vector2(
            velocityX,
            rb.linearVelocity.y
        );
    }

    void UpdateState()
    {
        if (distanceToPlayer <= attackRange)
        {
            currentState = EnemyState.Attack;
        }
        else if (distanceToPlayer <= detectionRange)
        {
            currentState = EnemyState.Chase;
        }
        else
        {
            currentState = EnemyState.Patrol;
        }
    }

    void Patrol()
    {
        if (transform.position.x >=
            startX + patrolDistance)
        {
            direction = -1;
        }
        else if (transform.position.x <=
                 startX - patrolDistance)
        {
            direction = 1;
        }

        if (!HasGroundAhead(direction))
        {
            direction *= -1;
        }

        moveDirection = direction;
        moveSpeed = patrolSpeed;
    }

    void Chase()
    {
        if (player == null)
        {
            moveDirection = 0;
            return;
        }

        float difference =
            player.position.x - transform.position.x;

        moveDirection =
            Mathf.Abs(difference) > 0.05f
            ? Mathf.Sign(difference)
            : 0f;

        moveSpeed = chaseSpeed;
    }

    void Attack()
    {
        moveDirection = 0;
        moveSpeed = 0;

        if (playerHealth == null ||
            playerHealth.isDead)
        {
            if (isPreparingAttack)
                CancelAttack();

            return;
        }

        // Dang chuan bi vung chuy.
        if (isPreparingAttack)
        {
            attackTimer += Time.deltaTime;

            if (attackTimer >= attackWindup)
            {
                isPreparingAttack = false;
                attackTimer = 0f;

                nextAttackTime =
                    Time.time + attackCooldown;

                // Phat am thanh vung chuy.
                if (enemySound != null)
                {
                    enemySound.PlayAttackSound();
                }

                // Kiem tra khoang cach truoc khi danh.
                if (distanceToPlayer <= attackRange)
                {
                    playerHealth.TakeDamage(
                        attackDamage
                    );

                    Debug.Log(
                        gameObject.name +
                        " ATTACKED PLAYER!"
                    );
                }
            }

            return;
        }

        // Bat dau mot don tan cong moi.
        if (Time.time >= nextAttackTime)
        {
            isPreparingAttack = true;
            attackTimer = 0f;

            if (animator != null)
            {
                animator.ResetTrigger(AttackHash);
                animator.SetTrigger(AttackHash);
            }
        }
    }

    void CancelAttack()
    {
        isPreparingAttack = false;
        attackTimer = 0f;

        nextAttackTime =
            Time.time + attackCooldown;

        if (animator != null)
        {
            animator.ResetTrigger(AttackHash);

            animator.Play(
                "Ogre_Idle",
                0,
                0f
            );
        }
    }

    // Dung toan bo hanh dong khi Enemy chet.
    public void StopEnemy()
    {
        moveDirection = 0f;
        moveSpeed = 0f;

        isPreparingAttack = false;
        attackTimer = 0f;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (animator != null &&
            animator.isActiveAndEnabled)
        {
            animator.SetFloat(SpeedHash, 0f);
            animator.ResetTrigger(AttackHash);
        }
    }

    bool HasGroundAhead(float checkDirection)
    {
        if (groundCheck == null)
            return true;

        Vector2 origin = groundCheck.position;

        float offset = Mathf.Abs(
            groundCheck.position.x -
            transform.position.x
        );

        origin.x = transform.position.x +
                   offset * checkDirection;

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );

        return hit.collider != null;
    }

    void UpdateVisual()
    {
        float speed = Mathf.Abs(rb.linearVelocity.x);

        if (currentState == EnemyState.Attack)
        {
            speed = 0f;
        }

        if (animator != null)
        {
            animator.SetFloat(SpeedHash, speed);
        }

        if (spriteRenderer == null)
            return;

        float facingDirection = moveDirection;

        if (currentState == EnemyState.Attack &&
            player != null)
        {
            facingDirection =
                player.position.x -
                transform.position.x;
        }

        if (Mathf.Abs(facingDirection) > 0.01f)
        {
            spriteRenderer.flipX = spriteFacesRight
                ? facingDirection < 0
                : facingDirection > 0;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawLine(
                groundCheck.position,
                groundCheck.position +
                Vector3.down * groundCheckDistance
            );
        }
    }
}
