
using UnityEngine;

public class PlayerBreath : MonoBehaviour
{
    [Header("References")]
    public SpriteRenderer spriteRenderer;
    public SoundDetector soundDetector;

    [Header("Breath Settings")]
    public float pushRange = 3f;
    public float pushRadius = 0.8f;
    public float pushForce = 40f;

    public LayerMask pushableLayer;

    [Header("Debug Settings")]
    public bool enableKeyboardTest = true;
    public KeyCode testKey = KeyCode.G;

    [Header("Runtime Status")]
    public bool isBreathing;

    private bool keyboardBreathing;
    private bool microphoneBreathing;

    private PushableObject currentTarget;

    void Awake()
    {
        if (soundDetector == null)
        {
            soundDetector =
                FindAnyObjectByType<SoundDetector>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }
    }

    void OnEnable()
    {
        if (soundDetector != null)
        {
            soundDetector.OnBreathStarted += StartBreath;
            soundDetector.OnBreathStopped += StopBreath;

            microphoneBreathing = soundDetector.isBreathing;
        }
    }

    void Update()
    {
        // Kiem thu bang phim G
        keyboardBreathing =
            GameModeManager.IsKeyboardMode &&
            Input.GetKey(testKey);

        microphoneBreathing = GameModeManager.IsVoiceMode && soundDetector != null && soundDetector.isActiveAndEnabled && soundDetector.isBreathing;
        UpdateBreathState();
    }

    void FixedUpdate()
    {
        if (isBreathing)
        {
            PushObjects();
        }
    }

    public void StartBreath()
    {
        microphoneBreathing = GameModeManager.IsVoiceMode;
        UpdateBreathState();
    }

    public void StopBreath()
    {
        microphoneBreathing = false;
        UpdateBreathState();
    }

    void UpdateBreathState()
    {
        bool newState =
            Time.timeScale > 0f && (GameModeManager.IsKeyboardMode
            ? keyboardBreathing : microphoneBreathing);

        if (newState == isBreathing)
            return;

        isBreathing = newState;

        if (isBreathing)
        {
            Debug.Log("PLAYER BREATH STARTED!");
        }
        else
        {
            ReleaseTarget();

            Debug.Log("PLAYER BREATH STOPPED!");
        }
    }

    Vector2 GetDirection()
    {
        if (spriteRenderer != null &&
            spriteRenderer.flipX)
        {
            return Vector2.left;
        }

        return Vector2.right;
    }

    void PushObjects()
    {
        Vector2 direction = GetDirection();

        RaycastHit2D hit = Physics2D.CircleCast(
            transform.position,
            pushRadius,
            direction,
            pushRange,
            pushableLayer
        );

        PushableObject target = null;

        if (hit.collider != null)
        {
            target = hit.collider
                .GetComponentInParent<PushableObject>();
        }

        if (currentTarget != target)
        {
            ReleaseTarget();
            currentTarget = target;
        }

        if (currentTarget != null)
        {
            currentTarget.Push(
                direction,
                pushForce
            );
        }
    }

    void ReleaseTarget()
    {
        if (currentTarget != null)
        {
            currentTarget.LockMovement();
        }

        currentTarget = null;
    }

    void OnDisable()
    {
        if (soundDetector != null)
        {
            soundDetector.OnBreathStarted -= StartBreath;
            soundDetector.OnBreathStopped -= StopBreath;
        }

        keyboardBreathing = false;
        microphoneBreathing = false;
        isBreathing = false;

        ReleaseTarget();
    }

    void OnDrawGizmosSelected()
    {
        Vector2 direction = GetDirection();

        Vector3 start = transform.position;

        Vector3 end = start +
            (Vector3)(direction * pushRange);

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(start, pushRadius);
        Gizmos.DrawWireSphere(end, pushRadius);
        Gizmos.DrawLine(start, end);
    }
}
