
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CheckpointFeedback : MonoBehaviour
{
    [Header("Visual Settings")]
    public ActivationVisual activationVisual;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip activationSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    [Header("Runtime Status")]
    public bool isActivated;

    void Awake()
    {
        isActivated = false;

        if (activationVisual == null)
        {
            activationVisual =
                GetComponent<ActivationVisual>();
        }

        if (audioSource == null)
        {
            audioSource =
                GetComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    void Start()
    {
        if (activationVisual != null)
        {
            activationVisual.Deactivate();
        }
    }

    public void ActivateCheckpoint()
    {
        // Chi phat hieu ung mot lan
        if (isActivated)
            return;

        isActivated = true;

        // Chuyen la co sang mau goc
        if (activationVisual != null)
        {
            activationVisual.Activate();
        }

        // Phat am thanh
        if (audioSource != null &&
            activationSound != null)
        {
            audioSource.PlayOneShot(
                activationSound,
                soundVolume
            );
        }

        Debug.Log(
            gameObject.name +
            " CHECKPOINT ACTIVATED!"
        );
    }
}
