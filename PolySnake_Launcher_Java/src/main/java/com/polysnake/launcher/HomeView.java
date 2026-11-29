package com.polysnake.launcher;

import javafx.geometry.Pos;
import javafx.scene.control.Button;
import javafx.scene.control.Label;
import javafx.scene.image.Image;
import javafx.scene.image.ImageView;
import javafx.scene.layout.Pane;

import java.io.InputStream;
import java.nio.file.Files;
import java.nio.file.Path;

/**
 * Primary home screen matching HomeForm (title, optional backdrop, Start, Settings, Credits, GitHub).
 */
public class HomeView extends Pane {
    private static final String GITHUB_URL = "https://github.com/Airless-KV/PolySnake";

    public HomeView(MainApp app) {
        setPrefSize(1280, 720);
        getStyleClass().add("root-pane");

        Path bgPath = LauncherPaths.findBackgroundImage();
        if (bgPath != null) {
            try (InputStream in = Files.newInputStream(bgPath)) {
                ImageView bgView = new ImageView(new Image(in));
                bgView.setFitWidth(1280);
                bgView.setFitHeight(720);
                bgView.setPreserveRatio(false);
                getChildren().add(bgView);
            } catch (Exception ignored) {
            }
        }

        Label lblTitle = new Label("POLYSNAKE");
        lblTitle.setLayoutX(0);
        lblTitle.setLayoutY(60);
        lblTitle.setPrefSize(1280, 70);
        lblTitle.setAlignment(Pos.CENTER);
        lblTitle.setStyle(UiHelper.fontStyle(30, true) + "-fx-text-fill: #ffffff;");

        Label lblSubtitle = new Label("A Geometric Snake Experience");
        lblSubtitle.setLayoutX(0);
        lblSubtitle.setLayoutY(135);
        lblSubtitle.setPrefSize(1280, 26);
        lblSubtitle.setAlignment(Pos.CENTER);
        lblSubtitle.setStyle(UiHelper.fontStyle(10, false, true) + "-fx-text-fill: #c8c8c8;");

        Label lblVersion = new Label("v1.0.0-BETA");
        lblVersion.setLayoutX(1165);
        lblVersion.setLayoutY(692);
        lblVersion.setStyle(UiHelper.fontStyle(8, false) + "-fx-text-fill: #787878;");

        Button btnClose = new Button("✖");
        btnClose.getStyleClass().add("secondary-button");
        btnClose.setLayoutX(1234);
        btnClose.setLayoutY(12);
        btnClose.setPrefSize(34, 30);
        btnClose.setStyle(UiHelper.fontStyle(10, false));
        btnClose.setOnAction(e -> app.closeApp());

        Button btnStartGame = new Button("▶   START GAME");
        btnStartGame.getStyleClass().add("primary-button");
        btnStartGame.setLayoutX(490);
        btnStartGame.setLayoutY(560);
        btnStartGame.setPrefSize(300, 60);
        btnStartGame.setStyle(UiHelper.fontStyle(14, true));
        btnStartGame.setOnAction(e -> app.showPlayView());

        Button btnSettings = new Button("⚙  Settings");
        btnSettings.getStyleClass().add("secondary-button");
        btnSettings.setLayoutX(20);
        btnSettings.setLayoutY(670);
        btnSettings.setPrefSize(120, 34);
        btnSettings.setStyle(UiHelper.fontStyle(8.5, false));
        btnSettings.setOnAction(e -> app.showSettingsView());

        Button btnCredits = new Button("★  Credits");
        btnCredits.getStyleClass().add("secondary-button");
        btnCredits.setLayoutX(522);
        btnCredits.setLayoutY(670);
        btnCredits.setPrefSize(115, 34);
        btnCredits.setStyle(UiHelper.fontStyle(8.5, false));
        btnCredits.setOnAction(e -> UiHelper.showDialog(
                app,
                "Credits",
                "PolySnake\n\nDeveloped by the BSCS-1B ITEC-103 Group-6\n\n" +
                "  Sebastian Kahrd Viriña\n  Asher Kalaw\n  Jona Lugod\n  John Eymard Ricafort\n\n" +
                "Thanks for playing!"
        ));

        Button btnGitHub = new Button("⌂  GitHub");
        btnGitHub.getStyleClass().add("secondary-button");
        btnGitHub.setLayoutX(650);
        btnGitHub.setLayoutY(670);
        btnGitHub.setPrefSize(115, 34);
        btnGitHub.setStyle(UiHelper.fontStyle(8.5, false));
        btnGitHub.setOnAction(e -> UiHelper.openUrl(app, GITHUB_URL));

        getChildren().addAll(
                lblTitle, lblSubtitle, lblVersion, btnClose,
                btnStartGame, btnSettings, btnCredits, btnGitHub
        );
        UiHelper.enableWindowDrag(this, app.getStage());
    }
}
