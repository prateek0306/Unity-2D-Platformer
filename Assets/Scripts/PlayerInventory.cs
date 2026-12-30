using UnityEngine;
using System;

/// <summary>
/// Stores and manages player-related progression data:
/// - Collectible counter
/// - Score
/// - Health
/// - Level progress
/// 
/// Raises events so UI can react without tight coupling.
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    [Header("Stats")]
    public int counter;
    public int score;
    public int health = 100;

    [Header("Progress")]
    [SerializeField] private int maxProgress = 100;
    private int currentProgress;
    private bool levelCompleted;

    // ---------- EVENTS ----------
    public event Action<int> OnCounterChanged;
    public event Action<int> OnScoreChanged;
    public event Action<float> OnProgressChanged;
    public event Action OnLevelCompleted;

    /// <summary>
    /// Adds a collectible based on its type.
    /// </summary>
    public void AddCollectible(CollectibleType type, int amount)
    {
        switch (type)
        {
            case CollectibleType.Counter:
                counter += 1;
                AddProgress(amount);
                OnCounterChanged?.Invoke(counter);
                break;

            case CollectibleType.Score:
                score += amount;
                OnScoreChanged?.Invoke(score);
                break;

            case CollectibleType.Health:
                health = Mathf.Clamp(health + amount, 0, 100);
                break;
        }
    }

    /// <summary>
    /// Adds progress toward level completion.
    /// </summary>
    private void AddProgress(int amount)
    {
        currentProgress = Mathf.Clamp(currentProgress + amount, 0, maxProgress);

        float normalizedProgress = (float)currentProgress / maxProgress;
        OnProgressChanged?.Invoke(normalizedProgress);

        if (!levelCompleted && currentProgress >= maxProgress)
        {
            levelCompleted = true;
            OnLevelCompleted?.Invoke();
        }
    }
}
