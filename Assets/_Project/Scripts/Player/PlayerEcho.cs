
using UnityEngine;
using System.Collections.Generic;

public class PlayerEcho : MonoBehaviour
{
    [Header("References")]
    public EchoVoiceDetector echoVoiceDetector;

    [Header("Echo Settings")]
    public float echoRadius = 5f;

    public float echoCooldown = 2f;

    public LayerMask echoLayer;

    [Header("Debug Settings")]
    public bool enableKeyboardTest = true;

    public KeyCode testKey = KeyCode.J;

    private float lastEchoTime = -100f;

    void Awake()
    {
        if (echoVoiceDetector == null)
        {
            echoVoiceDetector =
                FindAnyObjectByType<
                    EchoVoiceDetector
                >();
        }
    }

    void OnEnable()
    {
        if (echoVoiceDetector != null)
        {
            echoVoiceDetector.OnEchoDetected +=
                OnVoiceAction;
        }
    }

    void Update()
    {
        if (GameModeManager.IsKeyboardMode &&
            Input.GetKeyDown(testKey))
        {
            Echo();
        }
    }

    void OnVoiceAction()
    {
        if (GameModeManager.IsVoiceMode) Echo();
    }

    public void Echo()
    {
        if (Time.timeScale == 0f) return;
        if (Time.time - lastEchoTime <
            echoCooldown)
        {
            return;
        }

        lastEchoTime = Time.time;

        Debug.Log("PLAYER ECHO!");

        ActivateNearbyObjects();
    }

    void ActivateNearbyObjects()
    {
        Collider2D[] hitObjects =
            Physics2D.OverlapCircleAll(
                transform.position,
                echoRadius,
                echoLayer
            );

        HashSet<EchoInteractable> activatedObjects =
            new HashSet<EchoInteractable>();

        foreach (Collider2D hit in hitObjects)
        {
            EchoInteractable interactable =
                hit.GetComponentInParent<
                    EchoInteractable
                >();

            if (interactable != null &&
                activatedObjects.Add(interactable))
            {
                interactable.ActivateEcho();
            }
        }
    }

    void OnDisable()
    {
        if (echoVoiceDetector != null)
        {
            echoVoiceDetector.OnEchoDetected -=
                OnVoiceAction;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            echoRadius
        );
    }
}
