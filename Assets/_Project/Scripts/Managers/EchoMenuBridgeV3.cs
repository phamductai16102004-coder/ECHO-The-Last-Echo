using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed class EchoMenuBridgeV3 : MonoBehaviour
{
    public EchoSafePauseController controller;
    public GameObject settingsPanel, helpCard;
    public RectTransform pauseCard;
    public Button settingsButton;
    public RectTransform[] menuButtons;
    public void OpenSettings()
    {
        if (!controller.pausePanel.activeInHierarchy) return;
        controller.Help();
        helpCard.SetActive(false);
        settingsPanel.SetActive(true);
    }
    public void Back()
    {
        settingsPanel.SetActive(false);
        helpCard.SetActive(true);
        controller.Back();
    }
    void LateUpdate()
    {
        // V2 handles Escape. Restore help content after it closes the shared panel.
        if (!controller.helpPanel.activeSelf && settingsPanel.activeSelf)
        {
            settingsPanel.SetActive(false);
            helpCard.SetActive(true);
        }
        if (!controller.pausePanel.activeInHierarchy) return;
        int count=0;
        foreach(var r in menuButtons) if(r.gameObject.activeSelf) count++;
        float y=180f;
        foreach(var r in menuButtons) if(r.gameObject.activeSelf)
        {
            r.anchoredPosition=new Vector2(0,y);
            y-=count==6?86f:100f;
        }
    }
}
