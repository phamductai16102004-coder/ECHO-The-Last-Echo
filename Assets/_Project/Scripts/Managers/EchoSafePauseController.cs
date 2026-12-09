using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class EchoSafePauseController : MonoBehaviour
{
    public GameObject pausePanel, helpPanel, victoryPanel;
    public GameObject recalibrateButton;
    public MonoBehaviour[] inputScripts;
    private bool[] previous;
    private bool paused;
    private float previousTime;
    void Start() {
        pausePanel.SetActive(false); helpPanel.SetActive(false);
        recalibrateButton.SetActive(GameModeManager.IsVoiceMode);
    }
    void Update() {
        if (victoryPanel.activeInHierarchy) return;
        if (Input.GetKeyDown(KeyCode.Escape)) {
            if (!paused) Pause();
            else if (helpPanel.activeSelf) Back();
            else Resume();
        }
    }
    public void Pause() {
        if (paused || victoryPanel.activeInHierarchy || Time.timeScale <= 0) return;
        previousTime = Time.timeScale;
        previous = new bool[inputScripts.Length];
        for (int i=0;i<inputScripts.Length;i++) {
            if (!inputScripts[i]) continue;
            previous[i]=inputScripts[i].enabled; inputScripts[i].enabled=false;
        }
        paused=true; Time.timeScale=0; Back();
    }
    public void Resume() {
        if (!paused || victoryPanel.activeInHierarchy) return;
        pausePanel.SetActive(false); helpPanel.SetActive(false);
        for(int i=0;i<inputScripts.Length;i++) if(inputScripts[i]) inputScripts[i].enabled=previous[i];
        Time.timeScale=previousTime; paused=false;
    }
    public void Help() { if (!paused) return; pausePanel.SetActive(false); helpPanel.SetActive(true); }
    public void Back() { if (!paused) return; helpPanel.SetActive(false); pausePanel.SetActive(true); }
    public void Restart() { Load(SceneManager.GetActiveScene().path); }
    public void MainMenu() { Load("Assets/_Project/Scenes/00_MainMenu.unity"); }
    void Load(string scene) {
        if (!paused || !Application.CanStreamedLevelBeLoaded(scene)) { Debug.LogWarning("ECHO: Scene unavailable in build: "+scene); return; }
        Time.timeScale=1; AudioListener.pause=false; paused=false; SceneManager.LoadScene(scene);
    }
    void OnDestroy() { if(paused && Time.timeScale==0) Time.timeScale=previousTime; }
}
