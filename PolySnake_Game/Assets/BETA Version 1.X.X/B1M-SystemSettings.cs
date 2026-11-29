using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Data model representing persistent display, performance, and audio configurations.
/// Serializes to and deserializes from a JSON file in the user's Documents folder.
/// </summary>
[Serializable]
public class SystemSettings
{
    public string Resolution = "1280x720";
    public int FrameRateLimit = 60;
    public bool Fullscreen = false;
    public float MasterVolume = 1.0f;
    public float MusicVolume = 0.8f;
    public float SFXVolume = 0.8f;

    public static string GetSettingsPath()
    {
        return PolySnakePaths.GetFilePath("SnakeSystemSettings.json");
    }

    public void ApplyDisplayAndFps(bool forceResolution = false)
    {
        if (!string.IsNullOrEmpty(Resolution))
        {
            string[] resParts = Resolution.Split('x');
            if (resParts.Length == 2 && int.TryParse(resParts[0], out int w) && int.TryParse(resParts[1], out int h))
            {
                FullScreenMode targetMode = Fullscreen ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed;
                if (forceResolution || Screen.width != w || Screen.height != h || Screen.fullScreenMode != targetMode)
                {
                    Screen.SetResolution(w, h, targetMode);
                }
            }
        }

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = FrameRateLimit;
    }

    public static SystemSettings Load()
    {
        string filePath = GetSettingsPath();
        if (File.Exists(filePath))
        {
            try
            {
                string json = File.ReadAllText(filePath);
                SystemSettings settings = JsonUtility.FromJson<SystemSettings>(json);
                if (settings != null) return settings;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Failed to load SystemSettings: " + ex.Message);
            }
        }
        return new SystemSettings();
    }

    public void Save()
    {
        string filePath = GetSettingsPath();
        try
        {
            string json = JsonUtility.ToJson(this, true);
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Failed to save SystemSettings: " + ex.Message);
        }
    }
}
