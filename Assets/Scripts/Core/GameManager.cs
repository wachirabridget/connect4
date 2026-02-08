using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    StartMenu,
    Gameplay,
    EndGame
}

public enum GameMode
{
    PlayerVsPlayer,
    PlayerVsAI
}

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    public GameState currentState = GameState.StartMenu;
    public GameMode gameMode = GameMode.PlayerVsPlayer;
    public Difficulty difficulty = Difficulty.Easy;

    [Header("Player Settings")]
    public int currentPlayer = 1; // 1 or 2
    public bool isGameOver = false;
    public int winner = 0; // 0 = draw, 1 = player1, 2 = player2

    [Header("References")]
    public GridManager gridManager;
    public TurnManager turnManager;
    public UIManager uiManager;
    public AIController aiController;
    public AudioManager audioManager;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ChangeState(GameState.StartMenu);
    }

    public void ChangeState(GameState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case GameState.StartMenu:
                HandleStartMenu();
                break;
            case GameState.Gameplay:
                HandleGameplay();
                break;
            case GameState.EndGame:
                HandleEndGame();
                break;
        }
    }

    private void HandleStartMenu()
    {
        if (uiManager != null)
        {
            uiManager.ShowStartMenu();
        }
    }

    private void HandleGameplay()
    {
        isGameOver = false;
        winner = 0;
        currentPlayer = 1;

        if (gridManager != null)
        {
            gridManager.ResetGrid();
        }

        if (turnManager != null)
        {
            turnManager.StartTurn();
        }

        if (uiManager != null)
        {
            uiManager.ShowGameplayUI();
        }
    }

    private void HandleEndGame()
    {
        if (uiManager != null)
        {
            uiManager.ShowEndGameUI(winner);
        }
    }

    public void StartGame(GameMode mode, Difficulty diff)
    {
        gameMode = mode;
        difficulty = diff;
        ChangeState(GameState.Gameplay);
    }

    public void SwitchPlayer()
    {
        currentPlayer = currentPlayer == 1 ? 2 : 1;
    }

    public void EndGame(int winnerPlayer)
    {
        isGameOver = true;
        winner = winnerPlayer;
        ChangeState(GameState.EndGame);
    }

    public void RestartGame()
    {
        ChangeState(GameState.Gameplay);
    }

    public void ReturnToMenu()
    {
        ChangeState(GameState.StartMenu);
    }

    public bool IsAITurn()
    {
        return gameMode == GameMode.PlayerVsAI && currentPlayer == 2;
    }
}
