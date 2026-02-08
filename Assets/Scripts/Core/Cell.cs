using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell : MonoBehaviour
{
    [Header("Cell Properties")]
    public int columnIndex;
    public int rowIndex;

    private GameObject currentDisc;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;

    [Header("Visual Settings")]
    public Color normalColor = new Color(0.2f, 0.3f, 0.5f, 1f);
    public Color hoverColor = new Color(0.3f, 0.4f, 0.6f, 1f);

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    public void Initialize(int col, int row)
    {
        columnIndex = col;
        rowIndex = row;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
    }

    private void OnMouseEnter()
    {
        if (GameManager.Instance == null || GameManager.Instance.isGameOver)
            return;

        if (GameManager.Instance.IsAITurn())
            return;

        // Highlight column on hover
        if (GameManager.Instance.gridManager.CanPlaceDisc(columnIndex))
        {
            HighlightColumn(true);
        }
    }

    private void OnMouseExit()
    {
        HighlightColumn(false);
    }

    private void OnMouseDown()
    {
        if (GameManager.Instance == null || GameManager.Instance.isGameOver)
            return;

        if (GameManager.Instance.IsAITurn())
            return;

        // Player clicks to place disc
        if (GameManager.Instance.gridManager.CanPlaceDisc(columnIndex))
        {
            // Stop timer
            if (GameManager.Instance.turnManager != null)
            {
                GameManager.Instance.turnManager.StopTimer();
            }

            // Place disc
            GameManager.Instance.gridManager.PlaceDisc(columnIndex, GameManager.Instance.currentPlayer);

            // Play button click sound
            if (GameManager.Instance.audioManager != null)
            {
                GameManager.Instance.audioManager.PlayButtonClick();
            }
        }
    }

    private void HighlightColumn(bool highlight)
    {
        // Get all cells in this column and highlight them
        GridManager grid = GameManager.Instance.gridManager;
        for (int y = 0; y < grid.rows; y++)
        {
            // Access cells directly if you store them, otherwise find by position
            GameObject cellObj = transform.parent.GetChild(columnIndex * grid.rows + y).gameObject;
            SpriteRenderer sr = cellObj.GetComponent<SpriteRenderer>();

            if (sr != null)
            {
                sr.color = highlight ? hoverColor : normalColor;
            }
        }
    }

    public void SetDisc(GameObject disc)
    {
        currentDisc = disc;
    }

    public void ClearDisc()
    {
        if (currentDisc != null)
        {
            Destroy(currentDisc);
            currentDisc = null;
        }
    }

    public bool HasDisc()
    {
        return currentDisc != null;
    }
}

