# Train Surfers (Subway-surf)

A 3D portrait endless-runner game built in **Unity 6 (`6000.6.4f1`)**, designed for mobile (Android / iOS) and playable on Windows.

## Documentation

- **Online (GitHub Pages)**: https://vibolsen.github.io/Subway-surf/Docs/
- **Local**: [Docs/index.html](Docs/index.html)

## Requirements

- **Unity Editor**: `6000.6.4f1` (configured in `ProjectSettings/ProjectVersion.txt`)
- **Packages**: `com.unity.ugui` (`2.6.0`) and built-in Unity modules (`Packages/manifest.json`)

## Getting Started

1. Open the project folder in **Unity Hub** using Unity **`6000.6.4f1`**.
2. Open `Assets/Sceen/mainlv.unity` (or `Assets/Sceen/sceen.unity` for the intro scene).
3. In the **Game** view, select a portrait phone aspect ratio (e.g., `1920x1080 Portrait` or `16:9 Portrait`).
4. Press **Play** to test.

## Controls

- **Mobile (Touch)**:
  - **Swipe Left / Right**: Change lanes
  - **Swipe Up**: Jump
  - **Swipe Down**: Roll / Slide
  - **Double Tap**: Activate hoverboard
- **Windows / Editor**:
  - **Keyboard**: `A` / `D` (left/right), `W` (jump), `S` (roll/slide)
  - **Mouse**: Click and drag to swipe, double-click for hoverboard

## Project Structure

- `Assets/Sceen/` — Game scenes (`sceen.unity` intro, `mainlv.unity` main game & UI)
- `Assets/Script/`
  - `player/` — Player movement, keyboard/touch input, IK, power-ups
  - `maps/` — Procedural track and train/obstacle spawning
  - `item/` — Coins, magnets, jetpacks, hoverboards
  - `Ui/` — `UImanager`, shop, pause, score/high-score, and loading UI
  - `camera/` — Follow camera & transitions
  - `Sound/` — Background music & SFX manager
  - `data/` — Local `PlayerPrefs` save data (`managerdata.cs`)
- `Assets/UI/` — UI sprites, icons, and backgrounds
- `Assets/Editor/PhoneScreenSetup.cs` — Editor tools for portrait phone `CanvasScaler` auto-resizing (`Tools > Apply Phone Auto-Resize Settings` and `Tools > Remove Online UI Buttons`)

## Notes

- **UI Scaling**: Screen-Space Canvases use `CanvasScaler` (`Scale With Screen Size`, `Expand`) to auto-resize across phone screen aspect ratios.
- **Offline Play**: AdMob, Facebook SDK, and internet-connection checks are stubbed/disabled for offline play.
