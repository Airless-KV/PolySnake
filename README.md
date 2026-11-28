# 🐍 PolySnake

> *"Snake... but in 360 degrees. Defy gravity, crawl across spherical planets, and test your spatial awareness on the surfaces of 3D polyhedrons."*

[![Unity 6](https://img.shields.io/badge/Unity-6%20(6000.4.3f1)-000000?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com/)
[![.NET 9.0](https://img.shields.io/badge/.NET-9.0%20WinForms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)
[![View Documentation](https://img.shields.io/badge/View_Documentation-4285F4?style=for-the-badge&logo=googledocs&logoColor=white)](https://docs.google.com/document/d/1y-mfovxqRBi0r5s6ByUMUVMehmCA9uta/edit?usp=sharing)

---

## 🎮 About The Game

Take the addictive gameplay of the classic arcade hit, throw out the 2D flat grid, and wrap it around 3D surfaces. In **PolySnake**, gravity is relative and the world is your playground—whether you are slithering across a planetary sphere or rounding the edges of a cube or capsule, every turn matters.

### 🌟 Key Features

- **3D Surface Navigation**: Slither across **Sphere**, **Cube**, **Capsule**, and **TM1_MainTestScene** maps in **Day** or **Night** lighting, with surface-aligned gravity.
- **Dynamic Camera & Projected Physics**: Smoothly transition around curves and corners with custom surface alignment math and Cinemachine camera tracking.
- **Multiple Game Modes**:
  - **Survival**: Classic endurance gameplay—grow as large as you can without colliding.
  - **Time Trial**: Race against a configurable countdown timer to rack up points.
  - **Goal Size**: Reach a target snake length to win.
- **Difficulty Presets**: Choose **Easy**, **Normal**, **Hard**, or **Custom** speed and map size directly in the launcher.
- **WinForms Companion Launcher**: Borderless dark-themed launcher (`PolySnake_Launcher`) to pick maps, game modes, time of day, and audio/system settings (serialized via JSON in `My Documents`), and display post-game score reports (`SnakeGameResults.json`).

---

## 🎯 Controls

| Input | Action |
| --- | --- |
| `A` / `D` | Turn left / right (progressive turn-rate acceleration while held) |
| `Esc` | Close launcher forms |

---

## 🛠️ Repository Architecture

1. **`PolySnake_Game/`**: Core **Unity 6 (`6000.4.3f1`)** project containing 3D gameplay, custom shaders, surface-gravity controllers (`Assets/BETA Version 1.X.X/`), and a pre-compiled Windows build (`PolySnake_Game/PolySnake_Build/PolySnake.exe`).
2. **`PolySnake_Launcher/`**: **.NET 9.0 (`net9.0-windows`)** Windows Forms companion app that writes `SnakeGameSettings.json` to `My Documents`, launches the game executable, and reports final scores.

---

## 📋 Prerequisites & Requirements

> [!IMPORTANT]
> This repository uses **Git LFS (Large File Storage)** to manage pre-compiled binaries and Unity assets.
> Before cloning or running the builds, ensure Git LFS is installed:
> ```bash
> git lfs install
> git lfs pull
> ```

- **Unity Editor**: `Unity 6 (6000.4.3f1)` (for editing/building `PolySnake_Game`)
- **.NET SDK**: `.NET 9.0` (`net9.0-windows`, for building/running `PolySnake_Launcher` on Windows)
- **IDE**: Visual Studio 2022 or JetBrains Rider

---

## 🚀 Getting Started

### Running the Pre-Compiled Game

1. Clone the repository with **Git LFS** enabled.
2. Launch `PolySnake_Game/PolySnake_Build/PolySnake.exe` directly, **or** run `PolySnake_Launcher`:
   - Open `PolySnake_Launcher/PolySnake_Launcher.sln` in Visual Studio and build/run.
   - Note: `PolySnake_Launcher/Form1.cs` currently looks for the game binary at `C:\Users\Kahrd\PolySnake\PolySnake_Game\PolySnake_Build\PolySnake.exe`. Update `gamePath` in `Form1.cs` if your clone is located elsewhere.

### Opening the Unity Project

- Open `PolySnake_Game/` in **Unity Hub** using **Unity `6000.4.3f1`**.
- Core active gameplay scripts are located under `PolySnake_Game/Assets/BETA Version 1.X.X/`.

---

## 👥 Credits & Contributions

Developed by **BSCS-1B ITEC-103 Group-6**:

- **Sebastian Kahrd Viriña** — [@Airless-KV](https://github.com/Airless-KV)
- **Asher Kalaw**
- **Jona Lugod**
- **John Eymard Ricafort**

---

## 📄 License

Licensed under the [MIT License](LICENSE).
