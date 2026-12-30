using UnityEngine;
using System;

public class PlayerStats : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private int score;

    // Events for UI to subscribe to
    public event Action<int, int> OnHealthChanged; // current, max
    public event Action<int> OnScoreChanged;

    private void Start()
    {
        currentHealth = maxHealth;
        score = 0;

        // Notify UI at start
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnScoreChanged?.Invoke(score);
    }

    private void Update()
    {
        // FAKE INPUT FOR TESTING UI

        // Reduce health
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }

        // Increase score
        if (Input.GetKeyDown(KeyCode.J))
        {
            AddScore(5);
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void AddScore(int amount)
    {
        score += amount;
        OnScoreChanged?.Invoke(score);
    }
}
