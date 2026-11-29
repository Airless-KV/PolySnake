package com.polysnake.launcher;

import java.io.IOException;
import java.net.URISyntaxException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Locale;
import java.util.Set;

/**
 * Resolves shared settings/results directories, launcher assets, and game executables across OSes.
 */
public final class LauncherPaths {
    private static Path manualGameOverride;

    private LauncherPaths() {
    }

    public static boolean isWindows() {
        return System.getProperty("os.name", "").toLowerCase(Locale.ROOT).contains("win");
    }

    public static boolean isLinux() {
        return System.getProperty("os.name", "").toLowerCase(Locale.ROOT).contains("linux");
    }

    public static void setManualGameOverride(Path gamePath) {
        manualGameOverride = gamePath;
    }

    public static Path getDataDirectory() {
        String envDir = System.getenv("POLYSNAKE_DATA_DIR");
        if (envDir != null && !envDir.isBlank()) {
            return ensureDirectory(Paths.get(envDir.trim()));
        }

        if (isLinux()) {
            String xdgConfig = System.getenv("XDG_CONFIG_HOME");
            Path base = (xdgConfig != null && !xdgConfig.isBlank())
                    ? Paths.get(xdgConfig.trim())
                    : Paths.get(System.getProperty("user.home", "."), ".config");
            return ensureDirectory(base.resolve("PolySnake"));
        }

        return ensureDirectory(Paths.get(System.getProperty("user.home", "."), "Documents"));
    }

    public static Path getDataFile(String fileName) {
        return getDataDirectory().resolve(fileName);
    }

    public static Path findAsset(String fileName) {
        return findExistingFile(
                Paths.get("Assets", fileName).toString(),
                Paths.get("PolySnake_Launcher", "Assets", fileName).toString(),
                Paths.get("PolySnake_Launcher_Java", "Assets", fileName).toString()
        );
    }

    public static Path findBackgroundImage() {
        String[] candidates = {"background.png", "background.gif", "background.jpg"};
        for (String name : candidates) {
            Path found = findExistingFile(
                    name,
                    Paths.get("Assets", name).toString(),
                    Paths.get("PolySnake_Launcher", name).toString(),
                    Paths.get("PolySnake_Launcher_Java", name).toString()
            );
            if (found != null) {
                return found;
            }
        }
        return null;
    }

    public static Path findGameExecutable() {
        if (manualGameOverride != null && Files.isRegularFile(manualGameOverride)) {
            return manualGameOverride.toAbsolutePath().normalize();
        }

        String envGame = System.getenv("POLYSNAKE_GAME_PATH");
        if (envGame != null && !envGame.isBlank()) {
            Path envPath = Paths.get(envGame.trim());
            if (Files.isRegularFile(envPath)) {
                return envPath.toAbsolutePath().normalize();
            }
        }

        if (isWindows()) {
            return findExistingFile(
                    "PolySnake.exe",
                    Paths.get("PolySnake_Build", "PolySnake.exe").toString(),
                    Paths.get("PolySnake_Game", "PolySnake_Build", "PolySnake.exe").toString()
            );
        }

        return findExistingFile(
                "PolySnake.x86_64",
                "PolySnake",
                Paths.get("PolySnake_Build_Linux", "PolySnake.x86_64").toString(),
                Paths.get("PolySnake_Build_Linux", "PolySnake").toString(),
                Paths.get("PolySnake_Game", "PolySnake_Build_Linux", "PolySnake.x86_64").toString(),
                Paths.get("PolySnake_Game", "PolySnake_Build_Linux", "PolySnake").toString(),
                Paths.get("PolySnake_Game", "Builds", "Linux", "PolySnake.x86_64").toString(),
                Paths.get("PolySnake_Game", "Builds", "Linux", "PolySnake").toString(),
                Paths.get("PolySnake_Game", "Builds", "PolySnake.x86_64").toString(),
                Paths.get("PolySnake_Game", "Builds", "PolySnake").toString()
        );
    }

    public static Path findExistingFile(String... relativeCandidates) {
        for (Path root : enumerateSearchRoots()) {
            for (String rel : relativeCandidates) {
                Path candidate = root.resolve(rel);
                if (Files.isRegularFile(candidate)) {
                    return candidate.toAbsolutePath().normalize();
                }
            }
        }
        return null;
    }

    private static List<Path> enumerateSearchRoots() {
        Set<Path> roots = new LinkedHashSet<>();
        List<Path> starts = new ArrayList<>();
        starts.add(Paths.get("").toAbsolutePath().normalize());

        try {
            Path codePath = Paths.get(LauncherPaths.class.getProtectionDomain().getCodeSource().getLocation().toURI());
            starts.add(Files.isDirectory(codePath) ? codePath : codePath.getParent());
        } catch (URISyntaxException | NullPointerException ignored) {
        }

        for (Path start : starts) {
            Path current = start;
            for (int depth = 0; current != null && depth < 8; depth++) {
                roots.add(current);
                current = current.getParent();
            }
        }
        return new ArrayList<>(roots);
    }

    private static Path ensureDirectory(Path dir) {
        Path normalized = dir.toAbsolutePath().normalize();
        try {
            Files.createDirectories(normalized);
        } catch (IOException ignored) {
        }
        return normalized;
    }
}
