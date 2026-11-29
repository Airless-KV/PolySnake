package com.polysnake.launcher;

import javafx.geometry.Pos;
import javafx.scene.control.Button;
import javafx.scene.control.CheckBox;
import javafx.scene.control.Label;
import javafx.scene.control.Slider;
import javafx.scene.layout.Pane;

/**
 * Display, FPS limit, fullscreen, and audio volume settings screen matching SettingsForm.
 */
public class SettingsView extends Pane {
    private final MainApp app;
    private final UiHelper.DarkSelect comboResolution;
    private final UiHelper.DarkSelect comboFrameRate;
    private final CheckBox chkFullscreen;
    private final Slider sliderMasterVol;
    private final Slider sliderMusicVol;
    private final Slider sliderSfxVol;
    private final Label lblMasterVolVal;
    private final Label lblMusicVolVal;
    private final Label lblSfxVolVal;

    public SettingsView(MainApp app) {
        this.app = app;
        setPrefSize(1280, 720);
        getStyleClass().add("root-pane");

        Label lblTitle = new Label("SYSTEM SETTINGS");
        lblTitle.setLayoutX(0);
        lblTitle.setLayoutY(40);
        lblTitle.setPrefSize(1280, 70);
        lblTitle.setAlignment(Pos.CENTER);
        lblTitle.setStyle(UiHelper.fontStyle(30, true) + "-fx-text-fill: #ffffff;");

        Pane pnlVideo = new Pane();
        pnlVideo.getStyleClass().add("card-panel");
        pnlVideo.setLayoutX(280);
        pnlVideo.setLayoutY(160);
        pnlVideo.setPrefSize(300, 360);

        Label lblVideoHeader = new Label("Display / Video");
        lblVideoHeader.getStyleClass().add("section-header");
        lblVideoHeader.setLayoutX(20);
        lblVideoHeader.setLayoutY(20);
        lblVideoHeader.setStyle(UiHelper.fontStyle(16, true) + "-fx-text-fill: #007acc;");

        Label lblResolution = makeSettingLabel("Resolution", 20, 90);
        comboResolution = new UiHelper.DarkSelect(app, 200, 32,
                "1920x1080", "1280x720", "2560x1440", "1600x900", "1024x768");
        comboResolution.setLayoutX(20);
        comboResolution.setLayoutY(125);

        Label lblFrameRate = makeSettingLabel("Frame Rate Limit", 20, 190);
        comboFrameRate = new UiHelper.DarkSelect(app, 200, 32,
                "30 FPS", "60 FPS", "120 FPS", "144 FPS", "Unlimited");
        comboFrameRate.setLayoutX(20);
        comboFrameRate.setLayoutY(225);

        chkFullscreen = new CheckBox("Fullscreen Mode");
        chkFullscreen.setLayoutX(20);
        chkFullscreen.setLayoutY(285);
        chkFullscreen.setStyle(UiHelper.fontStyle(11, false));

        pnlVideo.getChildren().addAll(
                lblVideoHeader, lblResolution, comboResolution,
                lblFrameRate, comboFrameRate, chkFullscreen
        );

        Pane pnlAudio = new Pane();
        pnlAudio.getStyleClass().add("card-panel");
        pnlAudio.setLayoutX(700);
        pnlAudio.setLayoutY(160);
        pnlAudio.setPrefSize(300, 360);

        Label lblAudioHeader = new Label("Audio / Volume");
        lblAudioHeader.getStyleClass().add("section-header");
        lblAudioHeader.setLayoutX(20);
        lblAudioHeader.setLayoutY(20);
        lblAudioHeader.setStyle(UiHelper.fontStyle(16, true) + "-fx-text-fill: #007acc;");

        Label lblMasterVol = makeSettingLabel("Master Volume", 20, 80);
        sliderMasterVol = makeVolSlider(20, 114);
        lblMasterVolVal = makeVolValueLabel("100%", 230, 110);

        Label lblMusicVol = makeSettingLabel("Music / BGM Volume", 20, 170);
        sliderMusicVol = makeVolSlider(20, 204);
        lblMusicVolVal = makeVolValueLabel("80%", 230, 200);

        Label lblSfxVol = makeSettingLabel("SFX Volume", 20, 260);
        sliderSfxVol = makeVolSlider(20, 294);
        lblSfxVolVal = makeVolValueLabel("80%", 230, 290);

        pnlAudio.getChildren().addAll(
                lblAudioHeader,
                lblMasterVol, sliderMasterVol, lblMasterVolVal,
                lblMusicVol, sliderMusicVol, lblMusicVolVal,
                lblSfxVol, sliderSfxVol, lblSfxVolVal
        );

        sliderMasterVol.valueProperty().addListener((o, ov, nv) ->
                lblMasterVolVal.setText(Math.round(nv.doubleValue()) + "%"));
        sliderMusicVol.valueProperty().addListener((o, ov, nv) ->
                lblMusicVolVal.setText(Math.round(nv.doubleValue()) + "%"));
        sliderSfxVol.valueProperty().addListener((o, ov, nv) ->
                lblSfxVolVal.setText(Math.round(nv.doubleValue()) + "%"));

        Button btnSave = new Button("✔   SAVE & APPLY");
        btnSave.getStyleClass().add("primary-button");
        btnSave.setLayoutX(410);
        btnSave.setLayoutY(570);
        btnSave.setPrefSize(210, 50);
        btnSave.setStyle(UiHelper.fontStyle(12, true));
        btnSave.setOnAction(e -> onSave());

        Button btnCancel = new Button("✖   CANCEL");
        btnCancel.getStyleClass().add("secondary-button");
        btnCancel.setLayoutX(660);
        btnCancel.setLayoutY(570);
        btnCancel.setPrefSize(210, 50);
        btnCancel.setStyle(UiHelper.fontStyle(12, false));
        btnCancel.setOnAction(e -> app.showHomeView());

        getChildren().addAll(lblTitle, pnlVideo, pnlAudio, btnSave, btnCancel);
        loadCurrentSettings();
        UiHelper.enableWindowDrag(this, app.getStage());
    }

    private void loadCurrentSettings() {
        Models.SystemSettings current = Models.SystemSettings.load();

        if (comboResolution.getItems().contains(current.resolution)) {
            comboResolution.setValueSilently(current.resolution);
        } else {
            comboResolution.selectIndex(1);
        }

        String fpsText = switch (current.frameRateLimit) {
            case 30 -> "30 FPS";
            case 60 -> "60 FPS";
            case 120 -> "120 FPS";
            case 144 -> "144 FPS";
            default -> "Unlimited";
        };
        comboFrameRate.setValueSilently(fpsText);

        chkFullscreen.setSelected(current.fullscreen);

        int masterPct = clampPercent((int) Math.round(current.masterVolume * 100));
        int musicPct = clampPercent((int) Math.round(current.musicVolume * 100));
        int sfxPct = clampPercent((int) Math.round(current.sfxVolume * 100));

        sliderMasterVol.setValue(masterPct);
        sliderMusicVol.setValue(musicPct);
        sliderSfxVol.setValue(sfxPct);
        lblMasterVolVal.setText(masterPct + "%");
        lblMusicVolVal.setText(musicPct + "%");
        lblSfxVolVal.setText(sfxPct + "%");
    }

    private void onSave() {
        try {
            Models.SystemSettings current = new Models.SystemSettings();
            if (comboResolution.getValue() != null) {
                current.resolution = comboResolution.getValue();
            }
            if (comboFrameRate.getValue() != null) {
                current.frameRateLimit = switch (comboFrameRate.getValue()) {
                    case "30 FPS" -> 30;
                    case "60 FPS" -> 60;
                    case "120 FPS" -> 120;
                    case "144 FPS" -> 144;
                    default -> -1;
                };
            }
            current.fullscreen = chkFullscreen.isSelected();
            current.masterVolume = Math.round(sliderMasterVol.getValue()) / 100f;
            current.musicVolume = Math.round(sliderMusicVol.getValue()) / 100f;
            current.sfxVolume = Math.round(sliderSfxVol.getValue()) / 100f;
            current.save();

            UiHelper.showConfirmDialog(
                    app,
                    "Settings Saved",
                    "System settings saved to:\n" + Models.SystemSettings.getSettingsPath(),
                    "OK",
                    null,
                    ok -> app.showHomeView()
            );
        } catch (Exception ex) {
            UiHelper.showDialog(app, "Save Error", "Failed to save settings:\n" + ex.getMessage());
        }
    }

    private Label makeSettingLabel(String text, double x, double y) {
        Label label = new Label(text);
        label.setLayoutX(x);
        label.setLayoutY(y);
        label.setStyle(UiHelper.fontStyle(11, false) + "-fx-text-fill: #ffffff;");
        return label;
    }

    private Slider makeVolSlider(double x, double y) {
        Slider slider = new Slider(0, 100, 80);
        slider.setLayoutX(x);
        slider.setLayoutY(y);
        slider.setPrefWidth(200);
        slider.setMajorTickUnit(1);
        slider.setMinorTickCount(0);
        slider.setSnapToTicks(true);
        slider.setBlockIncrement(1);
        return slider;
    }

    private Label makeVolValueLabel(String text, double x, double y) {
        Label label = new Label(text);
        label.setLayoutX(x);
        label.setLayoutY(y);
        label.setPrefSize(50, 25);
        label.setAlignment(Pos.CENTER_RIGHT);
        label.setStyle(UiHelper.fontStyle(11, true) + "-fx-text-fill: #ffffff;");
        return label;
    }

    private static int clampPercent(int pct) {
        return Math.max(0, Math.min(100, pct));
    }
}
