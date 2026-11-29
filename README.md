<p align="center">
  <img src="docs/media/hero-banner.png" alt="PolySnake Banner" width="100%">
</p>

<h1 align="center">PolySnake</h1>

<p align="center">
  <em>"Snake... but in 360 degrees. Defy gravity, crawl across spherical planets, and test your spatial awareness on the surfaces of 3D polyhedrons."</em>
</p>

<p align="center">
  <a href="https://unity.com/"><img src="https://img.shields.io/badge/Unity-6%20(6000.4.3f1)-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Unity 6"></a>
  <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/WinForms-.NET%209.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 9.0 WinForms"></a>
  <a href="https://openjfx.io/"><img src="https://img.shields.io/badge/Java-21%20JavaFX-ED8B00?style=for-the-badge&logo=openjdk&logoColor=white" alt="Java 21 JavaFX"></a>
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img src="https://img.shields.io/badge/Languages-C%23%20%26%20Java-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C# & Java"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge" alt="License: MIT"></a>
</p>

| Genre | Engine | Companion App | Platform | Mode | License |
| --- | --- | --- | --- | --- | --- |
| 3D Arcade · Spatial Snake | Unity 6 (`6000.4.3f1+`) | `.NET 9.0` WinForms (Windows) · `Java 21 + JavaFX` (Linux / Cross-Platform) | Windows (D3D12) · Linux (OpenGL / Vulkan) | Single-Player | [MIT](LICENSE) |

---

<p align="center">
  <img src="docs/media/trailer.gif" alt="PolySnake Gameplay Trailer" width="85%">
</p>

<details>
<summary>More screenshots &amp; gameplay</summary>

<p>
  <img src="docs/media/feature-sphere.gif" width="49%" alt="Sphere Map Gameplay">
  <img src="docs/media/feature-cube-capsule.gif" width="49%" alt="Cube and Capsule Edge Transitions Gameplay">
</p>
<p>
  <img src="docs/media/screenshot-sphere-day.png" width="49%" alt="Sphere Map - Day Gameplay">
  <img src="docs/media/screenshot-cube-day.png" width="49%" alt="Cube Map - Day Gameplay">
</p>
<p>
  <img src="docs/media/screenshot-night.png" width="49%" alt="Cube Map - Night Lighting and Shader Showcase">
  <img src="docs/media/screenshot-capsule-night.png" width="49%" alt="Capsule Map - Night Gameplay">
</p>
<p>
  <img src="docs/media/screenshot-test-scene.png" width="49%" alt="TM1_MainTestScene - Sandbox Geometry Arena">
  <img src="docs/media/screenshot-launcher-home.png" width="49%" alt="PolySnake Companion Launcher - Home Screen">
</p>
<p>
  <img src="docs/media/feature-launcher.png" width="49%" alt="PolySnake Companion Launcher - Match Configuration">
  <img src="PolySnake_Launcher/Assets/TM1.png" width="49%" alt="TM1_MainTestScene Map Preview">
</p>
<p>
  <img src="PolySnake_Launcher/Assets/DaySphere.png" width="49%" alt="Sphere (Day) Map Preview">
  <img src="PolySnake_Launcher/Assets/NightSphere.png" width="49%" alt="Sphere (Night) Map Preview">
</p>
<p>
  <img src="PolySnake_Launcher/Assets/DayCube.png" width="49%" alt="Cube (Day) Map Preview">
  <img src="PolySnake_Launcher/Assets/NightCube.png" width="49%" alt="Cube (Night) Map Preview">
</p>
<p>
  <img src="PolySnake_Launcher/Assets/DayCapsule.png" width="49%" alt="Capsule (Day) Map Preview">
  <img src="PolySnake_Launcher/Assets/NightCapsule.png" width="49%" alt="Capsule (Night) Map Preview">
</p>

</details>

---

## 🎮 About This Game

Take the addictive gameplay of the classic arcade hit, throw out the 2D flat grid, and wrap it around massive 3D surfaces. In **PolySnake**, gravity is relative and the world is your playground—whether you are slithering across the curvature of a planetary sphere or rounding the sharp 90° edges of a cube or capsule, every turn matters.

Configure your map geometry, atmosphere preset, speed, and win condition inside the borderless companion launcher before dropping onto the surface. Follow the directional apple compass, grow your tail without colliding with yourself or arena hazards, and track your post-match results automatically.

---

## 🌟 Key Gameplay Systems & Features

### 1. 3D Surface Navigation & Projected Physics

<p align="center">
  <img src="docs/media/feature-sphere.gif" alt="Sphere Surface Gravity and Apple Tracking" width="75%">
</p>

- **Relative Surface Gravity**: Raycast and surface-normal alignment (`MainSurfaceGravityHandler`) continuously anchor the snake perpendicular to curved and flat faces while maintaining smooth forward velocity (`MainPlayerInputHandler`).
- **Apple Compass & Cinemachine Camera**: An overhead directional needle (`MainAPPLCompassHandler`) points toward the next apple around 3D curvature while **Cinemachine** keeps the horizon readable across continuous flips.

### 2. Multi-Geometry Arenas & Day/Night Presets

<p align="center">
  <img src="docs/media/feature-cube-capsule.gif" alt="Cube and Capsule 90-Degree Edge Transitions" width="75%">
</p>

- **Four Selectable Maps**: Play on **Sphere**, **Cube**, **Capsule**, or **TM1_MainTestScene**, each configurable with dynamic map scaling (`5`–`50`) and **Day** or **Night** skybox/lighting presets.
- **URP Cel-Shaded Visuals**: Built on **Universal Render Pipeline (`17.4.0`)** with custom shader graphs (`Cellshading.shadergraph`) for crisp geometric contrast across faces and edges.

### 3. Game Modes, Difficulty & Companion Launchers

<p align="center">
  <img src="docs/media/feature-launcher.png" alt="PolySnake Companion Launcher Configuration" width="75%">
</p>

- **Three Game Modes**: **Survival** (endless endurance), **Time Trial** (score as much as possible before the countdown expires), and **Goal Size** (reach the target snake length to win).
- **Difficulty & Speed Presets**: Pick **Easy** (speed `5`), **Normal** (speed `10`), **Hard** (speed `20`), or **Custom** speed (`5`–`50`) and map size sliders.
- **Windows & Linux Launchers**: Borderless dark companion apps (`PolySnake_Launcher/` in `.NET 9.0` WinForms; `PolySnake_Launcher_Java/` in `Java 21 + JavaFX 21`) write `SnakeGameSettings.json` (to `My Documents` on Windows, or `~/.config/PolySnake` / `POLYSNAKE_DATA_DIR` on Linux), launch the Unity build, and read `SnakeGameResults.json` for post-match reports.

### 4. In-Game Pause Settings & Adaptive Audio

- **Live Pause & Video Menu (`Esc`)**: Adjust screen resolution (`1024x768` up to `2560x1440`), frame rate cap (`30`, `60`, `120`, `144`, `Unlimited`), fullscreen mode, and Master / Music / SFX volume sliders mid-run via `MainInGameSettings` (persisted to `SnakeSystemSettings.json`).
- **Difficulty-Reactive Soundtrack**: `MainSoundManager` automatically selects background music tracks matching your chosen difficulty preset.

---

## 🎯 Controls

| Input | Action |
| --- | --- |
| `A` / `D` | Turn left / right (progressive turn-rate acceleration while held) |
| `Esc` *(in-game)* | Toggle in-game Pause & System Settings overlay |
| `Esc` *(in launcher)* | Close companion launcher forms / windows |

---

## ⚙️ System Configuration & Build Specs

| | Windows | Linux |
| --- | --- | --- |
| **Game Runtime** | Windows (x64, Direct3D 12) | Linux (x64, OpenGL / Vulkan) |
| **Unity Editor (Building)** | `Unity 6 (6000.4.3f1+)` | `Unity 6 (6000.4.3f1+)` with Linux Build Support |
| **Launcher Runtime / SDK** | `.NET 9.0` Desktop Runtime / SDK (`net9.0-windows`) | **JDK 21** (Maven Wrapper fetches Maven & JavaFX `21.0.5` automatically) |
| **Physics & Rendering** | PhysX + URP `17.4` (`Cellshading.shadergraph` & Cinemachine `3.1.6`) | PhysX + URP `17.4` (`Cellshading.shadergraph` & Cinemachine `3.1.6`) |
| **IDE** | Visual Studio 2022 / JetBrains Rider | IntelliJ IDEA / Eclipse / VS Code |

---

## 📋 Getting Started (Build & Run from Source)

> [!IMPORTANT]
> This repository uses **Git LFS (Large File Storage)** to manage pre-compiled game binaries and Unity resources.
> Before cloning or running the builds, ensure Git LFS is installed:
> ```bash
> git lfs install
> git lfs pull
> ```

### Prerequisites

- **Unity 6 (`6000.4.3f1+`)** (with **Linux Build Support** if building on Linux)
- **.NET 9.0 SDK** (`net9.0-windows`) for the Windows Forms companion launcher
- **JDK 21** for the Linux / cross-platform JavaFX 21 launcher
- **Git LFS**

### Running Locally

#### Windows (Players)

1. Download the pre-packaged ZIP from **GitHub Releases** (`presentation-stable`), or clone with **Git LFS**:
   ```bash
   git clone https://github.com/Airless-KV/PolySnake.git
   cd PolySnake
   git lfs pull
   ```
2. Run `PolySnake_Launcher.exe` (in the Release ZIP) or open `PolySnake_Launcher/PolySnake_Launcher.sln` in Visual Studio and press **Start**.

#### Linux (Players & Developers)

1. Clone the repository with **Git LFS** (`git lfs install && git lfs pull`).
2. Build the Linux Standalone Unity player (`PolySnake_Game/PolySnake_Build_Linux/PolySnake.x86_64`) via Unity Hub or batchmode:
   ```bash
   /path/to/Unity -batchmode -quit -nographics \
     -projectPath "$PWD/PolySnake_Game" \
     -buildTarget Linux64 \
     -buildLinux64Player "$PWD/PolySnake_Game/PolySnake_Build_Linux/PolySnake.x86_64"
   ```
3. Launch the JavaFX companion app:
   ```bash
   ./launch-linux.sh
   ```
   *(You can also open `PolySnake_Launcher_Java/pom.xml` directly in IntelliJ IDEA / Eclipse / VS Code and run `LauncherBootstrap` or `./mvnw javafx:run`.)*

#### Opening the Project for Development

- **Windows Launcher**: Open `PolySnake_Launcher/PolySnake_Launcher.sln` in Visual Studio / Rider to build or debug the WinForms dashboard.
- **Linux / JavaFX Launcher**: Open `PolySnake_Launcher_Java/` as a Maven project in IntelliJ / Eclipse / VS Code (or run `./mvnw javafx:run`).
- **Game Codebase**: Open `PolySnake_Game/` in **Unity Hub** (`Unity 6`) to edit scenes, shaders, and surface-gravity controllers (active scripts live under `PolySnake_Game/Assets/BETA Version 1.X.X/`).

---

## 🛠️ Project Structure

```text
PolySnake/
├── LICENSE                         # MIT License
├── README.md                       # Project & Steam-style showcase page
├── launch-linux.sh                 # Launches PolySnake_Launcher_Java on Linux
├── docs/media/                     # README banner, trailer GIF, gameplay & launcher screenshots
├── PolySnake_Game/
│   ├── Assets/
│   │   ├── ALPHA Version 1.X.X..4.X.X/
│   │   ├── BETA Version 1.X.X/     # Active game mode, apple, gravity, HUD & settings controllers
│   │   ├── Custom Shader/          # Cellshading.shadergraph (URP Shader Graph)
│   │   ├── Scenes/                 # Sphere, Cube, Capsule, TM1_MainTestScene & TM2_FlatTestScene
│   │   └── Resources/              # Skyboxes (Day/Night), music & SFX
│   ├── PolySnake_Build/            # Pre-compiled Windows build (PolySnake.exe, D3D12)
│   └── ProjectSettings/            # Unity 6000.4.3f1 configuration
├── PolySnake_Launcher/
│   ├── PolySnake_Launcher.sln      # .NET solution file
│   ├── PolySnake_Launcher.csproj   # net9.0-windows WinExe
│   ├── HomeForm.cs / Form1.cs / SettingsForm.cs
│   └── Assets/                     # Map preview thumbnails & custom font
└── PolySnake_Launcher_Java/
    ├── pom.xml                     # Java 21 + JavaFX 21.0.5 Maven project
    ├── mvnw / .mvn/                # Maven Wrapper (no global Maven install needed)
    └── src/main/java/com/polysnake/launcher/
```

---

## 👥 Contributors

- **Sebastian Kahrd D. Viriña (`air`)** — [@Airless-KV](https://github.com/Airless-KV)
- **Asher Matthew Kalaw (`Mattt`)** — [@AsherKalaw](https://github.com/AsherKalaw)
- **John Eymard A. Ricafort (`codewell`)** — [@codewell](https://github.com/codewell)

---

## 🎓 Academic Background & Documentation

**PolySnake** was developed as the final project for **ITEC 103 – Intermediate Programming** (**2nd Semester AY 2025–2026**) at **Laguna State Polytechnic University (LSPU) — College of Computer Studies (BS Computer Science - 1B, Group 6)**. It was created to demonstrate **C# fundamentals** and **Windows Forms (WinForms)** development through a customizable 3D adaptation of the classic Snake game.

### Group Members (Proponents)

- **Asher Matthew Kalaw**
- **Jona K. Lugod**
- **John Eymard A. Ricafort**
- **Sebastian Kahrd D. Viriña**

### Documentation

<p>
  <a href="https://drive.google.com/file/d/14lkcuTfoSit1SazR8xUHmLRA_24lYzLV/view?usp=drivesdk"><img src="https://img.shields.io/badge/ITEC%20103%20Documentation-4285F4?style=for-the-badge&logo=googledocs&logoColor=white" alt="ITEC 103 Documentation"></a>
</p>

---

## 📄 License

Licensed under the [MIT License](LICENSE).
