package com.polysnake.launcher;

import javafx.application.Application;
import javafx.application.Platform;
import javafx.scene.Node;
import javafx.scene.Parent;
import javafx.scene.Scene;
import javafx.scene.input.KeyCode;
import javafx.scene.layout.Pane;
import javafx.scene.layout.StackPane;
import javafx.stage.Stage;
import javafx.stage.StageStyle;

/**
 * JavaFX entry application coordinating Home, Play, Settings views, and in-scene overlays.
 */
public class MainApp extends Application {
    private Stage stage;
    private Scene scene;
    private final StackPane contentHost = new StackPane();
    private final Pane dropdownLayer = new Pane();
    private final StackPane modalLayer = new StackPane();
    private UiHelper.DarkSelect openDropdownOwner;
    private Runnable modalCancelAction;
    private PlayView activePlayView;
    private boolean onHomeScreen = true;
    private Models.GameSettings gameSettingsDraft;

    @Override
    public void start(Stage primaryStage) {
        this.stage = primaryStage;
        UiHelper.loadCustomFont();
        this.gameSettingsDraft = Models.GameSettings.load();

        primaryStage.initStyle(StageStyle.UNDECORATED);
        primaryStage.setTitle("PolySnake Launcher");
        primaryStage.setResizable(false);

        dropdownLayer.setPrefSize(1280, 720);
        dropdownLayer.setVisible(false);
        dropdownLayer.setManaged(false);

        modalLayer.setPrefSize(1280, 720);
        modalLayer.setVisible(false);
        modalLayer.setManaged(false);

        StackPane rootStack = new StackPane(contentHost, dropdownLayer, modalLayer);
        rootStack.setPrefSize(1280, 720);
        rootStack.getStyleClass().add("root-pane");

        scene = new Scene(rootStack, 1280, 720);
        if (MainApp.class.getResource("/styles.css") != null) {
            scene.getStylesheets().add(MainApp.class.getResource("/styles.css").toExternalForm());
        }

        scene.setOnKeyPressed(e -> {
            if (e.getCode() == KeyCode.ESCAPE) {
                if (modalLayer.isVisible()) {
                    Runnable cancel = modalCancelAction;
                    closeModalOverlay();
                    if (cancel != null) cancel.run();
                    e.consume();
                    return;
                }
                if (dropdownLayer.isVisible()) {
                    closeDropdownOverlay();
                    e.consume();
                    return;
                }
                if (onHomeScreen) {
                    closeApp();
                } else {
                    showHomeView();
                }
            }
        });

        showHomeView();
        primaryStage.setScene(scene);
        primaryStage.centerOnScreen();
        primaryStage.show();
    }

    public Stage getStage() {
        return stage;
    }

    public Models.GameSettings getGameSettingsDraft() {
        if (gameSettingsDraft == null) {
            gameSettingsDraft = Models.GameSettings.load();
        }
        return gameSettingsDraft;
    }

    public void setGameSettingsDraft(Models.GameSettings draft) {
        this.gameSettingsDraft = draft;
    }

    public void showHomeView() {
        closeOverlays();
        stopActiveWatchers();
        onHomeScreen = true;
        setContent(new HomeView(this));
    }

    public void showPlayView() {
        closeOverlays();
        stopActiveWatchers();
        onHomeScreen = false;
        activePlayView = new PlayView(this);
        setContent(activePlayView);
    }

    public void showSettingsView() {
        closeOverlays();
        stopActiveWatchers();
        onHomeScreen = false;
        setContent(new SettingsView(this));
    }

    public void closeApp() {
        closeOverlays();
        stopActiveWatchers();
        Platform.exit();
    }

    public boolean isDropdownOpenFor(UiHelper.DarkSelect owner) {
        return dropdownLayer.isVisible() && openDropdownOwner == owner;
    }

    public void showDropdownOverlay(UiHelper.DarkSelect owner, Node menuNode) {
        closeDropdownOverlay();
        Pane clickCatcher = new Pane();
        clickCatcher.setPrefSize(1280, 720);
        clickCatcher.setStyle("-fx-background-color: transparent;");
        clickCatcher.setOnMousePressed(e -> closeDropdownOverlay());

        dropdownLayer.getChildren().setAll(clickCatcher, menuNode);
        dropdownLayer.setManaged(true);
        dropdownLayer.setVisible(true);
        openDropdownOwner = owner;
    }

    public void closeDropdownOverlay() {
        dropdownLayer.getChildren().clear();
        dropdownLayer.setVisible(false);
        dropdownLayer.setManaged(false);
        openDropdownOwner = null;
    }

    public void showModalOverlay(Node modalRoot, Node initialFocus, Runnable onCancel) {
        closeDropdownOverlay();
        modalCancelAction = onCancel;
        modalLayer.getChildren().setAll(modalRoot);
        modalLayer.setManaged(true);
        modalLayer.setVisible(true);
        if (initialFocus != null) {
            Platform.runLater(initialFocus::requestFocus);
        }
    }

    public void closeModalOverlay() {
        modalLayer.getChildren().clear();
        modalLayer.setVisible(false);
        modalLayer.setManaged(false);
        modalCancelAction = null;
    }

    private void closeOverlays() {
        closeDropdownOverlay();
        closeModalOverlay();
    }

    private void stopActiveWatchers() {
        if (activePlayView != null) {
            activePlayView.saveDraftToMemory();
            activePlayView.stopWatcher();
            activePlayView = null;
        }
    }

    private void setContent(Parent view) {
        contentHost.getChildren().setAll(view);
    }
}
