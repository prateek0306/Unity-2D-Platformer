using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Handles all UI and HUD updates:
/// - Text updates
/// - Progress bar animation
/// - Color transitions
/// - Level complete screen & audio
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInventory inventory;

    [Header("Text UI")]
    [SerializeField] private TextMeshProUGUI counterText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI progressText;

    [Header("Progress Bar")]
    [SerializeField] private Slider progressBar;
    [SerializeField] private Image progressFill;
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Level Complete")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip levelCompleteClip;

    private float targetProgress;

    private void OnEnable()
    {
        inventory.OnCounterChanged += UpdateCounter;
        inventory.OnScoreChanged += UpdateScore;
        inventory.OnProgressChanged += UpdateProgress;
        inventory.OnLevelCompleted += ShowLevelComplete;
    }

    private void OnDisable()
    {
        inventory.OnCounterChanged -= UpdateCounter;
        inventory.OnScoreChanged -= UpdateScore;
        inventory.OnProgressChanged -= UpdateProgress;
        inventory.OnLevelCompleted -= ShowLevelComplete;
    }

    private void Update()
    {
        // Smooth progress bar animation
        progressBar.value = Mathf.Lerp(
            progressBar.value,
            targetProgress,
            Time.deltaTime * smoothSpeed
        );
    }

    // ---------- UI UPDATE METHODS ----------

    private void UpdateCounter(int value)
    {
        counterText.text = $"Collectibles: {value}";
    }

    private void UpdateScore(int value)
    {
        scoreText.text = $"Score: {value}";
    }

    private void UpdateProgress(float value)
    {
        targetProgress = value;

        int percent = Mathf.RoundToInt(value * 100f);
        progressText.text = percent + "% Complete";

        UpdateProgressColor(value);
    }

    private void UpdateProgressColor(float value)
    {
        if (value < 0.4f)
            progressFill.color = Color.red;
        else if (value < 0.75f)
            progressFill.color = Color.yellow;
        else
            progressFill.color = Color.green;
    }

    private void ShowLevelComplete()
    {
        levelCompletePanel.SetActive(true);

        if (uiAudioSource != null && levelCompleteClip != null)
            uiAudioSource.PlayOneShot(levelCompleteClip);

        GameObject.FindGameObjectWithTag("Player")
        .GetComponent<PlayerMovement>()
        .enabled = false;
    }
}
