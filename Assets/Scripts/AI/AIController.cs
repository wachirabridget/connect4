using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIController : MonoBehaviour
{
    [Header("AI Settings")]
    public float aiThinkTime = 1.5f;
    public float aiMinThinkTime = 0.8f;
    public float aiMaxThinkTime = 2.5f;

    private GridManager gridManager;

    private void Start()
    {
        gridManager = GameManager.Instance.gridManager;
    }

    public void MakeMove()
    {
        StartCoroutine(ThinkAndMove());
    }

    private IEnumerator ThinkAndMove()
    {
        // Random think time to make AI feel more natural
        float thinkTime = Random.Range(aiMinThinkTime, aiMaxThinkTime);
        yield return new WaitForSeconds(thinkTime);

        if (GameManager.Instance.isGameOver)
            yield break;

        int column = -1;

        switch (GameManager.Instance.difficulty)
        {
            case Difficulty.Easy:
                column = GetRandomMove();
                break;
            case Difficulty.Medium:
                column = GetMediumMove();
                break;
            case Difficulty.Hard:
                column = GetHardMove();
                break;
        }

        if (column != -1)
        {
            gridManager.PlaceDisc(column, 2); // AI is player 2
        }
    }

    // Easy: Random valid move
    private int GetRandomMove()
    {
        List<int> validColumns = new List<int>();

        for (int col = 0; col < gridManager.columns; col++)
        {
            if (gridManager.CanPlaceDisc(col))
            {
                validColumns.Add(col);
            }
        }

        if (validColumns.Count > 0)
        {
            return validColumns[Random.Range(0, validColumns.Count)];
        }

        return -1;
    }

    // Medium: Try to win, block player, or random
    private int GetMediumMove()
    {
        int[,] grid = gridManager.GetGridData();

        // First, check if AI can win
        int winMove = FindWinningMove(grid, 2);
        if (winMove != -1)
            return winMove;

        // Second, block player from winning
        int blockMove = FindWinningMove(grid, 1);
        if (blockMove != -1)
            return blockMove;

        // Otherwise, random move
        return GetRandomMove();
    }

    // Hard: Minimax-style evaluation with deeper strategy
    private int GetHardMove()
    {
        int[,] grid = gridManager.GetGridData();

        // Check if AI can win
        int winMove = FindWinningMove(grid, 2);
        if (winMove != -1)
            return winMove;

        // Block player from winning
        int blockMove = FindWinningMove(grid, 1);
        if (blockMove != -1)
            return blockMove;

        // Evaluate all possible moves
        int bestColumn = -1;
        int bestScore = int.MinValue;

        for (int col = 0; col < gridManager.columns; col++)
        {
            if (!gridManager.CanPlaceDisc(col))
                continue;

            int row = gridManager.GetLowestEmptyRow(col);
            int[,] tempGrid = (int[,])grid.Clone();
            tempGrid[col, row] = 2;

            int score = EvaluatePosition(tempGrid, col, row, 2);

            if (score > bestScore)
            {
                bestScore = score;
                bestColumn = col;
            }
        }

        if (bestColumn != -1)
            return bestColumn;

        // Fallback to random
        return GetRandomMove();
    }

    private int FindWinningMove(int[,] grid, int player)
    {
        for (int col = 0; col < gridManager.columns; col++)
        {
            if (!gridManager.CanPlaceDisc(col))
                continue;

            int row = gridManager.GetLowestEmptyRow(col);
            int[,] tempGrid = (int[,])grid.Clone();
            tempGrid[col, row] = player;

            // Check if this move wins
            if (CheckWinSimple(tempGrid, col, row, player))
            {
                return col;
            }
        }

        return -1;
    }

    private bool CheckWinSimple(int[,] grid, int col, int row, int player)
    {
        // Check horizontal, vertical, and both diagonals
        return CheckDirectionSimple(grid, col, row, player, 1, 0) ||
               CheckDirectionSimple(grid, col, row, player, 0, 1) ||
               CheckDirectionSimple(grid, col, row, player, 1, 1) ||
               CheckDirectionSimple(grid, col, row, player, 1, -1);
    }

    private bool CheckDirectionSimple(int[,] grid, int col, int row, int player, int deltaX, int deltaY)
    {
        int columns = grid.GetLength(0);
        int rows = grid.GetLength(1);
        int count = 1;

        // Check positive direction
        for (int i = 1; i < 4; i++)
        {
            int newCol = col + (deltaX * i);
            int newRow = row + (deltaY * i);

            if (newCol < 0 || newCol >= columns || newRow < 0 || newRow >= rows)
                break;

            if (grid[newCol, newRow] == player)
                count++;
            else
                break;
        }

        // Check negative direction
        for (int i = 1; i < 4; i++)
        {
            int newCol = col - (deltaX * i);
            int newRow = row - (deltaY * i);

            if (newCol < 0 || newCol >= columns || newRow < 0 || newRow >= rows)
                break;

            if (grid[newCol, newRow] == player)
                count++;
            else
                break;
        }

        return count >= 4;
    }

    private int EvaluatePosition(int[,] grid, int col, int row, int player)
    {
        int score = 0;

        // Prefer center columns
        int centerCol = gridManager.columns / 2;
        score += (10 - Mathf.Abs(col - centerCol)) * 3;

        // Evaluate potential threats and opportunities
        score += CountThreats(grid, col, row, player, 1, 0) * 10;
        score += CountThreats(grid, col, row, player, 0, 1) * 10;
        score += CountThreats(grid, col, row, player, 1, 1) * 15;
        score += CountThreats(grid, col, row, player, 1, -1) * 15;

        return score;
    }

    private int CountThreats(int[,] grid, int col, int row, int player, int deltaX, int deltaY)
    {
        int columns = grid.GetLength(0);
        int rows = grid.GetLength(1);
        int count = 1;
        int openEnds = 0;

        // Check positive direction
        for (int i = 1; i < 4; i++)
        {
            int newCol = col + (deltaX * i);
            int newRow = row + (deltaY * i);

            if (newCol < 0 || newCol >= columns || newRow < 0 || newRow >= rows)
                break;

            if (grid[newCol, newRow] == player)
                count++;
            else if (grid[newCol, newRow] == 0)
            {
                openEnds++;
                break;
            }
            else
                break;
        }

        // Check negative direction
        for (int i = 1; i < 4; i++)
        {
            int newCol = col - (deltaX * i);
            int newRow = row - (deltaY * i);

            if (newCol < 0 || newCol >= columns || newRow < 0 || newRow >= rows)
                break;

            if (grid[newCol, newRow] == player)
                count++;
            else if (grid[newCol, newRow] == 0)
            {
                openEnds++;
                break;
            }
            else
                break;
        }

        if (count >= 3 && openEnds > 0)
            return count;

        return 0;
    }
}
