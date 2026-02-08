using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    [Header("Timer Settings")]
    public float turnTimeLimit = 20f;
    public float warningThreshold = 5f;

    [Header("Turn Message Settings")]
    public float messageDisplayTime = 2f;

    private float currentTime;
    private bool isTimerRunning = false;
    private Coroutine timerCoroutine;

    public void StartTurn()
    {
        currentTime = turnTimeLimit;

        // Show turn message
        if (GameManager.Instance.uiManager != null)
        {
            GameManager.Instance.uiManager.ShowTurnMessage(GameManager.Instance.currentPlayer);
        }

        // Start timer after message delay
        StartCoroutine(StartTimerAfterMessage());
    }

    private IEnumerator StartTimerAfterMessage()
    {
        yield return new WaitForSeconds(messageDisplayTime);

        // If it's AI turn, let AI make a move
        if (GameManager.Instance.IsAITurn())
        {
            if (GameManager.Instance.aiController != null)
            {
                GameManager.Instance.aiController.MakeMove();
            }
        }
        else
        {
            // Start timer for human player
            isTimerRunning = true;
            timerCoroutine = StartCoroutine(TimerCountdown());
        }
    }

    private IEnumerator TimerCountdown()
    {
        while (currentTime > 0 && isTimerRunning)
        {
            currentTime -= Time.deltaTime;

            // Update UI
            if (GameManager.Instance.uiManager != null)
            {
                GameManager.Instance.uiManager.UpdateTimerBar(currentTime / turnTimeLimit);

                // Show warning
                if (currentTime <= warningThreshold && currentTime > warningThreshold - 0.1f)
                {
                    GameManager.Instance.uiManager.ShowTimerWarning();
                }
            }

            yield return null;
        }

        // Time's up
        if (isTimerRunning && currentTime <= 0)
        {
            TimeExpired();
        }
    }

    private void TimeExpired()
    {
        StopTimer();

        // Skip turn to next player
        Debug.Log($"Player {GameManager.Instance.currentPlayer} ran out of time!");

        GameManager.Instance.SwitchPlayer();
        StartTurn();
    }

    public void StopTimer()
    {
        isTimerRunning = false;

        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }

    public float GetRemainingTime()
    {
        return currentTime;
    }

    public float GetTimePercentage()
    {
        return currentTime / turnTimeLimit;
    }
}
