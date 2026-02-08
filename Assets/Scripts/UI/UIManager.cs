using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI Screens")]
    public GameObject startMenuPanel;
    public GameObject gameplayPanel;
    public GameObject endGamePanel;

    [Header("UI Components")]
    public StartMenuUI startMenuUI;
    public GameplayUI gameplayUI;
    public EndGameUI endGameUI;

    [Header("Popup Menus")]
    public GameObject howToPlayPopup;

    private void Start()
    {
        // Initialize
        HideAllScreens();
    }

    public void ShowStartMenu()
    {
        HideAllScreens();

        if (startMenuPanel != null)
            startMenuPanel.SetActive(true);

        if (startMenuUI != null)
            startMenuUI.Initialize();
    }

    public void ShowGameplayUI()
    {
        HideAllScreens();

        if (gameplayPanel != null)
            gameplayPanel.SetActive(true);

        if (gameplayUI != null)
            gameplayUI.Initialize();
    }

    public void ShowEndGameUI(int winner)
    {
        HideAllScreens();

        if (endGamePanel != null)
            endGamePanel.SetActive(true);

        if (endGameUI != null)
            endGameUI.ShowResult(winner);
    }

    private void HideAllScreens()
    {
        if (startMenuPanel != null)
            startMenuPanel.SetActive(false);

        if (gameplayPanel != null)
            gameplayPanel.SetActive(false);

        if (endGamePanel != null)
            endGamePanel.SetActive(false);

        if (howToPlayPopup != null)
            howToPlayPopup.SetActive(false);
    }

    // Delegated methods to GameplayUI
    public void ShowTurnMessage(int player)
    {
        if (gameplayUI != null)
            gameplayUI.ShowTurnMessage(player);
    }

    public void UpdateTimerBar(float percentage)
    {
        if (gameplayUI != null)
            gameplayUI.UpdateTimerBar(percentage);
    }

    public void ShowTimerWarning()
    {
        if (gameplayUI != null)
            gameplayUI.ShowTimerWarning();
    }

    // Popup controls
    public void ShowHowToPlay()
    {
        if (howToPlayPopup != null)
            howToPlayPopup.SetActive(true);
    }

    public void HideHowToPlay()
    {
        if (howToPlayPopup != null)
            howToPlayPopup.SetActive(false);
    }
}

