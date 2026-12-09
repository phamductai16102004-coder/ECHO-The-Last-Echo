
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class EchoSwitch : EchoInteractable
{
    [Header("References")]
    public AncientGate targetGate;
    public Transform echoGem;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip activationSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    [Header("Activation Settings")]
    public bool activateOnce = true;

    [Header("Gem Rise Settings")]
    [Min(0f)]
    public float riseHeight = 0.5f;

    [Min(0.01f)]
    public float riseDuration = 0.5f;

    [Header("Gem Floating Settings")]
    public float floatAmplitude = 0.08f;
    public float floatSpeed = 2f;

    [Header("Runtime Status")]
    public bool isActivated;
    public bool isRising;

    private Vector3 gemStartPosition;
    private Vector3 gemFloatPosition;

    private float floatTimer;

    void Awake()
    {
        isActivated = false;
        isRising = false;

        // Lay AudioSource
        if (audioSource == null)
        {
            audioSource =
                GetComponent<AudioSource>();
        }

        if (echoGem != null)
        {
            gemStartPosition =
                echoGem.localPosition;

            gemFloatPosition =
                gemStartPosition +
                Vector3.up * riseHeight;

            echoGem.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!isActivated ||
            isRising ||
            echoGem == null)
        {
            return;
        }

        FloatGem();
    }

    public override void ActivateEcho()
    {
        if (activateOnce && isActivated)
        {
            return;
        }

        if (!isActivated)
        {
            isActivated = true;

            // Phat am thanh kich hoat
            PlayActivationSound();

            // Hien thi va nang gem
            if (echoGem != null)
            {
                StartCoroutine(RiseGem());
            }
        }

        // Mo cong
        if (targetGate != null)
        {
            targetGate.OpenGate();
        }
        else
        {
            Debug.LogWarning(
                "Target Gate is missing!"
            );
        }

        Debug.Log("ECHO SWITCH ACTIVATED!");
    }

    private void PlayActivationSound()
    {
        if (audioSource != null &&
            activationSound != null)
        {
            audioSource.PlayOneShot(
                activationSound,
                soundVolume
            );
        }
    }

    private IEnumerator RiseGem()
    {
        isRising = true;

        echoGem.localPosition =
            gemStartPosition;

        echoGem.gameObject.SetActive(true);

        float elapsedTime = 0f;

        float duration =
            Mathf.Max(0.01f, riseDuration);

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsedTime / duration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            echoGem.localPosition =
                Vector3.Lerp(
                    gemStartPosition,
                    gemFloatPosition,
                    t
                );

            yield return null;
        }

        echoGem.localPosition =
            gemFloatPosition;

        floatTimer = 0f;
        isRising = false;
    }

    private void FloatGem()
    {
        floatTimer += Time.deltaTime;

        float offsetY =
            Mathf.Sin(floatTimer * floatSpeed)
            * floatAmplitude;

        echoGem.localPosition =
            gemFloatPosition +
            Vector3.up * offsetY;
    }

    void OnDisable()
    {
        StopAllCoroutines();

        isRising = false;

        if (isActivated && echoGem != null)
        {
            echoGem.localPosition =
                gemFloatPosition;
        }
    }
}
