
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject mainPanel;
    public GameObject modeSelectionPanel;
    public GameObject settingsPanel;
    public GameObject howToPlayPanel;

    [Header("Scene Settings")]
    public string gameplayScene = "Stage01_Tutorial";
    public string calibrationScene = "01_Calibration";

    [Header("Calibration Settings")]
    public bool requireVoiceCalibration = false;

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        ShowMainPanel();
    }

    private void HideAllPanels()
    {
        if (mainPanel != null)
            mainPanel.SetActive(false);

        if (modeSelectionPanel != null)
            modeSelectionPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    public void ShowMainPanel()
    {
        HideAllPanels();

        if (mainPanel != null)
            mainPanel.SetActive(true);
    }

    public void ShowModeSelection()
    {
        HideAllPanels();

        if (modeSelectionPanel != null)
            modeSelectionPanel.SetActive(true);
    }

    public void ShowSettings()
    {
        if (settingsPanel == null)
        {
            Debug.Log("Settings Panel is not ready.");
            return;
        }

        HideAllPanels();
        settingsPanel.SetActive(true);
    }

    public void ShowHowToPlay()
    {
        if (howToPlayPanel == null)
        {
            Debug.Log("How To Play Panel is not ready.");
            return;
        }

        HideAllPanels();
        howToPlayPanel.SetActive(true);
    }

    public void SelectVoiceMode()
    {
        if (GameModeManager.Instance == null)
        {
            Debug.LogError("GameModeManager is missing!");
            return;
        }

        GameModeManager.Instance.SelectVoiceMode();

        Debug.Log("Selected Mode: VOICE");

        if (requireVoiceCalibration)
            LoadScene(calibrationScene);
        else
            LoadScene(gameplayScene);
    }

    public void SelectKeyboardMode()
    {
        if (GameModeManager.Instance == null)
        {
            Debug.LogError("GameModeManager is missing!");
            return;
        }

        GameModeManager.Instance.SelectKeyboardMode();

        Debug.Log("Selected Mode: KEYBOARD");

        LoadScene(gameplayScene);
    }

    private void LoadScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "Scene not found in Build Profiles: "
                + sceneName
            );

            return;
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
