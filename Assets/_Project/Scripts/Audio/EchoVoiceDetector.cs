
using UnityEngine;
using UnityEngine.Windows.Speech;
using System;

public class EchoVoiceDetector : MonoBehaviour
{
    [Header("Keyword Settings")]
    public string keyword = "echo";

    public ConfidenceLevel confidenceLevel =
        ConfidenceLevel.Medium;

    public float echoCooldown = 2f;

    [Header("Runtime Status")]
    public bool isListening;

    public string lastRecognizedWord;

    public string lastConfidence;

    public int detectedCount;

    [Header("Debug")]
    public bool showDebug = true;

    public event Action OnEchoDetected;

    private KeywordRecognizer recognizer;
    private bool attempted;

    private float lastEchoTime = -100f;

    void OnEnable()
    {
        if (GameModeManager.IsVoiceMode) StartRecognition();
    }

    void StartRecognition()
    {
        if (recognizer != null)
            return;
        attempted = true;

        if (!PhraseRecognitionSystem.isSupported)
        {
            Debug.LogWarning(
                "Speech Recognition is not supported!"
            );

            return;
        }

        try
        {
            recognizer = new KeywordRecognizer(
                new string[] { keyword },
                confidenceLevel
            );

            recognizer.OnPhraseRecognized +=
                OnPhraseRecognized;

            recognizer.Start();

            isListening = recognizer.IsRunning;

            if (showDebug)
            {
                Debug.Log(
                    "ECHO RECOGNIZER STARTED!"
                );
            }
        }
        catch (Exception e)
        {
            Debug.LogError(
                "Echo Recognition Error: " +
                e.Message
            );

            StopRecognition();
        }
    }

    void OnPhraseRecognized(
        PhraseRecognizedEventArgs args)
    {
        if (!GameModeManager.IsVoiceMode || Time.timeScale == 0f) return;
        lastRecognizedWord = args.text;

        lastConfidence =
            args.confidence.ToString();

        if (!string.Equals(
            args.text,
            keyword,
            StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (Time.time - lastEchoTime <
            echoCooldown)
        {
            return;
        }

        lastEchoTime = Time.time;

        detectedCount++;

        if (showDebug)
        {
            Debug.Log(
                "ECHO DETECTED! | Confidence: " +
                args.confidence
            );
        }

        OnEchoDetected?.Invoke();
    }

    void Update()
    {
        if (!GameModeManager.IsVoiceMode)
        {
            StopRecognition();
            attempted = false;
            return;
        }
        if (!attempted) StartRecognition();
        isListening =
            recognizer != null &&
            recognizer.IsRunning;
    }

    void StopRecognition()
    {
        isListening = false;

        if (recognizer == null)
            return;

        recognizer.OnPhraseRecognized -=
            OnPhraseRecognized;

        if (recognizer.IsRunning)
        {
            recognizer.Stop();
        }

        recognizer.Dispose();

        recognizer = null;
    }

    void OnDisable()
    {
        attempted = false;
        StopRecognition();
    }

    void OnDestroy()
    {
        StopRecognition();
    }
}
