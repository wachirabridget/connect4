using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartMenuUI : MonoBehaviour
{
    [Header("Mode Selection")]
    public Button playerVsPlayerButton;
    public Button playerVsAIButton;

    [Header("Difficulty Selection")]
    public GameObject difficultySelectionPanel;
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;

    [Header("Other Buttons")]
    public Button howToPlayButton;

    private GameMode selectedMode = GameMode.PlayerVsPlayer;

    public void Initialize()
    {
        // Setup button listeners
        if (playerVsPlayerButton != null)
        {
            playerVsPlayerButton.onClick.RemoveAllListeners();
            playerVsPlayerButton.onClick.AddListener(() => OnModeSelected(GameMode.PlayerVsPlayer));
        }

        if (playerVsAIButton != null)
        {
            playerVsAIButton.onClick.RemoveAllListeners();
            playerVsAIButton.onClick.AddListener(() => OnModeSelected(GameMode.PlayerVsAI));
        }

        if (easyButton != null)
        {
            easyButton.onClick.RemoveAllListeners();
            easyButton.onClick.AddListener(() => OnDifficultySelected(Difficulty.Easy));
        }

        if (mediumButton != null)
        {
            mediumButton.onClick.RemoveAllListeners();
            mediumButton.onClick.AddListener(() => OnDifficultySelected(Difficulty.Medium));
        }

        if (hardButton != null)
        {
            hardButton.onClick.RemoveAllListeners();
            hardButton.onClick.AddListener(() => OnDifficultySelected(Difficulty.Hard));
        }

        if (howToPlayButton != null)
        {
            howToPlayButton.onClick.RemoveAllListeners();
            howToPlayButton.onClick.AddListener(ShowHowToPlay);
        }

        // Hide difficulty panel initially
        if (difficultySelectionPanel != null)
            difficultySelectionPanel.SetActive(false);
    }

    private void OnModeSelected(GameMode mode)
    {
        selectedMode = mode;

        // Play button click sound
        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayButtonClick();
        }

        if (mode == GameMode.PlayerVsPlayer)
        {
            // Start game directly
            GameManager.Instance.StartGame(mode, Difficulty.Easy); // Difficulty doesn't matter for PvP
        }
        else
        {
            // Show difficulty selection
            if (difficultySelectionPanel != null)
                difficultySelectionPanel.SetActive(true);
        }
    }

    private void OnDifficultySelected(Difficulty difficulty)
    {
        // Play button click sound
        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayButtonClick();
        }

        // Start game with selected difficulty
        GameManager.Instance.StartGame(selectedMode, difficulty);
    }

    private void ShowHowToPlay()
    {
        // Play button click sound
        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayButtonClick();
        }

        if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
        {
            GameManager.Instance.uiManager.ShowHowToPlay();
        }
    }
}
