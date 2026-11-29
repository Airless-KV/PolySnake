package com.polysnake.launcher;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.Locale;
import java.util.Map;

/**
 * Shared JSON-serializable data models exchanged with the PolySnake Unity player.
 */
public final class Models {
    private Models() {
    }

    public static class SystemSettings {
        public String resolution = "1280x720";
        public int frameRateLimit = 60;
        public boolean fullscreen = false;
        public float masterVolume = 1.0f;
        public float musicVolume = 0.8f;
        public float sfxVolume = 0.8f;

        public static Path getSettingsPath() {
            return LauncherPaths.getDataFile("SnakeSystemSettings.json");
        }

        public static SystemSettings load() {
            SystemSettings settings = new SystemSettings();
            Path path = getSettingsPath();
            if (!Files.isRegularFile(path)) {
                return settings;
            }
            try {
                String json = Files.readString(path, StandardCharsets.UTF_8);
                Map<String, String> map = JsonHelper.parseFlatObject(json);
                if (map.containsKey("Resolution")) settings.resolution = map.get("Resolution");
                if (map.containsKey("FrameRateLimit")) settings.frameRateLimit = parseInt(map.get("FrameRateLimit"), 60);
                if (map.containsKey("Fullscreen")) settings.fullscreen = Boolean.parseBoolean(map.get("Fullscreen"));
                if (map.containsKey("MasterVolume")) settings.masterVolume = parseFloat(map.get("MasterVolume"), 1.0f);
                if (map.containsKey("MusicVolume")) settings.musicVolume = parseFloat(map.get("MusicVolume"), 0.8f);
                if (map.containsKey("SFXVolume")) settings.sfxVolume = parseFloat(map.get("SFXVolume"), 0.8f);
            } catch (IOException ignored) {
            }
            return settings;
        }

        public void save() throws IOException {
            String json = String.format(Locale.ROOT,
                    "{\n" +
                    "  \"Resolution\": %s,\n" +
                    "  \"FrameRateLimit\": %d,\n" +
                    "  \"Fullscreen\": %s,\n" +
                    "  \"MasterVolume\": %.2f,\n" +
                    "  \"MusicVolume\": %.2f,\n" +
                    "  \"SFXVolume\": %.2f\n" +
                    "}\n",
                    JsonHelper.quote(resolution),
                    frameRateLimit,
                    fullscreen,
                    masterVolume,
                    musicVolume,
                    sfxVolume);
            Files.writeString(getSettingsPath(), json, StandardCharsets.UTF_8);
        }
    }

    public static class GameSettings {
        public String mapMode = "Sphere";
        public float mapSize = 25f;
        public String gameMode = "Survival";
        public float timeLimitSeconds = 120f;
        public int targetSize = 50;
        public boolean isEndurance = true;
        public String timeOfDay = "Day";
        public float playerSpeed = 10f;
        public String difficulty = "Normal";

        public static Path getSettingsPath() {
            return LauncherPaths.getDataFile("SnakeGameSettings.json");
        }

        public static GameSettings load() {
            GameSettings settings = new GameSettings();
            Path path = getSettingsPath();
            if (!Files.isRegularFile(path)) {
                return settings;
            }
            try {
                String json = Files.readString(path, StandardCharsets.UTF_8);
                Map<String, String> map = JsonHelper.parseFlatObject(json);
                if (map.containsKey("MapMode")) settings.mapMode = map.get("MapMode");
                if (map.containsKey("MapSize")) settings.mapSize = parseFloat(map.get("MapSize"), 25f);
                if (map.containsKey("GameMode")) settings.gameMode = map.get("GameMode");
                if (map.containsKey("TimeLimitSeconds")) settings.timeLimitSeconds = parseFloat(map.get("TimeLimitSeconds"), 120f);
                if (map.containsKey("TargetSize")) settings.targetSize = parseInt(map.get("TargetSize"), 50);
                if (map.containsKey("IsEndurance")) settings.isEndurance = Boolean.parseBoolean(map.get("IsEndurance"));
                if (map.containsKey("TimeOfDay")) settings.timeOfDay = map.get("TimeOfDay");
                if (map.containsKey("PlayerSpeed")) settings.playerSpeed = parseFloat(map.get("PlayerSpeed"), 10f);
                if (map.containsKey("Difficulty")) settings.difficulty = map.get("Difficulty");
            } catch (IOException ignored) {
            }
            return settings;
        }

        public GameSettings copy() {
            GameSettings c = new GameSettings();
            c.mapMode = this.mapMode;
            c.mapSize = this.mapSize;
            c.gameMode = this.gameMode;
            c.timeLimitSeconds = this.timeLimitSeconds;
            c.targetSize = this.targetSize;
            c.isEndurance = this.isEndurance;
            c.timeOfDay = this.timeOfDay;
            c.playerSpeed = this.playerSpeed;
            c.difficulty = this.difficulty;
            return c;
        }

        public void save() throws IOException {
            String json = String.format(Locale.ROOT,
                    "{\n" +
                    "  \"MapMode\": %s,\n" +
                    "  \"MapSize\": %.2f,\n" +
                    "  \"GameMode\": %s,\n" +
                    "  \"TimeLimitSeconds\": %.2f,\n" +
                    "  \"TargetSize\": %d,\n" +
                    "  \"IsEndurance\": %s,\n" +
                    "  \"TimeOfDay\": %s,\n" +
                    "  \"PlayerSpeed\": %.2f,\n" +
                    "  \"Difficulty\": %s\n" +
                    "}\n",
                    JsonHelper.quote(mapMode),
                    mapSize,
                    JsonHelper.quote(gameMode),
                    timeLimitSeconds,
                    targetSize,
                    isEndurance,
                    JsonHelper.quote(timeOfDay),
                    playerSpeed,
                    JsonHelper.quote(difficulty));
            Files.writeString(getSettingsPath(), json, StandardCharsets.UTF_8);
        }
    }

    public static class GameResults {
        public int finalScore;
        public String reason = "";

        public static GameResults parse(String json) {
            GameResults results = new GameResults();
            Map<String, String> map = JsonHelper.parseFlatObject(json);
            results.finalScore = parseInt(map.get("FinalScore"), 0);
            String parsedReason = map.get("Reason");
            results.reason = parsedReason != null ? parsedReason : "";
            return results;
        }
    }

    private static int parseInt(String value, int fallback) {
        if (value == null) return fallback;
        try {
            return Integer.parseInt(value.trim());
        } catch (NumberFormatException ex) {
            return fallback;
        }
    }

    private static float parseFloat(String value, float fallback) {
        if (value == null) return fallback;
        try {
            return Float.parseFloat(value.trim());
        } catch (NumberFormatException ex) {
            return fallback;
        }
    }
}
