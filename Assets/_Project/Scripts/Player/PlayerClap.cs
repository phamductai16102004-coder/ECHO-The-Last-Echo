
using UnityEngine;
using System.Collections.Generic;

public class PlayerClap : MonoBehaviour
{
    [Header("References")]
    public SoundDetector soundDetector;

    [Header("Clap Settings")]
    public float revealRadius = 4f;
    public float clapCooldown = 2f;

    public LayerMask hintLayer;

    [Header("Debug Settings")]
    public bool enableKeyboardTest = true;
    public KeyCode testKey = KeyCode.H;

    private float lastClapTime = -100f;

    void Awake()
    {
        if (soundDetector == null)
        {
            soundDetector =
                FindAnyObjectByType<SoundDetector>();
        }
    }

    void OnEnable()
    {
        if (soundDetector != null)
        {
            soundDetector.OnClapDetected += OnVoiceAction;
        }
    }

    void Update()
    {
        if (GameModeManager.IsKeyboardMode &&
            Input.GetKeyDown(testKey))
        {
            Clap();
        }
    }

    void OnVoiceAction()
    {
        if (GameModeManager.IsVoiceMode) Clap();
    }

    public void Clap()
    {
        if (Time.timeScale == 0f) return;
        if (Time.time - lastClapTime <
            clapCooldown)
        {
            return;
        }

        lastClapTime = Time.time;

        Debug.Log("PLAYER CLAP!");

        RevealNearbyHints();
    }

    void RevealNearbyHints()
    {
        Collider2D[] hitObjects =
            Physics2D.OverlapCircleAll(
                transform.position,
                revealRadius,
                hintLayer
            );

        HashSet<HintObject> revealedHints =
            new HashSet<HintObject>();

        foreach (Collider2D hit in hitObjects)
        {
            HintObject hint =
                hit.GetComponentInParent<HintObject>();

            if (hint != null &&
                revealedHints.Add(hint))
            {
                hint.RevealHint();
            }
        }
    }

    void OnDisable()
    {
        if (soundDetector != null)
        {
            soundDetector.OnClapDetected -= OnVoiceAction;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            revealRadius
        );
    }
}
