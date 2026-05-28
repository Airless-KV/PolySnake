using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

/// <summary>
/// Static boot manager responsible for initializing the game settings at startup.
/// Loads dynamic launcher options from JSON, configures rendering and audio, 
/// builds game controllers, and navigates to/initializes the target level scene.
/// </summary>
public static class MainGameBootManager
{
    // Global static fields holding game session parameters
    public static string CurrentMapName = "TM1_MainTestScene";
    public static float CurrentMapSize = 200f;
    public static string CurrentGameMode = "TimeLimit";
    public static float TimeLimit = 120f;
    public static int TargetSize = 50;
    public static bool IsEndurance = false;
    public static string TimeOfDay = "Day";
    public static float PlayerSpeed = 20f;
    public static string CurrentDifficulty = "Normal";

    private static bool hasBooted = false;

    [System.Serializable]
    public class GameSettings
    {
        public string MapMode;
        public float MapSize;
        public string GameMode;
        public float TimeLimitSeconds;
        public int TargetSize;
        public bool IsEndurance;
        public string TimeOfDay;
        public float PlayerSpeed;
        public string Difficulty;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void AutoBoot()
    {
        if (hasBooted) return;
        hasBooted = true;

        // Load and apply system video/display settings at boot
        SystemSettings sysSettings = SystemSettings.Load();
        string[] resParts = sysSettings.Resolution.Split('x');
        if (resParts.Length == 2 && int.TryParse(resParts[0], out int w) && int.TryParse(resParts[1], out int h))
        {
            Screen.SetResolution(w, h, sysSettings.Fullscreen);
        }
        Application.targetFrameRate = sysSettings.FrameRateLimit;

        // Resolve game configuration path from documents directory
        string docsPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
        string filePath = Path.Combine(docsPath, "SnakeGameSettings.json");

        if (File.Exists(filePath))
        {
            Debug.Log("Found Settings File! Applying custom rules...");
            
            string jsonText = File.ReadAllText(filePath);
            GameSettings loadedSettings = JsonUtility.FromJson<GameSettings>(jsonText);

            // Override defaults with values parsed from JSON
            CurrentMapName = loadedSettings.MapMode;
            CurrentMapSize = Mathf.Clamp(loadedSettings.MapSize, 5f, 50f);
            CurrentGameMode = loadedSettings.GameMode;
            TimeLimit = loadedSettings.TimeLimitSeconds;
            TargetSize = loadedSettings.TargetSize;
            IsEndurance = loadedSettings.IsEndurance;
            TimeOfDay = string.IsNullOrEmpty(loadedSettings.TimeOfDay) ? "Day" : loadedSettings.TimeOfDay;
            PlayerSpeed = (loadedSettings.PlayerSpeed > 0) ? loadedSettings.PlayerSpeed : 20f;
            CurrentDifficulty = string.IsNullOrEmpty(loadedSettings.Difficulty) ? "Normal" : loadedSettings.Difficulty;
        }
        else
        {
            Debug.LogWarning("No settings file found. Using default testing rules.");
        }

        // Register scene load callback to apply game rules inside the correct scene
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Transition to target level if not currently in it
        if (SceneManager.GetActiveScene().name != CurrentMapName)
        {
            Debug.Log("Loading Map Scene: " + CurrentMapName);
            SceneManager.LoadScene(CurrentMapName);
        }
        else
        {
            ApplyRulesToWorld();
        }
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == CurrentMapName)
        {
            ApplyRulesToWorld();
        }
    }

    private static void ApplyRulesToWorld()
    {
        // Fetch the apple object to update its coordinates and limits relative to map scale
        MainApple appleScript = Object.FindAnyObjectByType<MainApple>();
        if (appleScript != null)
        {
            if (CurrentMapName.Contains("Flat")) 
                appleScript.currentMapMode = MainApple.MapMode.Flat2D;
            else 
                appleScript.currentMapMode = MainApple.MapMode.Spherical3D;
                
            appleScript.orbitRadius = CurrentMapSize * 2f; 
            appleScript.flatMapSize = new Vector2(CurrentMapSize, CurrentMapSize);
            appleScript.flatSkyHeight = CurrentMapSize * 2f;

            if (appleScript.geometryCenter != null)
            {
                appleScript.geometryCenter.localScale = Vector3.one * CurrentMapSize;
                Debug.Log("Resized Map visually to: " + CurrentMapSize);
            }

            // Sync transforms to update physics collider bounds
            Physics.SyncTransforms();

            // Spawn apple at its first random location
            appleScript.RandomizePosition();
        }

        // Reposition player onto surface
        RepositionPlayer(appleScript);

        // Instantiate Referee / Game Mode controller in scene
        GameObject referee = new GameObject("GameModeReferee");
        referee.AddComponent<MainGameModeController>();

        // Instantiate Score Manager in scene
        GameObject scoreMgr = new GameObject("ScoreManager");
        scoreMgr.AddComponent<MainScoreManager>();

        // Instantiate Sound Manager singleton if not present
        if (MainSoundManager.Instance == null)
        {
            GameObject soundObj = new GameObject("SoundManager");
            soundObj.AddComponent<MainSoundManager>();
        }
        MainSoundManager.Instance.PlayMusicForDifficulty(CurrentDifficulty);

        // Instantiate Pause Settings controller if not present
        if (MainInGameSettings.Instance == null)
        {
            GameObject settingsObj = new GameObject("InGameSettings");
            settingsObj.AddComponent<MainInGameSettings>();
        }

        // Disable death walls if endurance mode is enabled
        if (IsEndurance)
        {
            GameObject[] walls = GameObject.FindGameObjectsWithTag("wallCollision_Death");
            foreach (GameObject wall in walls)
            {
                wall.SetActive(false); 
            }
            Debug.Log("Endurance Mode: Disabled Walls.");
        }

        // Load day/night skybox material from Resources
        string skyboxName = (TimeOfDay == "Night") ? "FS002_Night_Moonless" : "FS002_Day_Sunless";
        Material skyMat = Resources.Load<Material>(skyboxName);
        if (skyMat != null)
        {
            RenderSettings.skybox = skyMat;
            DynamicGI.UpdateEnvironment();
            Debug.Log($"Successfully applied {skyboxName}!");
        }
        else
        {
            Debug.LogWarning($"Could not find skybox material '{skyboxName}' in any Resources folder. You must move it to a Resources folder for this to work!");
        }
    }

    private static void RepositionPlayer(MainApple appleScript)
    {
        if (appleScript == null || appleScript.geometryCenter == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("snakeHead_Player");
        if (player != null)
        {
            // Calculate start coordinates directly overhead and project down to find planet surface
            Vector3 startPos = appleScript.geometryCenter.position + (Vector3.up * CurrentMapSize * 2f);
            Vector3 direction = -Vector3.up;

            RaycastHit hit;
            if (Physics.Raycast(startPos, direction, out hit, CurrentMapSize * 4f, appleScript.groundLayer))
            {
                float verticalOffset = 0.6f;
                player.transform.position = hit.point + (hit.normal * verticalOffset);
                
                // Align player UP normal with surface normal
                player.transform.up = hit.normal;

                // Pass player speed configurations
                MainPlayerInputHandler inputHandler = player.GetComponent<MainPlayerInputHandler>();
                if (inputHandler != null)
                {
                    inputHandler.moveSpeed = PlayerSpeed;
                    Debug.Log($"Applied Player Speed: {PlayerSpeed}");
                }
                
                Debug.Log("Successfully repositioned Player to the new planet surface!");
            }
            else
            {
                Debug.LogWarning("RepositionPlayer failed: Raycast could not find the ground layer.");
            }
        }
        else
        {
            Debug.LogWarning("Could not find the player to reposition (looking for tag 'snakeHead_Player').");
        }
    }
}
