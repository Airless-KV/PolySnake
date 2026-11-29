using System;
using System.Collections.Generic;
using System.IO;

namespace PolySnake_Launcher
{
    /// <summary>
    /// Resolves launcher assets and game binaries relative to the executable or repository root.
    /// </summary>
    internal static class PathResolver
    {
        public static string? FindExistingFile(params string[] relativeCandidates)
        {
            foreach (string root in EnumerateSearchRoots())
            {
                foreach (string relativePath in relativeCandidates)
                {
                    string candidate = Path.Combine(root, relativePath);
                    if (File.Exists(candidate))
                    {
                        return Path.GetFullPath(candidate);
                    }
                }
            }

            return null;
        }

        private static IEnumerable<string> EnumerateSearchRoots()
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string[] starts =
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Directory.GetCurrentDirectory()
            };

            foreach (string start in starts)
            {
                if (string.IsNullOrWhiteSpace(start)) continue;

                DirectoryInfo? current = new DirectoryInfo(start);
                for (int depth = 0; current != null && depth < 8; depth++, current = current.Parent)
                {
                    if (seen.Add(current.FullName))
                    {
                        yield return current.FullName;
                    }
                }
            }
        }
    }
}
