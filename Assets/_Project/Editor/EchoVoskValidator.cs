
using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using Vosk;

public static class EchoVoskValidator
{
    private const string ModelName =
        "vosk-model-small-en-us-0.15";

    private const string Grammar =
        "[\"attack\",\"push\",\"stop\",\"open\",\"help\",\"[unk]\"]";

    [MenuItem("ECHO Tools/Voice Recognition/Validate Vosk")]
    public static void ValidateVosk()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning(
                "[ECHO] Exit Play Mode before validation.");
            return;
        }

        Debug.Log("[ECHO] Starting Vosk validation...");

        string modelPath = Path.Combine(
            Application.streamingAssetsPath,
            "VoskModels",
            ModelName
        );

        Debug.Log("[ECHO] Model path: " + modelPath);

        if (!Directory.Exists(modelPath))
        {
            Debug.LogError("[ECHO] Model folder not found.");
            return;
        }

        string[] requiredFolders =
        {
            "am", "conf", "graph", "ivector"
        };

        foreach (string folder in requiredFolders)
        {
            if (!Directory.Exists(
                Path.Combine(modelPath, folder)))
            {
                Debug.LogError(
                    "[ECHO] Missing model folder: " + folder);
                return;
            }
        }

        Debug.Log("[ECHO] Model structure: PASS");

        Model model = null;
        VoskRecognizer recognizer = null;

        try
        {
            Vosk.Vosk.SetLogLevel(-1);

            Debug.Log("[ECHO] Native library: PASS");

            model = new Model(modelPath);

            Debug.Log("[ECHO] Model loading: PASS");

            recognizer = new VoskRecognizer(
                model,
                16000.0f,
                Grammar
            );

            recognizer.SetWords(true);

            Debug.Log("[ECHO] Grammar creation: PASS");

            // Feed 1 second of silent PCM audio.
            byte[] silence = new byte[32000];

            recognizer.AcceptWaveform(
                silence,
                silence.Length
            );

            Debug.Log(
                "[ECHO] PCM processing: PASS");

            Debug.Log(
                "[ECHO] Result: " +
                recognizer.FinalResult());

            Debug.Log(
                "[ECHO] VOSK VALIDATION SUCCESS");
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "[ECHO] Vosk validation failed:\n" +
                exception
            );
        }
        finally
        {
            recognizer?.Dispose();
            model?.Dispose();
        }
    }
}
