
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerSound : MonoBehaviour
{
    [Header("References")]
    public AudioSource audioSource;

    [Header("Respawn Sound")]
    public AudioClip respawnSound;

    [Range(0f, 1f)]
    public float respawnVolume = 1f;

    [Header("Jump Sound")]
    public AudioClip jumpSound;
    [Range(0f, 1f)] public float jumpVolume = 0.5f;

    [Header("Land Sound")]
    public AudioClip landSound;
    [Range(0f, 1f)] public float landVolume = 0.4f;

    [Header("Attack Sound")]
    public AudioClip attackSound;
    [Range(0f, 1f)] public float attackVolume = 0.6f;

    [Header("Hurt Sound")]
    public AudioClip hurtSound;
    [Range(0f, 1f)] public float hurtVolume = 0.7f;

    [Header("Death Sound")]
    public AudioClip deathSound;
    [Range(0f, 1f)] public float deathVolume = 0.8f;

    public void PlayJumpSound()
    {
        if (audioSource != null && jumpSound != null) audioSource.PlayOneShot(jumpSound, jumpVolume);
    }

    public void PlayLandSound()
    {
        if (audioSource != null && landSound != null) audioSource.PlayOneShot(landSound, landVolume);
    }

    public void PlayAttackSound()
    {
        if (audioSource != null && attackSound != null) audioSource.PlayOneShot(attackSound, attackVolume);
    }

    public void PlayHurtSound()
    {
        if (audioSource != null && hurtSound != null) audioSource.PlayOneShot(hurtSound, hurtVolume);
    }

    public void PlayDeathSound()
    {
        if (audioSource != null && deathSound != null) audioSource.PlayOneShot(deathSound, deathVolume);
    }

    void Awake()
    {
        if (audioSource == null)
        {
            audioSource =
                GetComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void PlayRespawnSound()
    {
        if (audioSource == null ||
            respawnSound == null)
        {
            return;
        }

        audioSource.PlayOneShot(
            respawnSound,
            respawnVolume
        );

        Debug.Log("RESPAWN SOUND PLAYED!");
    }
}
