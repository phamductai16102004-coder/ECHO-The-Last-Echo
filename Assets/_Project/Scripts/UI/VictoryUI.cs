
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class VictoryUI : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject victoryPanel;

    [Header("Text References")]
    public TMP_Text completionTimeText;
    public TMP_Text gameModeText;

    [Header("Button References")]
    public Button buttonPlayAgain;
    public Button buttonMainMenu;
    public Button buttonQuit;

    [Header("Scene Settings")]
    public string mainMenuScene = "00_MainMenu";

    void Awake()
    {
        if (buttonPlayAgain != null)
            buttonPlayAgain.onClick.AddListener(PlayAgain);

        if (buttonMainMenu != null)
            buttonMainMenu.onClick.AddListener(MainMenu);

        if (buttonQuit != null)
            buttonQuit.onClick.AddListener(QuitGame);
    }

    public void Show(float completionTime, string mode)
    {
        int totalSeconds =
            Mathf.FloorToInt(completionTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        string formattedTime =
            $"{minutes:00}:{seconds:00}";

        if (completionTimeText != null)
        {
            completionTimeText.text =
                "COMPLETION TIME\n" +
                formattedTime;
        }

        if (gameModeText != null)
        {
            gameModeText.text =
                "GAME MODE\n" + mode;
        }

        if (victoryPanel != null)
            victoryPanel.SetActive(true);
    }

    public void Hide()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void MainMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(
            mainMenuScene))
        {
            Debug.LogWarning(
                "Main Menu scene is not available!"
            );
            return;
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnDestroy()
    {
        if (buttonPlayAgain != null)
            buttonPlayAgain.onClick.RemoveListener(PlayAgain);

        if (buttonMainMenu != null)
            buttonMainMenu.onClick.RemoveListener(MainMenu);

        if (buttonQuit != null)
            buttonQuit.onClick.RemoveListener(QuitGame);
    }
}
