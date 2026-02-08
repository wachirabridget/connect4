using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int columns = 7;
    public int rows = 6;
    public float cellSpacing = 1.1f;

    [Header("Prefabs")]
    public GameObject cellPrefab;
    public GameObject player1DiscPrefab;
    public GameObject player2DiscPrefab;

    [Header("Grid References")]
    public Transform gridParent;
    public Vector3 gridStartPosition = new Vector3(-3.3f, -2.75f, 0f);

    // 2D array to store disc data (0 = empty, 1 = player1, 2 = player2)
    private int[,] gridData;
    private Cell[,] cellObjects;
    private WinChecker winChecker;

    private void Awake()
    {
        winChecker = GetComponent<WinChecker>();
        InitializeGrid();
    }

    public void InitializeGrid()
    {
        gridData = new int[columns, rows];
        cellObjects = new Cell[columns, rows];

        // Clear existing grid if any
        if (gridParent != null)
        {
            foreach (Transform child in gridParent)
            {
                Destroy(child.gameObject);
            }
        }

        // Create grid cells
        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector3 cellPosition = gridStartPosition + new Vector3(x * cellSpacing, y * cellSpacing, 0);
                GameObject cellObj = Instantiate(cellPrefab, cellPosition, Quaternion.identity, gridParent);

                Cell cell = cellObj.GetComponent<Cell>();
                if (cell != null)
                {
                    cell.Initialize(x, y);
                    cellObjects[x, y] = cell;
                }

                gridData[x, y] = 0;
            }
        }
    }

    public void ResetGrid()
    {
        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                gridData[x, y] = 0;

                if (cellObjects[x, y] != null)
                {
                    cellObjects[x, y].ClearDisc();
                }
            }
        }

        if (winChecker != null)
        {
            winChecker.ClearWinHighlight();
        }
    }

    public bool CanPlaceDisc(int column)
    {
        if (column < 0 || column >= columns)
            return false;

        // Check if top row is empty
        return gridData[column, rows - 1] == 0;
    }

    public int GetLowestEmptyRow(int column)
    {
        for (int y = 0; y < rows; y++)
        {
            if (gridData[column, y] == 0)
            {
                return y;
            }
        }
        return -1;
    }

    public void PlaceDisc(int column, int player)
    {
        if (!CanPlaceDisc(column))
            return;

        int row = GetLowestEmptyRow(column);
        if (row == -1)
            return;

        // Update grid data
        gridData[column, row] = player;

        // Create disc
        GameObject discPrefab = player == 1 ? player1DiscPrefab : player2DiscPrefab;
        Vector3 startPosition = gridStartPosition + new Vector3(column * cellSpacing, (rows + 1) * cellSpacing, 0);
        Vector3 endPosition = gridStartPosition + new Vector3(column * cellSpacing, row * cellSpacing, 0);

        GameObject disc = Instantiate(discPrefab, startPosition, Quaternion.identity, gridParent);
        Disc discScript = disc.GetComponent<Disc>();

        if (discScript != null)
        {
            discScript.Initialize(column, row, player);
            discScript.AnimateDrop(endPosition);
        }

        // Store disc reference in cell
        if (cellObjects[column, row] != null)
        {
            cellObjects[column, row].SetDisc(disc);
        }

        // Play sound
        if (GameManager.Instance != null && GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayDiscDrop();
        }

        // Check for win or draw
        CheckGameEnd(column, row, player);
    }

    private void CheckGameEnd(int column, int row, int player)
    {
        // Check for win
        if (winChecker != null && winChecker.CheckWin(gridData, column, row, player))
        {
            winChecker.HighlightWinningConnection();
            GameManager.Instance.EndGame(player);
            return;
        }

        // Check for draw
        if (IsBoardFull())
        {
            GameManager.Instance.EndGame(0); // 0 means draw
            return;
        }

        // Continue game - switch turn
        GameManager.Instance.SwitchPlayer();
        if (GameManager.Instance.turnManager != null)
        {
            GameManager.Instance.turnManager.StartTurn();
        }
    }

    private bool IsBoardFull()
    {
        for (int x = 0; x < columns; x++)
        {
            if (gridData[x, rows - 1] == 0)
                return false;
        }
        return true;
    }

    public int[,] GetGridData()
    {
        return (int[,])gridData.Clone();
    }

    public Vector3 GetCellPosition(int column, int row)
    {
        return gridStartPosition + new Vector3(column * cellSpacing, row * cellSpacing, 0);
    }
}

