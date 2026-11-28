<p align="center">
  <!-- [STEAM MEDIA SLOT] Uncomment once docs/media/hero-banner.png is added:
  <img src="docs/media/hero-banner.png" alt="PolySnake Banner" width="100%">
  -->
</p>

<h1 align="center">🐍 PolySnake</h1>

<p align="center">
  <em>"Snake... but in 360 degrees. Defy gravity, crawl across spherical planets, and test your spatial awareness on the surfaces of 3D polyhedrons."</em>
</p>

<p align="center">
  <a href="https://unity.com/"><img src="https://img.shields.io/badge/Unity-6%20(6000.4.3f1)-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Unity 6"></a>
  <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/.NET-9.0%20WinForms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 9.0 WinForms"></a>
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge" alt="License: MIT"></a>
  <a href="https://docs.google.com/document/d/1y-mfovxqRBi0r5s6ByUMUVMehmCA9uta/edit?usp=sharing"><img src="https://img.shields.io/badge/View_Documentation-4285F4?style=for-the-badge&logo=googledocs&logoColor=white" alt="View Documentation"></a>
</p>

| Genre | Game Engine | Companion App | Platform | Mode | License |
| --- | --- | --- | --- | --- | --- |
| 3D Arcade · Spatial Snake | Unity 6 (`6000.4.3f1`) | `.NET 9.0` Windows Forms | Windows (D3D12) | Single-Player | [MIT](LICENSE) |

---

<!-- [STEAM MEDIA SLOT] Main Gameplay Trailer GIF — uncomment once docs/media/trailer.gif is added:
<p align="center">
  <img src="docs/media/trailer.gif" alt="PolySnake 360-Degree Gameplay Trailer" width="85%">
</p>
-->

<!-- [STEAM MEDIA SLOT] Screenshot Gallery — uncomment as you add images to docs/media/:
## Screenshots

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/media/screenshot-sphere.png" alt="Sphere Map Gameplay" width="100%"><br>
      <sub><b>Sphere Planet Mode</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/media/screenshot-cube.png" alt="Cube Map Gameplay" width="100%"><br>
      <sub><b>Cube Surface Navigation</b></sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/media/screenshot-night.png" alt="Night Lighting Mode" width="100%"><br>
      <sub><b>Night Mode &amp; Custom Shaders</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/media/feature-launcher.png" alt="WinForms Companion Launcher" width="100%"><br>
      <sub><b>.NET 9 Companion Launcher</b></sub>
    </td>
  </tr>
</table>
-->

---

## 🎮 About This Game

Take the addictive gameplay of the classic arcade hit, throw out the 2D flat grid, and wrap it around massive 3D surfaces. In **PolySnake**, gravity is relative and the world is your playground—whether you are slithering across the curvature of a planetary sphere or rounding the sharp edges of a cube or capsule, every turn matters.

---

## 🌟 Key Gameplay Systems & Features

### 1. 3D Surface Navigation & Projected Physics

<!-- [STEAM MEDIA SLOT] Uncomment once docs/media/feature-sphere.gif is added:
<p align="center">
  <img src="docs/media/feature-sphere.gif" alt="3D Surface Gravity Alignment" width="75%">
</p>
-->

- **Four Selectable Maps**: Play on **Sphere**, **Cube**, **Capsule**, or **TM1_MainTestScene**, each selectable in **Day** or **Night** skybox/lighting presets.
- **Relative Gravity & Intelligent Camera**: Smoothly transition across curved surfaces and 90° edges using custom surface-alignment math, HLSL/ShaderLab shaders, and Cinemachine camera tracking.

### 2. Game Modes & Difficulty Presets

<!-- [STEAM MEDIA SLOT] Uncomment once docs/media/feature-modes.gif is added:
<p align="center">
  <img src="docs/media/feature-modes.gif" alt="Game Modes and Apples" width="75%">
</p>
-->

- **Survival (Endurance)**: Classic gameplay—grow as long as possible without colliding.
- **Time Trial**: Race against a configurable countdown timer to collect apples and maximize your score.
- **Goal Size**: Reach a specific snake length target to win.
- **Difficulty Presets**: Pick **Easy** (speed `5`), **Normal** (speed `10`), **Hard** (speed `20`), or **Custom** speed and map size sliders.

### 3. WinForms Companion Launcher

<!-- [STEAM MEDIA SLOT] Uncomment once docs/media/feature-launcher.png is added:
<p align="center">
  <img src="docs/media/feature-launcher.png" alt="PolySnake Companion Launcher UI" width="75%">
</p>
-->

- **Borderless Dark Dashboard**: Configure map type, day/night atmosphere, game mode, difficulty, and audio/system settings before launching.
- **JSON Configuration & Score Reporting**: Writes your configuration to `SnakeGameSettings.json` in `My Documents`, launches the Unity executable, and watches for `SnakeGameResults.json` to display post-match score reports.

---

## 🎯 Controls

| Input | Action |
| --- | --- |
| `A` / `D` | Turn left / right (progressive turn-rate acceleration while held) |
| `Esc` | Close companion launcher forms |

---

## 🛠️ Repository Architecture

1. **`PolySnake_Game/`**: Core **Unity 6 (`6000.4.3f1`)** project containing 3D gameplay, custom shaders (`ShaderLab` / `HLSL`), surface-gravity controllers (`Assets/BETA Version 1.X.X/`), and a pre-compiled Windows build (`PolySnake_Game/PolySnake_Build/PolySnake.exe`).
2. **`PolySnake_Launcher/`**: **.NET 9.0 (`net9.0-windows`)** Windows Forms companion app (`HomeForm`, `Form1`, `SettingsForm`) that manages settings serialization (`SystemSettings.cs`) and launches the game executable.

```text
PolySnake/
├── LICENSE                         # MIT License
├── README.md                       # Project & Steam-style showcase page
├── docs/media/                     # README banners, GIFs & screenshots
├── PolySnake_Game/
│   ├── Assets/
│   │   ├── ALPHA Version 1.X.X..4.X.X/
│   │   ├── BETA Version 1.X.X/     # Active game mode, apple, collision & input controllers
│   │   ├── Custom Shader/          # ShaderLab & HLSL shaders
│   │   ├── Scenes/ & Resources/    # Maps, skyboxes (Day/Night), music & SFX
│   ├── PolySnake_Build/            # Pre-compiled Windows build (PolySnake.exe, D3D12)
│   └── ProjectSettings/            # Unity 6000.4.3f1 configuration
└── PolySnake_Launcher/
    ├── PolySnake_Launcher.sln
    ├── PolySnake_Launcher.csproj   # net9.0-windows WinExe
    ├── HomeForm.cs / Form1.cs / SettingsForm.cs
    └── Assets/                     # Map thumbnails & custom font
```

---

## 📋 Prerequisites, System Specs & Getting Started

> [!IMPORTANT]
> This repository uses **Git LFS (Large File Storage)** to manage pre-compiled game binaries and Unity resources.
> Before cloning or running the builds, ensure Git LFS is installed:
> ```bash
> git lfs install
> git lfs pull
> ```

| | Running Pre-Compiled Build (Players) | Editing / Building from Source (Developers) |
| --- | --- | --- |
| **OS** | Windows (x64, Direct3D 12) | Windows (for WinForms Launcher) + Unity Hub |
| **Unity Editor** | Not required | `Unity 6 (6000.4.3f1)` |
| **.NET SDK** | `.NET 9.0` Desktop Runtime *(if running `PolySnake_Launcher`)* | `.NET 9.0` SDK (`net9.0-windows`) |
| **IDE** | — | Visual Studio 2022 or JetBrains Rider |

### For Players (Running the Pre-Compiled Build)

1. Clone the repository with **Git LFS** enabled (`git lfs install && git lfs pull`).
2. Run `PolySnake_Game/PolySnake_Build/PolySnake.exe` directly, **or** launch via `PolySnake_Launcher`:
   - Open `PolySnake_Launcher/PolySnake_Launcher.sln` in Visual Studio and build/run.
   - *Note:* `PolySnake_Launcher/Form1.cs` currently looks for the game binary at `C:\Users\Kahrd\PolySnake\PolySnake_Game\PolySnake_Build\PolySnake.exe`. If your clone is in a different location, update `gamePath` in `Form1.cs` before building the launcher.

### For Developers (Opening the Project)

- **Launcher**: Open `PolySnake_Launcher/PolySnake_Launcher.sln` in Visual Studio / Rider to build or debug the WinForms dashboard.
- **Game Codebase**: Open `PolySnake_Game/` in **Unity Hub** (`Unity 6000.4.3f1`) to edit scenes, shaders, and surface-gravity controllers (active scripts live under `PolySnake_Game/Assets/BETA Version 1.X.X/`).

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
