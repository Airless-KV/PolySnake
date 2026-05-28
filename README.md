# 🐍 PolySnake

---

### *"Snake... but in 360 degrees. Defy gravity, crawl across spherical planets, and test your spatial awareness on the surfaces of 3D polyhedrons."*

---
## 📄 Documentation
[![View Documentation](https://img.shields.io/badge/View_Documentation-4285F4?style=for-the-badge&logo=googledocs&logoColor=white)](https://docs.google.com/document/d/1y-mfovxqRBi0r5s6ByUMUVMehmCA9uta/edit?usp=sharing)

---
## 🎮 About The Game
Take the addictive gameplay of the classic arcade hit, throw out the 2D flat grid, and wrap it around massive 3D structures. In **PolySnake**, gravity is relative and the world is your playground. Whether you are slithering across the curvature of a planetary sphere or rounding the sharp corners of a monolithic cube, every move requires calculation.

### 🌟 Key Features
- **3D Surface Navigation**: Slither across spheres, cubes, capsules, and custom polyhedrons. Gravity adapts to the surface beneath you.
- **Dynamic Camera & Projected Physics**: Smoothly transition around corners and curves with an intelligent camera system and custom surface alignment mathematics.
- **Multiple Game Modes**:
  - **Survival (Endurance)**: Classic gameplay. Grow as large as you can without colliding.
  - **Time Trial**: Race against the clock to collect apples and secure points.
  - **Goal Size**: Reach a specific length target to win.
- **Custom Launcher**: A beautiful WinForms companion launcher to customize resolutions, difficulty presets, audio volumes, and view score results.

---

## 🛠️ Developer & Repository Info

This repository is organized into two primary components:
1. **`PolySnake_Game`**: The core Unity project containing the 3D gameplay, surface physics, and game-state management.
2. **`PolySnake_Launcher`**: A Windows Forms dashboard companion that manages settings configuration (serialized via JSON) and launches the game executable.

### 📋 Prerequisites & Requirements

> [!IMPORTANT]
> This repository uses **Git LFS (Large File Storage)** to manage pre-compiled game binaries and heavy Unity resources. 
> Before cloning or running the builds, ensure Git LFS is installed:
> ```bash
> git lfs install
> git lfs pull
> ```

- **Unity Editor**: 2022.3 LTS (or compatible version)
- **IDE**: Visual Studio 2022 / JetBrains Rider (for WinForms and C# scripting)
- **Framework**: .NET 6.0+ or .NET Framework 4.8 (for the Launcher application)

---

## 🚀 Getting Started

### For Players (Running the Pre-compiled Build)
1. Ensure you have cloned the project with **Git LFS** enabled.
2. Open `PolySnake_Launcher.exe` (found in the launcher's build directory).
3. Adjust your preferences (Resolution, Difficulty, Volume) in the settings panel.
4. Click **Launch Game** to start slithering!

### For Developers (Opening the Project)
- **Launcher**: Open `/PolySnake_Launcher/PolySnake_Launcher.sln` in Visual Studio to build or debug the companion launcher dashboard.
- **Game Codebase**: Open the `/PolySnake_Game/` directory in Unity Hub to edit scenes, shaders, and surface-gravity controllers.
  - Core game mechanics can be found under `Assets/BETA Version 1.X.X/`.

---

## 👥 Credits & Contributions
Developed by **BSCS-1B ITEC-103 Group-6**:
- **Sebastian Kahrd Viriña**
- **Asher Kalaw**
- **Jona Lugod**
- **John Eymard Ricafort**
