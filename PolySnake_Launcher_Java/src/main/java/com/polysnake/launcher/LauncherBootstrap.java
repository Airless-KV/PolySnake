package com.polysnake.launcher;

import javafx.application.Application;

/**
 * Non-Application bootstrap entrypoint for reliable JavaFX startup across IDEs and CLI runners.
 */
public final class LauncherBootstrap {
    private LauncherBootstrap() {
    }

    public static void main(String[] args) {
        Application.launch(MainApp.class, args);
    }
}
