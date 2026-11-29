package com.polysnake.launcher;

import javafx.geometry.Bounds;
import javafx.geometry.Insets;
import javafx.geometry.Pos;
import javafx.scene.Node;
import javafx.scene.control.Button;
import javafx.scene.control.ButtonBase;
import javafx.scene.control.ComboBoxBase;
import javafx.scene.control.Label;
import javafx.scene.control.ListView;
import javafx.scene.control.ScrollPane;
import javafx.scene.control.Slider;
import javafx.scene.control.TextInputControl;
import javafx.scene.input.KeyCode;
import javafx.scene.layout.HBox;
import javafx.scene.layout.Pane;
import javafx.scene.layout.Priority;
import javafx.scene.layout.Region;
import javafx.scene.layout.StackPane;
import javafx.scene.layout.VBox;
import javafx.scene.text.Font;
import javafx.stage.Stage;

import java.awt.Desktop;
import java.io.IOException;
import java.io.InputStream;
import java.net.URI;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.function.Consumer;

/**
 * Shared UI helpers: font loading, in-scene dropdowns/dialogs (Wayland/Hyprland-safe), and window drag.
 */
public final class UiHelper {
    private static String customFontFamily = "System";

    private UiHelper() {
    }

    public static void loadCustomFont() {
        Path fontPath = LauncherPaths.findAsset("Minecraft.ttf");
        if (fontPath == null) {
            return;
        }
        try (InputStream in = Files.newInputStream(fontPath)) {
            Font loaded = Font.loadFont(in, 14);
            if (loaded != null && loaded.getFamily() != null && !loaded.getFamily().isBlank()) {
                customFontFamily = loaded.getFamily();
            }
        } catch (IOException ignored) {
        }
    }

    public static String fontStyle(double ptSize, boolean bold, boolean italic) {
        StringBuilder sb = new StringBuilder();
        sb.append("-fx-font-family: \"")
          .append(customFontFamily)
          .append("\", \"DejaVu Sans\", \"Noto Sans Symbols 2\", sans-serif;");
        sb.append("-fx-font-size: ").append(ptSize).append("pt;");
        if (bold) {
            sb.append("-fx-font-weight: bold;");
        }
        if (italic) {
            sb.append("-fx-font-style: italic;");
        }
        return sb.toString();
    }

    public static String fontStyle(double ptSize, boolean bold) {
        return fontStyle(ptSize, bold, false);
    }

    public static void enableWindowDrag(Region region, Stage stage) {
        final double[] offset = new double[2];
        final boolean[] dragging = {false};

        region.setOnMousePressed(e -> {
            if (isInteractiveTarget(e.getTarget())) {
                dragging[0] = false;
                return;
            }
            dragging[0] = true;
            offset[0] = e.getSceneX();
            offset[1] = e.getSceneY();
        });
        region.setOnMouseDragged(e -> {
            if (!dragging[0]) return;
            stage.setX(e.getScreenX() - offset[0]);
            stage.setY(e.getScreenY() - offset[1]);
        });
        region.setOnMouseReleased(e -> dragging[0] = false);
    }

    private static boolean isInteractiveTarget(Object target) {
        if (!(target instanceof Node node)) {
            return false;
        }
        Node cur = node;
        while (cur != null) {
            if (cur instanceof ButtonBase ||
                cur instanceof Slider ||
                cur instanceof TextInputControl ||
                cur instanceof ComboBoxBase<?> ||
                cur instanceof ListView<?> ||
                cur instanceof ScrollPane ||
                cur instanceof DarkSelect) {
                return true;
            }
            cur = cur.getParent();
        }
        return false;
    }

    /**
     * In-scene dropdown selector that avoids OS PopupWindow focus/position bugs on Hyprland/Wayland.
     */
    public static final class DarkSelect extends StackPane {
        private final MainApp app;
        private final List<String> items = new ArrayList<>();
        private final Label valueLabel = new Label();
        private final Label arrowLabel = new Label("▼");
        private final Button button = new Button();
        private String selectedValue;
        private Runnable onChange;
        private double fontSizePt = 10;

        public DarkSelect(MainApp app, double width, double height, String... initialItems) {
            this.app = app;
            setPrefSize(width, height);
            setMinSize(width, height);
            setMaxSize(width, height);

            valueLabel.setStyle(fontStyle(fontSizePt, false) + "-fx-text-fill: #ffffff;");
            valueLabel.setMaxWidth(Double.MAX_VALUE);
            HBox.setHgrow(valueLabel, Priority.ALWAYS);

            arrowLabel.setStyle(fontStyle(8, false) + "-fx-text-fill: #c8c8c8;");

            HBox content = new HBox(6, valueLabel, arrowLabel);
            content.setAlignment(Pos.CENTER_LEFT);
            content.setMaxWidth(Double.MAX_VALUE);

            button.setGraphic(content);
            button.getStyleClass().add("dark-select-btn");
            button.setPrefSize(width, height);
            button.setMaxWidth(Double.MAX_VALUE);
            button.setAlignment(Pos.CENTER_LEFT);
            button.setOnAction(e -> toggleDropdown());

            getChildren().add(button);
            if (initialItems != null && initialItems.length > 0) {
                items.addAll(List.of(initialItems));
                setValue(items.get(0));
            }
        }

        public List<String> getItems() {
            return items;
        }

        public String getValue() {
            return selectedValue;
        }

        public void setValue(String value) {
            if (value == null || !items.contains(value)) {
                return;
            }
            boolean changed = !Objects.equals(selectedValue, value);
            selectedValue = value;
            valueLabel.setText(value);
            if (changed && onChange != null) {
                onChange.run();
            }
        }

        public void setValueSilently(String value) {
            if (value != null && items.contains(value)) {
                selectedValue = value;
                valueLabel.setText(value);
            }
        }

        public void selectIndex(int idx) {
            if (idx >= 0 && idx < items.size()) {
                setValue(items.get(idx));
            }
        }

        public void setOnAction(Runnable onChange) {
            this.onChange = onChange;
        }

        private void toggleDropdown() {
            if (app.isDropdownOpenFor(this)) {
                app.closeDropdownOverlay();
                return;
            }

            Bounds bounds = button.localToScene(button.getBoundsInLocal());
            double width = button.getWidth() > 0 ? button.getWidth() : getPrefWidth();
            double x = bounds.getMinX();
            double y = bounds.getMaxY() + 2;

            VBox listBox = new VBox(0);
            listBox.getStyleClass().add("dark-select-popup");
            listBox.setPrefWidth(width);
            listBox.setMinWidth(width);
            listBox.setMaxWidth(width);

            for (String item : items) {
                Button opt = new Button(item);
                opt.getStyleClass().add("dark-select-option");
                if (Objects.equals(item, selectedValue)) {
                    opt.getStyleClass().add("dark-select-option-selected");
                }
                opt.setPrefWidth(width - 2);
                opt.setMaxWidth(Double.MAX_VALUE);
                opt.setStyle(fontStyle(fontSizePt, false));
                opt.setOnAction(ev -> {
                    app.closeDropdownOverlay();
                    setValue(item);
                });
                listBox.getChildren().add(opt);
            }

            double estimatedH = items.size() * 30.0 + 4.0;
            if (y + estimatedH > 710) {
                y = Math.max(8, bounds.getMinY() - estimatedH - 2);
            }
            listBox.setLayoutX(x);
            listBox.setLayoutY(y);
            app.showDropdownOverlay(this, listBox);
        }
    }

    public static void showDialog(MainApp app, String title, String message) {
        showConfirmDialog(app, title, message, "OK", null, null);
    }

    public static void showConfirmDialog(
            MainApp app,
            String title,
            String message,
            String primaryText,
            String secondaryText,
            Consumer<Boolean> callback) {
        Pane backdrop = new Pane();
        backdrop.setPrefSize(1280, 720);
        backdrop.setStyle("-fx-background-color: rgba(12, 12, 16, 0.72);");

        Label titleLbl = new Label(title);
        titleLbl.setStyle(fontStyle(13, true) + "-fx-text-fill: #007acc;");

        Label msgLbl = new Label(message);
        msgLbl.setWrapText(true);
        msgLbl.setMaxWidth(450);
        msgLbl.setStyle(fontStyle(10.5, false) + "-fx-text-fill: #ffffff;");

        Button primaryBtn = new Button(primaryText);
        primaryBtn.getStyleClass().add("primary-button");
        primaryBtn.setPrefSize(140, 36);
        primaryBtn.setStyle(fontStyle(10, true));
        primaryBtn.setOnAction(e -> {
            app.closeModalOverlay();
            if (callback != null) callback.accept(true);
        });

        HBox buttons = new HBox(12);
        buttons.setAlignment(Pos.CENTER_RIGHT);

        if (secondaryText != null && !secondaryText.isBlank()) {
            Button secondaryBtn = new Button(secondaryText);
            secondaryBtn.getStyleClass().add("secondary-button");
            secondaryBtn.setPrefSize(120, 36);
            secondaryBtn.setStyle(fontStyle(10, false));
            secondaryBtn.setOnAction(e -> {
                app.closeModalOverlay();
                if (callback != null) callback.accept(false);
            });
            buttons.getChildren().addAll(primaryBtn, secondaryBtn);
        } else {
            buttons.getChildren().add(primaryBtn);
        }

        Region spacer = new Region();
        VBox.setVgrow(spacer, Priority.ALWAYS);

        VBox card = new VBox(16, titleLbl, msgLbl, spacer, buttons);
        card.setPadding(new Insets(22, 24, 20, 24));
        card.setPrefWidth(500);
        card.setMaxWidth(500);
        card.setMaxHeight(Region.USE_PREF_SIZE);
        card.setStyle("-fx-background-color: #2d2d30; -fx-border-color: #666666; -fx-border-width: 1.5px;");

        StackPane modalHost = new StackPane(backdrop, card);
        modalHost.setPrefSize(1280, 720);
        StackPane.setAlignment(card, Pos.CENTER);

        modalHost.setOnKeyPressed(e -> {
            if (e.getCode() == KeyCode.ESCAPE) {
                e.consume();
                app.closeModalOverlay();
                if (callback != null) callback.accept(false);
            } else if (e.getCode() == KeyCode.ENTER) {
                e.consume();
                app.closeModalOverlay();
                if (callback != null) callback.accept(true);
            }
        });

        app.showModalOverlay(modalHost, primaryBtn, () -> {
            if (callback != null) callback.accept(false);
        });
    }

    public static void openUrl(MainApp app, String url) {
        try {
            if (LauncherPaths.isLinux()) {
                new ProcessBuilder("xdg-open", url).start();
                return;
            }
            if (Desktop.isDesktopSupported() && Desktop.getDesktop().isSupported(Desktop.Action.BROWSE)) {
                Desktop.getDesktop().browse(URI.create(url));
                return;
            }
            showDialog(app, "GitHub", "Open this URL in your browser:\n\n" + url);
        } catch (IOException ex) {
            showDialog(app, "Error", "Failed to open URL:\n" + ex.getMessage());
        }
    }
}
