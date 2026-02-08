using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinChecker : MonoBehaviour
{
    [Header("Win Line Settings")]
    public GameObject winLinePrefab;
    public float lineWidth = 0.2f;
    public Color winLineColor = Color.white;

    private GameObject currentWinLine;
    private List<Vector2Int> winningCells = new List<Vector2Int>();

    public bool CheckWin(int[,] grid, int lastColumn, int lastRow, int player)
    {
        winningCells.Clear();

        // Check all four directions
        if (CheckDirection(grid, lastColumn, lastRow, player, 1, 0) ||   // Horizontal
            CheckDirection(grid, lastColumn, lastRow, player, 0, 1) ||   // Vertical
            CheckDirection(grid, lastColumn, lastRow, player, 1, 1) ||   // Diagonal /
            CheckDirection(grid, lastColumn, lastRow, player, 1, -1))    // Diagonal \
        {
            return true;
        }

        return false;
    }

    private bool CheckDirection(int[,] grid, int col, int row, int player, int deltaX, int deltaY)
    {
        int columns = grid.GetLength(0);
        int rows = grid.GetLength(1);

        List<Vector2Int> connectedCells = new List<Vector2Int>();
        connectedCells.Add(new Vector2Int(col, row));

        // Check positive direction
        int count = 1;
        for (int i = 1; i < 4; i++)
        {
            int newCol = col + (deltaX * i);
            int newRow = row + (deltaY * i);

            if (newCol < 0 || newCol >= columns || newRow < 0 || newRow >= rows)
                break;

            if (grid[newCol, newRow] == player)
            {
                count++;
                connectedCells.Add(new Vector2Int(newCol, newRow));
            }
            else
            {
                break;
            }
        }

        // Check negative direction
        for (int i = 1; i < 4; i++)
        {
            int newCol = col - (deltaX * i);
            int newRow = row - (deltaY * i);

            if (newCol < 0 || newCol >= columns || newRow < 0 || newRow >= rows)
                break;

            if (grid[newCol, newRow] == player)
            {
                count++;
                connectedCells.Insert(0, new Vector2Int(newCol, newRow));
            }
            else
            {
                break;
            }
        }

        // If we have 4 or more in a row
        if (count >= 4)
        {
            winningCells = connectedCells;
            return true;
        }

        return false;
    }

    public void HighlightWinningConnection()
    {
        if (winningCells.Count < 2)
            return;

        GridManager gridManager = GameManager.Instance.gridManager;

        Vector3 startPos = gridManager.GetCellPosition(winningCells[0].x, winningCells[0].y);
        Vector3 endPos = gridManager.GetCellPosition(winningCells[winningCells.Count - 1].x, winningCells[winningCells.Count - 1].y);

        // Create line renderer
        if (winLinePrefab != null)
        {
            currentWinLine = Instantiate(winLinePrefab, gridManager.gridParent);
            LineRenderer lineRenderer = currentWinLine.GetComponent<LineRenderer>();

            if (lineRenderer != null)
            {
                lineRenderer.startWidth = lineWidth;
                lineRenderer.endWidth = lineWidth;
                lineRenderer.startColor = winLineColor;
                lineRenderer.endColor = winLineColor;
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, startPos);
                lineRenderer.SetPosition(1, endPos);
                lineRenderer.sortingOrder = 10;
            }
        }
        else
        {
            // Fallback: Create a simple line using LineRenderer on a new GameObject
            currentWinLine = new GameObject("WinLine");
            currentWinLine.transform.SetParent(gridManager.gridParent);

            LineRenderer lineRenderer = currentWinLine.AddComponent<LineRenderer>();
            lineRenderer.startWidth = lineWidth;
            lineRenderer.endWidth = lineWidth;
            lineRenderer.startColor = winLineColor;
            lineRenderer.endColor = winLineColor;
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, startPos);
            lineRenderer.SetPosition(1, endPos);
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.sortingOrder = 10;
        }

        // Play win sound
        if (GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayWinSound();
        }
    }

    public void ClearWinHighlight()
    {
        if (currentWinLine != null)
        {
            Destroy(currentWinLine);
            currentWinLine = null;
        }
        winningCells.Clear();
    }
}

