
using UnityEngine;

public class MicrophoneInput : MonoBehaviour
{
    [Header("Microphone Settings")]
    public int sampleRate = 44100;
    public int recordingLength = 1;

    [Header("Audio Analysis")]
    [Range(0f, 1f)]
    public float currentVolume;

    public float sensitivity = 20f;

    [Header("Advanced Audio Analysis")]
    public float rawRMS;

    [Range(0f, 1f)]
    public float peakAmplitude;

    public float crestFactor;

    [Range(0f, 1f)]
    public float zeroCrossingRate;

    public float volumeRise;

    [Header("Runtime Status")]
    public bool isReady;

    [Header("Debug")]
    public bool showDebug = true;

    private AudioClip microphoneClip;
    private string microphoneDevice;

    private float[] samples;

    private const int WindowSize = 1024;

    private int lastSamplePosition = -1;
    private float previousRMS;

    void OnEnable()
    {
        if (GameModeManager.IsVoiceMode) StartMicrophone();
    }

    void StartMicrophone()
    {
        isReady = false;
        lastSamplePosition = -1;
        previousRMS = 0f;

        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("Khong tim thay Microphone!");
            enabled = false;
            return;
        }

        microphoneDevice = Microphone.devices[0];

        Debug.Log("Microphone: " + microphoneDevice);

        microphoneClip = Microphone.Start(
            microphoneDevice,
            true,
            recordingLength,
            sampleRate
        );

        if (microphoneClip == null)
        {
            Debug.LogError(
                "Khong the khoi dong Microphone!"
            );

            enabled = false;
            return;
        }

        samples = new float[
            WindowSize * microphoneClip.channels
        ];

        Debug.Log("Microphone da khoi dong!");
    }

    void Update()
    {
        if (!GameModeManager.IsVoiceMode)
        {
            if (microphoneClip != null) StopMicrophone();
            return;
        }
        if (microphoneClip == null) StartMicrophone();
        AnalyzeVolume();
    }

    void AnalyzeVolume()
    {
        if (microphoneClip == null ||
            !Microphone.IsRecording(microphoneDevice))
        {
            ResetAnalysis();
            return;
        }

        int position =
            Microphone.GetPosition(microphoneDevice);

        if (position < 0)
            return;

        if (!isReady)
        {
            if (position < WindowSize)
                return;

            isReady = true;
        }

        if (position == lastSamplePosition)
            return;

        int clipSamples = microphoneClip.samples;

        if (clipSamples < WindowSize)
            return;

        int startPosition =
            (position - WindowSize + clipSamples)
            % clipSamples;

        if (!microphoneClip.GetData(
            samples,
            startPosition))
        {
            return;
        }

        lastSamplePosition = position;

        float sum = 0f;
        float peak = 0f;

        int zeroCrossings = 0;
        int channels = microphoneClip.channels;

        for (int i = 0; i < samples.Length; i++)
        {
            float sample = samples[i];

            sum += sample * sample;

            float absoluteSample =
                Mathf.Abs(sample);

            if (absoluteSample > peak)
            {
                peak = absoluteSample;
            }

            if (i >= channels)
            {
                float previousSample =
                    samples[i - channels];

                if ((sample >= 0f &&
                     previousSample < 0f) ||

                    (sample < 0f &&
                     previousSample >= 0f))
                {
                    zeroCrossings++;
                }
            }
        }

        // RMS goc, chua nhan sensitivity
        rawRMS = Mathf.Sqrt(
            sum / samples.Length
        );

        // Bien do dinh
        peakAmplitude = peak;

        // Crest Factor
        crestFactor = rawRMS > 0.000001f
            ? peakAmplitude / rawRMS
            : 0f;

        // Zero Crossing Rate
        zeroCrossingRate =
            (float)zeroCrossings /
            Mathf.Max(1, samples.Length - channels);

        // Muc tang nang luong dot ngot
        volumeRise = Mathf.Max(
            0f,
            rawRMS - previousRMS
        );

        // Giu nguyen cach tinh volume cu
        currentVolume = Mathf.Clamp01(
            rawRMS * sensitivity
        );

        previousRMS = rawRMS;

        if (showDebug &&
            Time.frameCount % 30 == 0)
        {
            Debug.Log(
                "Volume: " +
                currentVolume.ToString("F3") +

                " | RMS: " +
                rawRMS.ToString("F4") +

                " | Peak: " +
                peakAmplitude.ToString("F4") +

                " | Crest: " +
                crestFactor.ToString("F2") +

                " | ZCR: " +
                zeroCrossingRate.ToString("F3")
            );
        }
    }

    void ResetAnalysis()
    {
        isReady = false;

        currentVolume = 0f;
        rawRMS = 0f;
        peakAmplitude = 0f;
        crestFactor = 0f;
        zeroCrossingRate = 0f;
        volumeRise = 0f;

        previousRMS = 0f;
        lastSamplePosition = -1;
    }

    void OnDisable()
    {
        StopMicrophone();
    }

    void OnDestroy()
    {
        StopMicrophone();
    }

    void StopMicrophone()
    {
        if (!string.IsNullOrEmpty(microphoneDevice) &&
            Microphone.IsRecording(microphoneDevice))
        {
            Microphone.End(microphoneDevice);
        }

        if (microphoneClip != null) Destroy(microphoneClip);
        microphoneClip = null;

        ResetAnalysis();
    }
}
