using System;
using System.IO;
using UnityEngine;
using Vosk;
[RequireComponent(typeof(EchoVoiceCommandFilter))]
public sealed class EchoGameplayRecognizer : MonoBehaviour
{
    [Serializable] class Word { public string word; public float conf; }
    [Serializable] class Result { public string text; public Word[] result; }
    [Serializable] class Partial { public string partial; }
    public bool fastRecognition = false;
    [Min(32)] public int partialStabilityMs = 96;
    public bool logRecognition = false;
    string candidate = "";
    int stableSamples;
    bool emitted;
    static bool IsKeyword(string word) => word == "attack" || word == "push" || word == "stop" || word == "open" || word == "help";
    void ResetUtterance() { candidate = ""; stableSamples = 0; emitted = false; }
    void Emit(string word, float confidence, string source)
    {
        LastTranscript = word;
        if (logRecognition) Debug.Log($"[ECHO VOICE] {source}: {word} at {Time.realtimeSinceStartup:F3}s");
        Command?.Invoke(word, confidence);
    }
    public string microphoneDevice = "";
    public string Status { get; private set; } = "IDLE";
    public float Volume { get; private set; }
    public string LastTranscript { get; private set; } = "";
    public event Action<string, float> Command;
    Model model; VoskRecognizer recognizer; AudioClip clip; string device;
    EchoVoiceCommandFilter filter; int cursor; float started; bool recording;
    int Block => fastRecognition ? 512 : 1024;
    float[] samples; byte[] pcm; int activeBlock; bool activeFast;
    void OnEnable()
    {
        if (!GameModeManager.IsVoiceMode) return;
        try
        {
            filter = GetComponent<EchoVoiceCommandFilter>(); filter.ResetFilter();
            ResetUtterance(); activeFast = fastRecognition; activeBlock = Block; pcm = new byte[activeBlock * 2];
            if (Microphone.devices.Length == 0) throw new Exception("No microphone found");
            device = string.IsNullOrEmpty(microphoneDevice) ? Microphone.devices[0] : microphoneDevice;
            model = new Model(Path.Combine(Application.streamingAssetsPath, "VoskModels", "vosk-model-small-en-us-0.15"));
            clip = Microphone.Start(device, true, 2, 16000); recording = true;
            if (!clip) throw new Exception("Microphone.Start failed");
            recognizer = new VoskRecognizer(model, clip.frequency, "[\"attack\",\"push\",\"stop\",\"open\",\"help\",\"[unk]\"]");
            recognizer.SetWords(true); samples = new float[activeBlock * clip.channels];
            cursor = 0; started = Time.realtimeSinceStartup; Status = "STARTING MICROPHONE";
        }
        catch (Exception e) { Fail(e); }
    }
    void Update()
    {
        if (!recording || recognizer == null) return;
        try
        {
            int pos = Microphone.GetPosition(device);
            if (pos < 0 || !Microphone.IsRecording(device)) throw new Exception("Microphone stopped");
            if (Status == "STARTING MICROPHONE" && pos == 0) { if (Time.realtimeSinceStartup - started > 5) throw new Exception("Microphone timeout"); return; }
            Status = "LISTENING";
            int available = (pos - cursor + clip.samples) % clip.samples;
            for (int b = 0; b < 8 && available >= activeBlock; b++, available -= activeBlock)
            {
                if (!clip.GetData(samples, cursor)) throw new Exception("AudioClip.GetData failed");
                double sum = 0;
                for (int i = 0; i < activeBlock; i++)
                {
                    float s = 0; for (int c = 0; c < clip.channels; c++) s += samples[i * clip.channels + c];
                    s = Mathf.Clamp(s / clip.channels, -1, 1); sum += s * s;
                    short v = (short)Mathf.RoundToInt(s * 32767); pcm[2 * i] = (byte)(v & 255); pcm[2 * i + 1] = (byte)((v >> 8) & 255);
                }
                Volume = Mathf.Clamp01((float)Math.Sqrt(sum / activeBlock) * 10);
                cursor = (cursor + activeBlock) % clip.samples;
                if (recognizer.AcceptWaveform(pcm, pcm.Length))
                {
                    Result r = JsonUtility.FromJson<Result>(recognizer.Result());
                    if (r != null)
                    {
                        LastTranscript = (r.text ?? "").Trim().ToLowerInvariant();
                        if (!emitted && r.result != null && r.result.Length == 1 && r.result[0].word == LastTranscript && filter.Accept(LastTranscript, r.result[0].conf))
                            Emit(LastTranscript, r.result[0].conf, "FINAL");
                    }
                    ResetUtterance();
                }
                else if (activeFast && !emitted)
                {
                    Partial p = JsonUtility.FromJson<Partial>(recognizer.PartialResult());
                    string word = (p?.partial ?? "").Trim().ToLowerInvariant();
                    if (!IsKeyword(word)) { candidate = ""; stableSamples = 0; }
                    else
                    {
                        if (candidate != word) { candidate = word; stableSamples = 0; }
                        else stableSamples += activeBlock;
                        if (stableSamples * 1000.0 / clip.frequency >= partialStabilityMs)
                        {
                            // Partial text has no measured confidence. 1 is a compatibility proxy only.
                            if (filter.Accept(word, 1f)) { emitted = true; Emit(word, 1f, "PARTIAL (confidence proxy)"); }
                        }
                    }
                }
            }
        }
        catch (Exception e) { Fail(e); }
    }
    void Fail(Exception e) { Status = "ERROR: " + e.Message; Debug.LogError("[ECHO GAMEPLAY] " + e); Cleanup(); }
    void Cleanup() { if (recording) { Microphone.End(device); recording = false; } recognizer?.Dispose(); recognizer = null; model?.Dispose(); model = null; if (clip) Destroy(clip); clip = null; Volume = 0; }
    void OnDisable() { Cleanup(); }
    void OnDestroy() { Cleanup(); }
}
