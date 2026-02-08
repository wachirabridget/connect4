using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disc : MonoBehaviour
{
    [Header("Disc Properties")]
    public int columnIndex;
    public int rowIndex;
    public int playerNumber;

    [Header("Animation Settings")]
    public float dropSpeed = 8f;
    public AnimationCurve dropCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector3 targetPosition;
    private bool isAnimating = false;
    private float animationProgress = 0f;
    private Vector3 startPosition;

    public void Initialize(int col, int row, int player)
    {
        columnIndex = col;
        rowIndex = row;
        playerNumber = player;
    }

    public void AnimateDrop(Vector3 target)
    {
        startPosition = transform.position;
        targetPosition = target;
        isAnimating = true;
        animationProgress = 0f;
    }

    private void Update()
    {
        if (isAnimating)
        {
            animationProgress += Time.deltaTime * dropSpeed;

            if (animationProgress >= 1f)
            {
                animationProgress = 1f;
                isAnimating = false;
            }

            float curveValue = dropCurve.Evaluate(animationProgress);
            transform.position = Vector3.Lerp(startPosition, targetPosition, curveValue);

            // When animation completes, play landing sound
            if (!isAnimating && GameManager.Instance != null && GameManager.Instance.audioManager != null)
            {
                // Sound already played in GridManager, but you could add a landing sound here if needed
            }
        }
    }

    public void SetHighlight(bool highlight)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (highlight)
            {
                sr.color = Color.white;
            }
            else
            {
                // Reset to original color based on player
                sr.color = Color.white; // Assuming sprite itself has color
            }
        }
    }
}
