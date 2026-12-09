using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed class EchoGameplayHUD : MonoBehaviour
{
    public EchoGameplayVoiceController controller;
    public EchoGameplayRecognizer recognizer;
    public EchoSafePauseController pause;
    public GameObject content, voicePanel, pushPanel;
    public TMP_Text modeText, statusText, lastText, guideText;
    public RectTransform modePanel;
    public Image meter;
    string last = "—";
    void OnEnable() { if (recognizer) recognizer.Command += OnCommand; }
    void OnDisable() { if (recognizer) recognizer.Command -= OnCommand; }
    void OnCommand(string word, float confidence) { last = word.ToUpperInvariant(); }
    void LateUpdate()
    {
        if (!controller || !recognizer || !pause || !content) return;
        bool voice = GameModeManager.IsVoiceMode;
        bool visible = Time.timeScale > 0 && !pause.pausePanel.activeInHierarchy && !pause.helpPanel.activeInHierarchy && !pause.victoryPanel.activeInHierarchy;
        content.SetActive(visible);
        if (!visible) return;
        voicePanel.SetActive(voice);
        pushPanel.SetActive(voice && controller.PushActive);
        modePanel.sizeDelta = new Vector2(480, voice ? 190 : 65);
        modeText.text = voice ? "VOICE MODE" : "KEYBOARD MODE";
        modeText.color = voice ? new Color32(114,223,245,255) : new Color32(232,205,150,255);
        if(guideText != null)
{
            guideText.text = voice
                ? "A/D: MOVE   SPACE: JUMP   ESC: PAUSE"
                : "A/D: MOVE   SPACE: JUMP   F: ATTACK   G: PUSH   J: OPEN   H: HELP   ESC: PAUSE";
        }
        if (!voice) { last = "—"; return; }
        string status = recognizer.isActiveAndEnabled ? recognizer.Status : "IDLE";
        statusText.text = status.StartsWith("ERROR") ? "MICROPHONE ERROR" : status;
        statusText.color = status.StartsWith("ERROR") ? new Color32(214,90,90,255) : status == "LISTENING" ? new Color32(128,216,165,255) : new Color32(232,205,150,255);
        meter.fillAmount = recognizer.isActiveAndEnabled ? Mathf.Clamp01(recognizer.Volume) : 0;
        lastText.text = "LAST COMMAND: " + last;
    }
}
