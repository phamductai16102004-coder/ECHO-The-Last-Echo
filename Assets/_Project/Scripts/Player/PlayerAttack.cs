
using UnityEngine;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    [Header("References")]
    public SoundDetector soundDetector;
    public PlayerSound playerSound;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Transform attackPoint;

    [Header("Attack Settings")]
    public int attackDamage = 1;
    public float attackRange = 0.6f;
    public float attackCooldown = 0.5f;
    public LayerMask attackLayer;

    [Header("Debug Settings")]
    public bool enableKeyboardTest = true;
    public KeyCode testKey = KeyCode.F;

    private float lastAttackTime = -100f;
    private float attackPointX;

    void Awake()
    {
        if (playerSound == null) playerSound = GetComponent<PlayerSound>();
        if (soundDetector == null)
        {
            soundDetector =
                FindAnyObjectByType<SoundDetector>();
        }

        if (animator == null)
        {
            animator =
                GetComponentInChildren<Animator>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        if (attackPoint != null)
        {
            attackPointX = Mathf.Abs(
                attackPoint.localPosition.x
            );
        }
    }

    void OnEnable()
    {
        if (soundDetector != null)
        {
            soundDetector.OnShoutDetected += OnVoiceAction;
        }
    }

    void OnDisable()
    {
        if (soundDetector != null)
        {
            soundDetector.OnShoutDetected -= OnVoiceAction;
        }
    }

    void Update()
    {
        UpdateAttackDirection();

        if (GameModeManager.IsKeyboardMode &&
            Input.GetKeyDown(testKey))
        {
            Attack();
        }
    }

    void UpdateAttackDirection()
    {
        if (attackPoint == null ||
            spriteRenderer == null)
            return;

        Vector3 position =
            attackPoint.localPosition;

        position.x = spriteRenderer.flipX
            ? -attackPointX
            : attackPointX;

        attackPoint.localPosition = position;
    }

    void OnVoiceAction()
    {
        if (GameModeManager.IsVoiceMode) Attack();
    }

    public void Attack()
    {
        if (Time.timeScale == 0f)
            return;

        if (Time.time - lastAttackTime <
            attackCooldown)
            return;

        if (attackPoint == null)
        {
            Debug.LogWarning(
                "AttackPoint is missing!"
            );

            return;
        }

        lastAttackTime = Time.time;

        UpdateAttackDirection();

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        playerSound?.PlayAttackSound();
        Debug.Log("PLAYER ATTACK!");

        Collider2D[] hitObjects =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange,
                attackLayer
            );

        HashSet<IDamageable> damagedObjects =
            new HashSet<IDamageable>();

        foreach (Collider2D hit in hitObjects)
        {
            IDamageable target =
                hit.GetComponentInParent<IDamageable>();

            if (target != null &&
                damagedObjects.Add(target))
            {
                target.TakeDamage(attackDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRange
        );
    }
}
