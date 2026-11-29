package com.polysnake.launcher;

import javafx.animation.KeyFrame;
import javafx.animation.Timeline;
import javafx.geometry.Pos;
import javafx.scene.control.Button;
import javafx.scene.control.Label;
import javafx.scene.control.Slider;
import javafx.scene.control.TextField;
import javafx.scene.image.Image;
import javafx.scene.image.ImageView;
import javafx.scene.layout.Pane;
import javafx.scene.layout.StackPane;
import javafx.stage.FileChooser;
import javafx.util.Duration;

import java.io.File;
import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;

/**
 * Level configuration and game launch screen matching Form1.
 */
public class PlayView extends Pane {
    private final MainApp app;
    private final UiHelper.DarkSelect comboDifficulty;
    private final Label lblPlayerSpeed;
    private final Slider sliderPlayerSpeed;
    private final UiHelper.DarkSelect comboMapType;
    private final Label lblMapSize;
    private final Slider sliderMapSize;
    private final UiHelper.DarkSelect comboTimeOfDay;
    private final UiHelper.DarkSelect comboGameMode;
    private final Label lblTimeLimit;
    private final TextField txtTimeLimit;
    private final Label lblTargetSize;
    private final TextField txtTargetSize;
    private final ImageView previewImageView;
    private final Timeline resultsTimer;

    public PlayView(MainApp app) {
        this.app = app;
        setPrefSize(1280, 720);
        getStyleClass().add("root-pane");

        Button btnBack = new Button("◀ Back");
        btnBack.getStyleClass().add("secondary-button");
        btnBack.setLayoutX(12);
        btnBack.setLayoutY(12);
        btnBack.setPrefSize(94, 32);
        btnBack.setStyle(UiHelper.fontStyle(10, false));
        btnBack.setOnAction(e -> app.showHomeView());

        double labelX = 28;
        double controlX = 185;
        double controlW = 185;

        Label lblDifficulty = makeLabel("Difficulty:", labelX, 60);
        comboDifficulty = new UiHelper.DarkSelect(app, controlW, 32, "Easy", "Normal", "Hard", "Custom");
        comboDifficulty.setLayoutX(controlX);
        comboDifficulty.setLayoutY(56);

        lblPlayerSpeed = makeLabel("Player Speed: 10", labelX, 120);
        sliderPlayerSpeed = makeIntSlider(5, 50, 10, controlX, 122, controlW);

        Pane sep1 = makeSeparator(labelX, 180, 342);

        Label lblMapType = makeLabel("Map Type:", labelX, 210);
        comboMapType = new UiHelper.DarkSelect(app, controlW, 32,
                "Sphere", "Cube", "Capsule", "TM1_MainTestScene");
        comboMapType.setLayoutX(controlX);
        comboMapType.setLayoutY(206);

        lblMapSize = makeLabel("Map Size: 25", labelX, 270);
        sliderMapSize = makeIntSlider(5, 50, 25, controlX, 272, controlW);

        Label lblTimeOfDay = makeLabel("Time of Day:", labelX, 330);
        comboTimeOfDay = new UiHelper.DarkSelect(app, controlW, 32, "Day", "Night");
        comboTimeOfDay.setLayoutX(controlX);
        comboTimeOfDay.setLayoutY(326);

        Pane sep2 = makeSeparator(labelX, 390, 342);

        Label lblGameMode = makeLabel("Game Mode:", labelX, 420);
        comboGameMode = new UiHelper.DarkSelect(app, controlW, 32, "Survival", "Time Trial", "Goal Size");
        comboGameMode.setLayoutX(controlX);
        comboGameMode.setLayoutY(416);

        lblTimeLimit = makeLabel("Time Limit:", labelX, 480);
        txtTimeLimit = makeTextField("120", controlX, 476, controlW, 6, true);

        lblTargetSize = makeLabel("Target Size:", labelX, 480);
        txtTargetSize = makeTextField("50", controlX, 476, controlW, 3, false);

        Pane sep3 = makeSeparator(labelX, 540, 342);

        Button btnLaunchGame = new Button("LAUNCH GAME");
        btnLaunchGame.getStyleClass().add("primary-button");
        btnLaunchGame.setLayoutX(labelX);
        btnLaunchGame.setLayoutY(570);
        btnLaunchGame.setPrefSize(342, 50);
        btnLaunchGame.setStyle(UiHelper.fontStyle(12, true));
        btnLaunchGame.setOnAction(e -> onLaunchGame());

        Button btnSaveConfig = new Button("Save Config");
        btnSaveConfig.getStyleClass().add("secondary-button");
        btnSaveConfig.setLayoutX(labelX);
        btnSaveConfig.setLayoutY(634);
        btnSaveConfig.setPrefSize(165, 32);
        btnSaveConfig.setStyle(UiHelper.fontStyle(8.5, false));
        btnSaveConfig.setOnAction(e -> onSaveConfig());

        Button btnBrowseGame = new Button("Locate Binary...");
        btnBrowseGame.getStyleClass().add("secondary-button");
        btnBrowseGame.setLayoutX(labelX + 177);
        btnBrowseGame.setLayoutY(634);
        btnBrowseGame.setPrefSize(165, 32);
        btnBrowseGame.setStyle(UiHelper.fontStyle(8.5, false));
        btnBrowseGame.setOnAction(e -> promptForGameBinary());

        previewImageView = new ImageView();
        previewImageView.setPreserveRatio(true);
        previewImageView.setFitWidth(790);
        previewImageView.setFitHeight(490);

        StackPane previewFrame = new StackPane(previewImageView);
        previewFrame.getStyleClass().add("preview-box");
        previewFrame.setLayoutX(410);
        previewFrame.setLayoutY(60);
        previewFrame.setPrefSize(800, 500);

        Label lblTitle = new Label("POLYSNAKE");
        lblTitle.setLayoutX(410);
        lblTitle.setLayoutY(600);
        lblTitle.setPrefSize(800, 60);
        lblTitle.setAlignment(Pos.CENTER);
        lblTitle.setStyle(UiHelper.fontStyle(24, true) + "-fx-text-fill: #ffffff;");

        getChildren().addAll(
                btnBack,
                lblDifficulty, comboDifficulty,
                lblPlayerSpeed, sliderPlayerSpeed,
                sep1,
                lblMapType, comboMapType,
                lblMapSize, sliderMapSize,
                lblTimeOfDay, comboTimeOfDay,
                sep2,
                lblGameMode, comboGameMode,
                lblTimeLimit, txtTimeLimit,
                lblTargetSize, txtTargetSize,
                sep3,
                btnLaunchGame, btnSaveConfig, btnBrowseGame,
                previewFrame, lblTitle
        );

        sliderMapSize.valueProperty().addListener((obs, oldV, newV) ->
                lblMapSize.setText("Map Size: " + Math.round(newV.doubleValue())));
        sliderPlayerSpeed.valueProperty().addListener((obs, oldV, newV) ->
                lblPlayerSpeed.setText("Player Speed: " + Math.round(newV.doubleValue())));

        comboDifficulty.setOnAction(this::updateDifficultySelection);
        comboGameMode.setOnAction(this::updateGameModeInputs);
        comboMapType.setOnAction(this::updatePreviewImage);
        comboTimeOfDay.setOnAction(this::updatePreviewImage);

        loadDraft(app.getGameSettingsDraft());

        resultsTimer = new Timeline(new KeyFrame(Duration.seconds(1), e -> checkResultsFile()));
        resultsTimer.setCycleCount(Timeline.INDEFINITE);
        resultsTimer.play();

        UiHelper.enableWindowDrag(this, app.getStage());
    }

    public void stopWatcher() {
        resultsTimer.stop();
    }

    public void saveDraftToMemory() {
        app.setGameSettingsDraft(buildSettingsFromInputs());
    }

    private void loadDraft(Models.GameSettings draft) {
        if (draft == null) {
            draft = Models.GameSettings.load();
        }

        if (comboMapType.getItems().contains(draft.mapMode)) {
            comboMapType.setValueSilently(draft.mapMode);
        } else {
            comboMapType.selectIndex(0);
        }

        int mapSizeVal = clampInt(Math.round(draft.mapSize), 5, 50);
        sliderMapSize.setValue(mapSizeVal);
        lblMapSize.setText("Map Size: " + mapSizeVal);

        if (comboTimeOfDay.getItems().contains(draft.timeOfDay)) {
            comboTimeOfDay.setValueSilently(draft.timeOfDay);
        } else {
            comboTimeOfDay.selectIndex(0);
        }

        String uiMode = switch (draft.gameMode) {
            case "Time Limit" -> "Time Trial";
            case "Target Size" -> "Goal Size";
            default -> "Survival";
        };
        if (comboGameMode.getItems().contains(uiMode)) {
            comboGameMode.setValueSilently(uiMode);
        } else {
            comboGameMode.selectIndex(0);
        }

        txtTimeLimit.setText(formatTimeLimit(clampFloat(draft.timeLimitSeconds, 0.1f, 5940f)));
        txtTargetSize.setText(Integer.toString(clampInt(draft.targetSize, 1, 999)));

        if (comboDifficulty.getItems().contains(draft.difficulty)) {
            comboDifficulty.setValueSilently(draft.difficulty);
        } else {
            comboDifficulty.selectIndex(1);
        }

        int speedVal = clampInt(Math.round(draft.playerSpeed), 5, 50);
        sliderPlayerSpeed.setValue(speedVal);
        updateDifficultySelection();
        if ("Custom".equals(comboDifficulty.getValue())) {
            sliderPlayerSpeed.setValue(speedVal);
            lblPlayerSpeed.setText("Player Speed: " + speedVal);
        }

        updateGameModeInputs();
        updatePreviewImage();
    }

    private void updateDifficultySelection() {
        String diff = comboDifficulty.getValue();
        if ("Easy".equals(diff)) {
            sliderPlayerSpeed.setValue(5);
            sliderPlayerSpeed.setDisable(true);
        } else if ("Normal".equals(diff)) {
            sliderPlayerSpeed.setValue(10);
            sliderPlayerSpeed.setDisable(true);
        } else if ("Hard".equals(diff)) {
            sliderPlayerSpeed.setValue(20);
            sliderPlayerSpeed.setDisable(true);
        } else {
            sliderPlayerSpeed.setDisable(false);
        }
        lblPlayerSpeed.setText("Player Speed: " + Math.round(sliderPlayerSpeed.getValue()));
    }

    private void updateGameModeInputs() {
        lblTimeLimit.setVisible(false);
        txtTimeLimit.setVisible(false);
        lblTargetSize.setVisible(false);
        txtTargetSize.setVisible(false);

        String mode = comboGameMode.getValue();
        if ("Time Trial".equals(mode)) {
            lblTimeLimit.setVisible(true);
            txtTimeLimit.setVisible(true);
        } else if ("Goal Size".equals(mode)) {
            lblTargetSize.setVisible(true);
            txtTargetSize.setVisible(true);
        }
    }

    private void updatePreviewImage() {
        String mapType = comboMapType.getValue();
        String timeOfDay = comboTimeOfDay.getValue() != null ? comboTimeOfDay.getValue() : "Day";
        if (mapType == null || mapType.isBlank()) {
            previewImageView.setImage(null);
            return;
        }

        String fileName = "TM1_MainTestScene".equals(mapType)
                ? "TM1.png"
                : timeOfDay + mapType + ".png";
        Path assetPath = LauncherPaths.findAsset(fileName);
        if (assetPath == null) {
            previewImageView.setImage(null);
            return;
        }

        try (InputStream in = Files.newInputStream(assetPath)) {
            previewImageView.setImage(new Image(in));
        } catch (Exception ex) {
            previewImageView.setImage(null);
        }
    }

    private Models.GameSettings buildSettingsFromInputs() {
        String selectedMode = comboGameMode.getValue() != null ? comboGameMode.getValue() : "Survival";
        String mappedMode = switch (selectedMode) {
            case "Time Trial" -> "Time Limit";
            case "Goal Size" -> "Target Size";
            default -> selectedMode;
        };

        Models.GameSettings settings = new Models.GameSettings();
        settings.mapMode = comboMapType.getValue() != null ? comboMapType.getValue() : "Sphere";
        settings.mapSize = Math.round(sliderMapSize.getValue());
        settings.gameMode = mappedMode;
        settings.timeLimitSeconds = clampFloat(parseFloat(txtTimeLimit.getText(), 120f), 0.1f, 5940f);
        settings.targetSize = clampInt(parseInt(txtTargetSize.getText(), 50), 1, 999);
        settings.isEndurance = "Survival".equals(selectedMode);
        settings.timeOfDay = comboTimeOfDay.getValue() != null ? comboTimeOfDay.getValue() : "Day";
        settings.playerSpeed = Math.round(sliderPlayerSpeed.getValue());
        settings.difficulty = comboDifficulty.getValue() != null ? comboDifficulty.getValue() : "Normal";
        return settings;
    }

    private void onSaveConfig() {
        try {
            Models.GameSettings settings = buildSettingsFromInputs();
            app.setGameSettingsDraft(settings.copy());
            settings.save();
            UiHelper.showDialog(
                    app,
                    "Game Config Saved",
                    "Game configuration saved to:\n" + Models.GameSettings.getSettingsPath()
            );
        } catch (Exception ex) {
            UiHelper.showDialog(app, "Save Error", "Failed to save game config:\n" + ex.getMessage());
        }
    }

    private void onLaunchGame() {
        try {
            Models.GameSettings settings = buildSettingsFromInputs();
            app.setGameSettingsDraft(settings.copy());
            settings.save();

            Path gameExe = LauncherPaths.findGameExecutable();
            if (gameExe == null) {
                UiHelper.showConfirmDialog(
                        app,
                        "Game Binary Not Found",
                        "Settings saved to:\n" + Models.GameSettings.getSettingsPath() +
                        "\n\nCould not find the PolySnake executable automatically. Would you like to locate it manually?",
                        "Browse...",
                        "Close",
                        pick -> {
                            if (Boolean.TRUE.equals(pick) && promptForGameBinary()) {
                                Path pickedExe = LauncherPaths.findGameExecutable();
                                if (pickedExe != null) {
                                    try {
                                        launchGameProcess(pickedExe);
                                    } catch (IOException ex) {
                                        UiHelper.showDialog(app, "Launch Error", "Failed to launch:\n" + ex.getMessage());
                                    }
                                }
                            }
                        }
                );
                return;
            }

            launchGameProcess(gameExe);
        } catch (Exception ex) {
            UiHelper.showDialog(app, "Launch Error", "An error occurred:\n" + ex.getMessage());
        }
    }

    private void launchGameProcess(Path gameExe) throws IOException {
        File exeFile = gameExe.toFile();
        if (!LauncherPaths.isWindows() && !exeFile.canExecute()) {
            exeFile.setExecutable(true);
        }

        String dataDir = LauncherPaths.getDataDirectory().toString();
        List<String> command = new ArrayList<>();
        command.add(gameExe.toString());
        command.add("--data-dir");
        command.add(dataDir);

        ProcessBuilder pb = new ProcessBuilder(command);
        pb.directory(gameExe.getParent().toFile());
        pb.environment().put("POLYSNAKE_DATA_DIR", dataDir);
        pb.inheritIO();
        pb.start();
    }

    private boolean promptForGameBinary() {
        FileChooser chooser = new FileChooser();
        chooser.setTitle("Select PolySnake Executable");
        File initial = new File(System.getProperty("user.dir", "."));
        if (initial.isDirectory()) {
            chooser.setInitialDirectory(initial);
        }
        File chosen = chooser.showOpenDialog(app.getStage());
        if (chosen != null && chosen.isFile()) {
            LauncherPaths.setManualGameOverride(chosen.toPath());
            return true;
        }
        return false;
    }

    private void checkResultsFile() {
        Path resultsPath = LauncherPaths.getDataFile("SnakeGameResults.json");
        if (!Files.isRegularFile(resultsPath)) {
            return;
        }

        resultsTimer.pause();
        try {
            String json = Files.readString(resultsPath, StandardCharsets.UTF_8);
            Models.GameResults results = Models.GameResults.parse(json);
            Files.deleteIfExists(resultsPath);

            app.getStage().toFront();
            app.getStage().requestFocus();
            UiHelper.showDialog(
                    app,
                    "Score Report",
                    "Game Finished!\n\nReason: " + results.reason + "\nFinal Score: " + results.finalScore
            );
        } catch (Exception ignored) {
        } finally {
            resultsTimer.play();
        }
    }

    private Label makeLabel(String text, double x, double y) {
        Label label = new Label(text);
        label.setLayoutX(x);
        label.setLayoutY(y);
        label.setStyle(UiHelper.fontStyle(11, true) + "-fx-text-fill: #ffffff;");
        return label;
    }

    private Slider makeIntSlider(double min, double max, double val, double x, double y, double width) {
        Slider slider = new Slider(min, max, val);
        slider.setLayoutX(x);
        slider.setLayoutY(y);
        slider.setPrefWidth(width);
        slider.setMajorTickUnit(1);
        slider.setMinorTickCount(0);
        slider.setSnapToTicks(true);
        slider.setBlockIncrement(1);
        return slider;
    }

    private TextField makeTextField(String text, double x, double y, double width, int maxLen, boolean allowDecimal) {
        TextField tf = new TextField(text);
        tf.getStyleClass().add("dark-input");
        tf.setLayoutX(x);
        tf.setLayoutY(y);
        tf.setPrefSize(width, 30);
        tf.setStyle(UiHelper.fontStyle(10, false));
        tf.textProperty().addListener((obs, oldVal, newVal) -> {
            if (newVal == null) return;
            String pattern = allowDecimal ? "[0-9]*(\\.[0-9]*)?" : "[0-9]*";
            if (!newVal.matches(pattern)) {
                tf.setText(oldVal != null ? oldVal : "");
                return;
            }
            if (newVal.length() > maxLen) {
                tf.setText(newVal.substring(0, maxLen));
            }
        });
        return tf;
    }

    private Pane makeSeparator(double x, double y, double width) {
        Pane sep = new Pane();
        sep.getStyleClass().add("separator-line");
        sep.setLayoutX(x);
        sep.setLayoutY(y);
        sep.setPrefSize(width, 2);
        return sep;
    }

    private static String formatTimeLimit(float val) {
        if (Math.abs(val - Math.round(val)) < 0.001f) {
            return Integer.toString(Math.round(val));
        }
        return Float.toString(val);
    }

    private static float parseFloat(String s, float fallback) {
        try {
            return Float.parseFloat(s.trim());
        } catch (Exception ex) {
            return fallback;
        }
    }

    private static int parseInt(String s, int fallback) {
        try {
            return Integer.parseInt(s.trim());
        } catch (Exception ex) {
            return fallback;
        }
    }

    private static float clampFloat(float val, float min, float max) {
        return Math.max(min, Math.min(max, val));
    }

    private static int clampInt(int val, int min, int max) {
        return Math.max(min, Math.min(max, val));
    }
}
