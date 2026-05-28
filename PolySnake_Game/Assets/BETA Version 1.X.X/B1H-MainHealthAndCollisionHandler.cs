using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Detects physical and trigger collisions to determine player death.
/// Handles hitting boundaries/obstacles as well as self-collision (biting the tail).
/// </summary>
public class MainHealthAndCollisionHandler : MonoBehaviour
{
    private MainSnakeTailHandler tailManager;

    void Start()
    {
        // Cache references
        tailManager = GetComponent<MainSnakeTailHandler>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check for static wall boundaries or snake body obstacles
        if (collision.gameObject.CompareTag("snakeBodyColilision_Death"))
        {
            Die("Wall");
        }
        if (collision.gameObject.CompareTag("wallCollision_Death"))
        {
            Die("Wall");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check for self-collision by verifying if the entered trigger matches one of our own tail segments
        if (tailManager != null && tailManager.IsSelfCollision(other.gameObject))
        {
            Die("Tail");
            return;
        }
        
        // Also check if trigger belongs to death walls
        if (other.gameObject.CompareTag("wallCollision_Death"))
        {
            Die("Wall");
        }
    }

    private void Die(string causeOfDeath)
    {
        Debug.Log("Game Over! The snake crashed into a " + causeOfDeath);
        
        // Play crash audio effect
        if (MainSoundManager.Instance != null)
        {
            MainSoundManager.Instance.PlaySFX("Crash");
        }
        
        // Notify the GameModeController to end the current game session, otherwise fallback reload
        if (MainGameModeController.Instance != null)
        {
            MainGameModeController.Instance.EndGame("Crashed into " + causeOfDeath);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
