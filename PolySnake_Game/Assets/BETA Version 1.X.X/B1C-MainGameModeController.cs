using UnityEngine;
using System.IO;

/// <summary>
/// Controls the active game mode (e.g., Time Limit, Target Size), tracks the game state, 
/// and serializes the game results to a JSON file upon completion.
/// </summary>
public class MainGameModeController : MonoBehaviour
{
    public static MainGameModeController Instance;

    private string currentMode;
    private float timeLeft;
    private int targetSize;
    private MainSnakeTailHandler tailHandler;
    private bool gameEnded = false;

    public bool IsGameEnded => gameEnded;

    public float TimeRemaining => timeLeft;

    [System.Serializable]
    public class GameResults
    {
        public int FinalScore;
        public string Reason;
    }

    void Awake()
    {
        // Enforce a simple Singleton pattern
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Initialize game rules from the boot manager settings
        currentMode = MainGameBootManager.CurrentGameMode;
        timeLeft = MainGameBootManager.TimeLimit;
        targetSize = MainGameBootManager.TargetSize;

        // Locate the snake head in the scene and retrieve its tail handler
        GameObject player = GameObject.FindGameObjectWithTag("snakeHead_Player");
        if (player != null)
        {
            tailHandler = player.GetComponent<MainSnakeTailHandler>();
        }

        // Ensure the game simulation runs at normal speed
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (gameEnded) return;

        // Handle Time Limit game mode rules
        if (currentMode == "Time Limit")
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0)
            {
                timeLeft = 0;
                EndGame("Time's Up!");
            }
        }

        // Handle Target Size game mode rules
        if (currentMode == "Target Size" && tailHandler != null)
        {
            int currentScore = GetCurrentScore();
            if (currentScore >= targetSize)
            {
                EndGame("Target Size Reached!");
            }
        }
    }

    public int GetCurrentScore()
    {
        if (tailHandler != null)
        {
            return tailHandler.GetTailCount();
        }
        return 0;
    }

    public void EndGame(string reason)
    {
        if (gameEnded) return;
        gameEnded = true;

        // Freeze game simulation time
        Time.timeScale = 0f;

        // Package results into a model
        GameResults results = new GameResults
        {
            FinalScore = GetCurrentScore(),
            Reason = reason
        };

        // Write results to a JSON file in the user's Documents folder for the Launcher to read
        string docsPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
        string filePath = Path.Combine(docsPath, "SnakeGameResults.json");
        
        string jsonText = JsonUtility.ToJson(results);
        File.WriteAllText(filePath, jsonText);

        Debug.Log($"Game Over! Reason: {reason}. Score: {results.FinalScore}. Saved to {filePath}");
    }
}
