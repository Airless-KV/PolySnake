using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Resolves the shared directory used for PolySnake settings and match results JSON files
/// across Windows and Linux launchers and Unity builds.
/// </summary>
public static class PolySnakePaths
{
    private static string cachedDataDirectory;

    public static string GetDataDirectory()
    {
        if (!string.IsNullOrEmpty(cachedDataDirectory))
            return cachedDataDirectory;

        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--data-dir" && i + 1 < args.Length && !string.IsNullOrWhiteSpace(args[i + 1]))
            {
                return CacheDirectory(args[i + 1]);
            }

            const string prefix = "--data-dir=";
            if (args[i].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                string value = args[i].Substring(prefix.Length);
                if (!string.IsNullOrWhiteSpace(value))
                    return CacheDirectory(value);
            }
        }

        string envDir = Environment.GetEnvironmentVariable("POLYSNAKE_DATA_DIR");
        if (!string.IsNullOrWhiteSpace(envDir))
        {
            return CacheDirectory(envDir);
        }

        if (Application.platform == RuntimePlatform.LinuxPlayer ||
            Application.platform == RuntimePlatform.LinuxEditor)
        {
            string xdgConfig = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            if (string.IsNullOrWhiteSpace(xdgConfig))
            {
                string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                if (string.IsNullOrWhiteSpace(home))
                    home = Environment.GetEnvironmentVariable("HOME") ?? ".";
                xdgConfig = Path.Combine(home, ".config");
            }
            return CacheDirectory(Path.Combine(xdgConfig, "PolySnake"));
        }

        string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        return CacheDirectory(docsPath);
    }

    public static string GetFilePath(string fileName)
    {
        return Path.Combine(GetDataDirectory(), fileName);
    }

    private static string CacheDirectory(string path)
    {
        string fullPath = Path.GetFullPath(path.Trim());
        try
        {
            if (!Directory.Exists(fullPath))
                Directory.CreateDirectory(fullPath);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Failed to create PolySnake data directory '" + fullPath + "': " + ex.Message);
        }
        cachedDataDirectory = fullPath;
        return cachedDataDirectory;
    }
}
