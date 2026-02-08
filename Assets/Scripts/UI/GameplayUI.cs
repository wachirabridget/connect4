using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    [Header("Turn Message")]
    public GameObject turnMessagePanel;
    public TMP_Text turnMessageText;
    public Image turnMessageBackground;
    public float messageDuration = 2f;

    [Header("Timer Bar")]
    public TimerController timerController;

    [Header("Player Colors")]
    public Color player1Color = new Color(0.2f, 0.4f, 0.8f, 0.8f); // Blue
    public Color player2Color = new Color(0.8f, 0.2f, 0.2f, 0.8f); // Red

    [Header("Pause/Menu Button")]
    public Button pauseButton;

    private Coroutine messageCoroutine;

    public void Initialize()
    {
        if (turnMessagePanel != null)
            turnMessagePanel.SetActive(false);

        if (timerController != null)
            timerController.ResetTimer();

        if (pauseButton != null)
        {
            pauseButton.onClick.RemoveAllListeners();
            pauseButton.onClick.AddListener(OnPauseClicked);
        }
    }

    public void ShowTurnMessage(int player)
    {
        if (turnMessagePanel == null || turnMessageText == null)
            return;

        // Stop previous message if any
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        // Update message
        string playerName = GameManager.Instance.gameMode == GameMode.PlayerVsAI && player == 2 ? "AI" : $"Player {player}";
        turnMessageText.text = $"{playerName}'s Turn";

        // Update background color
        if (turnMessageBackground != null)
        {
            turnMessageBackground.color = player == 1 ? player1Color : player2Color;
        }

        // Show message
        messageCoroutine = StartCoroutine(DisplayMessageCoroutine());
    }

    private IEnumerator DisplayMessageCoroutine()
    {
        turnMessagePanel.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        turnMessagePanel.SetActive(false);
    }

    public void UpdateTimerBar(float percentage)
    {
        if (timerController != null)
        {
            timerController.UpdateTimer(percentage);
        }
    }

    public void ShowTimerWarning()
    {
        if (timerController != null)
        {
            timerController.ShowWarning();
        }
    }

    private void OnPauseClicked()
    {
        // Play button click sound
        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayButtonClick();
        }

        // Pause game or show pause menu
        // For now, just return to menu
        GameManager.Instance.ReturnToMenu();
    }
}

