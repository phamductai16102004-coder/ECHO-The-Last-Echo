
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemySound : MonoBehaviour
{
    [Header("References")]
    public AudioSource audioSource;

    [Header("Attack Sound")]
    public AudioClip attackSound;

    [Range(0f, 1f)]
    public float attackVolume = 0.8f;

    [Header("Hurt Sound")]
    public AudioClip hurtSound;

    [Range(0f, 1f)]
    public float hurtVolume = 0.7f;

    [Header("Death Sound")]
    public AudioClip deathSound;

    [Range(0f, 1f)]
    public float deathVolume = 1f;

    void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void PlayAttackSound()
    {
        PlaySound(
            attackSound,
            attackVolume
        );
    }

    public void PlayHurtSound()
    {
        PlaySound(
            hurtSound,
            hurtVolume
        );
    }

    public void PlayDeathSound()
    {
        if (audioSource == null)
            return;

        // Dung cac am thanh tan cong hoac Hurt cu.
        audioSource.Stop();

        if (deathSound == null)
            return;

        // Tao GameObject am thanh doc lap.
        GameObject soundObject =
            new GameObject("Ogre_Death_Sound");

        soundObject.transform.position =
            transform.position;

        AudioSource deathSource =
            soundObject.AddComponent<AudioSource>();

        deathSource.playOnAwake = false;
        deathSource.loop = false;

        // Am thanh 2D.
        deathSource.spatialBlend = 0f;

        deathSource.clip = deathSound;

        deathSource.volume =
            audioSource.volume * deathVolume;

        deathSource.outputAudioMixerGroup =
            audioSource.outputAudioMixerGroup;

        deathSource.mute = audioSource.mute;
        deathSource.pitch = 1f;

        deathSource.Play();

        StartCoroutineNotRequired(
            soundObject,
            deathSound.length
        );
    }

    void StartCoroutineNotRequired(
        GameObject soundObject,
        float duration
    )
    {
        // Tu huy sau khi am thanh phat xong.
        Destroy(
            soundObject,
            duration + 0.1f
        );
    }

    void PlaySound(AudioClip clip, float volume)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(
            clip,
            volume
        );
    }
}
