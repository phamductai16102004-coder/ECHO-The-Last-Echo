
using UnityEngine;
using System;

public class SoundDetector : MonoBehaviour
{
    [Header("Microphone Reference")]
    public MicrophoneInput microphoneInput;

    [Header("Shout Detection")]
    [Range(0f, 1f)]
    public float shoutThreshold = 0.27f;

    public float minShoutDuration = 0.15f;
    public float shoutCooldown = 1f;

    [Header("Breath Detection")]
    [Range(0f, 1f)]
    public float breathMinThreshold = 0.005f;

    [Range(0f, 1f)]
    public float breathMaxThreshold = 0.6f;

    public float minBreathDuration = 1f;
    public float breathReleaseDelay = 0.4f;

    [Header("Clap Detection")]
    public float clapSensitivity = 20f;

    [Range(0f, 1f)]
    public float clapPeakThreshold = 0.4f;

    public float clapMinCrestFactor = 3f;
    public float clapMinRise = 0.003f;

    public float clapMaxDuration = 0.12f;
    public float clapCooldown = 0.8f;

    [Range(0f, 1f)]
    public float clapReleaseThreshold = 0.08f;

    [Header("Runtime Status")]
    public float shoutTimer;
    public float breathTimer;
    public bool isBreathing;

    public float clapVolume;
    public float clapTimer;
    public bool isClapCandidate;

    [Header("Debug")]
    public bool showDebug = true;

    public event Action OnShoutDetected;
    public event Action OnBreathStarted;
    public event Action OnBreathStopped;
    public event Action OnClapDetected;

    private float lastShoutTime = -100f;
    private float lastClapTime = -100f;

    private bool waitingForSilence;
    private float breathReleaseTimer;

    void Update()
    {
        if (!GameModeManager.IsVoiceMode || Time.timeScale == 0f ||
            microphoneInput == null ||
            !microphoneInput.isActiveAndEnabled ||
            !microphoneInput.isReady)
        {
            ResetDetection();
            return;
        }

        float volume =
            microphoneInput.currentVolume;

        // Uu tien kiem tra xung vo tay
        if (DetectClap())
        {
            shoutTimer = 0f;
            breathTimer = 0f;

            StopBreath();

            return;
        }

        DetectShout(volume);
        DetectBreath(volume);
    }

    bool DetectClap()
    {
        clapVolume = Mathf.Clamp01(
            microphoneInput.peakAmplitude *
            clapSensitivity
        );

        float clapRMS = Mathf.Clamp01(
            microphoneInput.rawRMS *
            clapSensitivity
        );

        if (Time.time - lastClapTime <
            clapCooldown)
        {
            return false;
        }

        if (isClapCandidate)
        {
            clapTimer += Time.deltaTime;

            if (clapTimer > clapMaxDuration)
            {
                isClapCandidate = false;
                clapTimer = 0f;

                return false;
            }

            // Xung ket thuc nhanh
            if (clapRMS <= clapReleaseThreshold)
            {
                TriggerClap();
            }

            return true;
        }

        bool strongPeak =
            clapVolume >= clapPeakThreshold;

        bool highCrest =
            microphoneInput.crestFactor >=
            clapMinCrestFactor;

        bool suddenRise =
            microphoneInput.volumeRise >=
            clapMinRise;

        if (strongPeak &&
            highCrest &&
            suddenRise &&
            !isBreathing &&
            !waitingForSilence &&
            shoutTimer == 0f)
        {
            isClapCandidate = true;
            clapTimer = 0f;

            return true;
        }

        return false;
    }

    void TriggerClap()
    {
        lastClapTime = Time.time;

        isClapCandidate = false;
        clapTimer = 0f;

        shoutTimer = 0f;
        breathTimer = 0f;

        StopBreath();

        if (showDebug)
        {
            Debug.Log("CLAP DETECTED!");
        }

        OnClapDetected?.Invoke();
    }

    void DetectShout(float volume)
    {
        if (waitingForSilence)
        {
            if (volume < shoutThreshold * 0.5f)
            {
                waitingForSilence = false;
            }

            return;
        }

        if (Time.time - lastShoutTime <
            shoutCooldown)
        {
            shoutTimer = 0f;
            return;
        }

        if (volume >= shoutThreshold)
        {
            shoutTimer += Time.deltaTime;

            if (shoutTimer >= minShoutDuration)
            {
                TriggerShout();
            }
        }
        else
        {
            shoutTimer = 0f;
        }
    }

    void TriggerShout()
    {
        lastShoutTime = Time.time;

        shoutTimer = 0f;
        waitingForSilence = true;

        breathTimer = 0f;

        StopBreath();

        if (showDebug)
        {
            Debug.Log("SHOUT DETECTED!");
        }

        OnShoutDetected?.Invoke();
    }

    void DetectBreath(float volume)
    {
        if (volume >= shoutThreshold ||
            waitingForSilence)
        {
            breathTimer = 0f;

            StopBreath();

            return;
        }

        bool validBreath =
            volume >= breathMinThreshold &&
            volume <= breathMaxThreshold;

        if (validBreath)
        {
            breathReleaseTimer = 0f;

            if (!isBreathing)
            {
                breathTimer += Time.deltaTime;

                if (breathTimer >= minBreathDuration)
                {
                    StartBreath();
                }
            }
        }
        else
        {
            breathReleaseTimer += Time.deltaTime;

            if (breathReleaseTimer >=
                breathReleaseDelay)
            {
                breathTimer = 0f;

                StopBreath();
            }
        }
    }

    void StartBreath()
    {
        if (isBreathing)
            return;

        isBreathing = true;

        if (showDebug)
        {
            Debug.Log("BREATH DETECTED!");
        }

        OnBreathStarted?.Invoke();
    }

    void StopBreath()
    {
        if (!isBreathing)
            return;

        isBreathing = false;
        breathTimer = 0f;

        if (showDebug)
        {
            Debug.Log("BREATH ENDED!");
        }

        OnBreathStopped?.Invoke();
    }

    void ResetDetection()
    {
        StopBreath();

        shoutTimer = 0f;
        breathTimer = 0f;
        breathReleaseTimer = 0f;

        clapTimer = 0f;
        clapVolume = 0f;

        isClapCandidate = false;
        waitingForSilence = false;
    }

    void OnDisable()
    {
        ResetDetection();
    }
}
