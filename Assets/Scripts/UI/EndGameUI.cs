using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndGameUI : MonoBehaviour
{
    [Header("Result Display")]
    public TMP_Text resultText;
    public Image resultBackground;
    public GameObject particleEffect;

    [Header("Buttons")]
    public Button restartButton;
    public Button menuButton;

    [Header("Colors")]
    public Color winColor = new Color(0.2f, 0.8f, 0.2f, 0.8f);
    public Color loseColor = new Color(0.8f, 0.2f, 0.2f, 0.8f);
    public Color drawColor = new Color(0.6f, 0.6f, 0.6f, 0.8f);

    public void ShowResult(int winner)
    {
        // Setup buttons
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(OnRestartClicked);
        }

        if (menuButton != null)
        {
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(OnMenuClicked);
        }

        // Display result
        string resultMessage = "";
        Color bgColor = drawColor;
        bool showParticles = false;

        if (winner == 0)
        {
            // Draw
            resultMessage = "It's a Draw!";
            bgColor = drawColor;
            showParticles = false;
        }
        else if (GameManager.Instance.gameMode == GameMode.PlayerVsPlayer)
        {
            // Player vs Player
            resultMessage = $"Player {winner} Wins!";
            bgColor = winner == 1 ? winColor : loseColor;
            showParticles = true;
        }
        else
        {
            // Player vs AI
            if (winner == 1)
            {
                resultMessage = "You Win!";
                bgColor = winColor;
                showParticles = true;
            }
            else
            {
                resultMessage = "AI Wins!";
                bgColor = loseColor;
                showParticles = false;
            }
        }

        if (resultText != null)
        {
            resultText.text = resultMessage;
        }

        if (resultBackground != null)
        {
            resultBackground.color = bgColor;
        }

        if (particleEffect != null)
        {
            particleEffect.SetActive(showParticles);
        }

        // Play appropriate sound
        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            if (winner != 0)
            {
                GameManager.Instance.audioManager.PlayWinSound();
            }
        }
    }

    private void OnRestartClicked()
    {
        // Play button click sound
        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayButtonClick();
        }

        GameManager.Instance.RestartGame();
    }

    private void OnMenuClicked()
    {
        // Play button click sound
        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayButtonClick();
        }

        GameManager.Instance.ReturnToMenu();
    }
}
