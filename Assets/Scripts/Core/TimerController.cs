using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerController : MonoBehaviour
{
    [Header("UI References")]
    public Image timerBarFill;
    public Text timerText;

    [Header("Color Settings")]
    public Color normalColor = Color.green;
    public Color warningColor = Color.yellow;
    public Color criticalColor = Color.red;

    [Header("Thresholds")]
    public float warningThreshold = 0.5f;  // 50%
    public float criticalThreshold = 0.25f; // 25%

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void UpdateTimer(float percentage)
    {
        if (timerBarFill != null)
        {
            timerBarFill.fillAmount = percentage;

            // Change color based on time remaining
            if (percentage <= criticalThreshold)
            {
                timerBarFill.color = criticalColor;
            }
            else if (percentage <= warningThreshold)
            {
                timerBarFill.color = warningColor;
            }
            else
            {
                timerBarFill.color = normalColor;
            }
        }

        // Update text if available
        if (timerText != null)
        {
            float timeInSeconds = percentage * 20f; // Assuming 20 second turns
            timerText.text = Mathf.CeilToInt(timeInSeconds).ToString();
        }
    }

    public void ShowWarning()
    {
        if (animator != null)
        {
            animator.SetTrigger("Warning");
        }
    }

    public void ResetTimer()
    {
        if (timerBarFill != null)
        {
            timerBarFill.fillAmount = 1f;
            timerBarFill.color = normalColor;
        }

        if (timerText != null)
        {
            timerText.text = "20";
        }
    }
}
