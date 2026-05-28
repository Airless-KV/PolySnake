using UnityEngine;

/// <summary>
/// Keeps track of the current player score and exposes getter/setter routines.
/// Implements a basic Singleton pattern.
/// </summary>
public class MainScoreManager : MonoBehaviour
{
    public static MainScoreManager Instance;

    private int currentScore = 0;

    void Awake()
    {
        // Enforce basic Singleton pattern
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
    }

    public int GetScore()
    {
        return currentScore;
    }

    public void ResetScore()
    {
        currentScore = 0;
    }
}
