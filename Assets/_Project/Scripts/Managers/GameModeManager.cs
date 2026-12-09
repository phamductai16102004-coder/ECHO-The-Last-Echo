using UnityEngine;

public enum GameControlMode { Voice, Keyboard }

[DefaultExecutionOrder(-1000)]
public class GameModeManager : MonoBehaviour
{
    public static GameModeManager Instance { get; private set; }
    public GameControlMode currentMode = GameControlMode.Voice;
    public static bool IsVoiceMode => Instance == null || Instance.currentMode == GameControlMode.Voice;
    public static bool IsKeyboardMode => !IsVoiceMode;
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void SelectVoiceMode() { currentMode = GameControlMode.Voice; }
    public void SelectKeyboardMode() { currentMode = GameControlMode.Keyboard; }
    void OnDestroy() { if (Instance == this) Instance = null; }
}
