# Runner-3D 🎮 | Unity Endless Runner Game Template

**Runner-3D** is a complete **3D endless runner game template built with Unity**.  
It’s designed for developers who want to **build hyper-casual games** quickly—featuring swipe controls, dynamic terrain generation, and mobile-ready performance.  

This project can be used as a **starter kit** for Android, iOS, or PC endless runner games.

---

## 🔥 Key Features

- 🏃 **Player movement and jump controls** (WASD/arrows and mouse)
- 🌍 **Endless terrain generation** with obstacles & tiles  
- ⌨️ **Keyboard and mouse input** powered by a project-owned Input System asset
- 🎨 **Ready-to-use prefabs** for player, obstacles, UI, and ads  
- 📊 **Score tracking system** with Game Over screen  
- 💰 **AdsManager integration** for monetization (interstitial ads support)  
- ⚡ **Lightweight & modular** – easy to extend for any hyper-casual project  

---

## 🚀 Getting Started

### Requirements
- **Unity Version**: 2021.3 LTS or newer  
- **Platforms**: Android, iOS, PC  
- **Dependencies**: None  

### Installation
1. Clone this repository:
   ```bash
   git clone https://github.com/0xnazmul/Runner-3D.git
# Runner-3D 🎮 | Unity Endless Runner Game Template

**Runner-3D** is a complete **3D endless runner game template built with Unity**.  
It’s designed for developers who want to **build hyper-casual games** quickly—featuring swipe controls, dynamic terrain generation, and mobile-ready performance.  

---

## 🚀 Getting Started

1. Open the project in **Unity Hub**.  
2. Let Unity import all assets.  
3. Open the **SampleScene** under `Assets/Scenes`.  
4. Press ▶ **Play** in Unity Editor or build for mobile.  

---

## ⚡ Quick Usage

### Player Controls
- Move with **WASD** or the **arrow keys** (camera-relative).
- Jump with the **Space bar**.
- The project-owned Input Actions asset is `Assets/Input/RunnerPlayerActions.inputactions`.
- In `Level1`, the active `Player` uses `PlayerInputHandler` and the Game Creator Character movement/jump systems; the automatic patrol route is disabled. To use the handler on another Game Creator Character, add `PlayerInputHandler` and assign `RunnerPlayerActions` to its **Actions Asset** field.

### Score System
- Distance traveled = higher score  
- Score resets after game over  

### Gameplay Object Scripts

These scripts are in `Assets/Scripts` and use the Game Creator `Character.IsPlayer` flag, so the player does not need a `Player` tag.

1. Add `RunnerScore` to the same GameObject as the Game Creator `Character` marked as the player. Its `CurrentScore` resets when the scene reloads; use its `On Score Changed` event to update UI.
2. Add `CoinPickup` to each coin and enable **Is Trigger** on its collider. Set its point value in the Inspector. It awards points, then disables its renderers and colliders instead of destroying the coin. Add `RunnerScore` to the player first.
3. If using the existing `Coins.prefab`, disable its Game Creator destroy-on-pickup action when adding `CoinPickup`; otherwise that action will still destroy the collected coin.
4. Add `RunnerHazard` to an obstacle with a trigger collider. Entering it with the player restarts the active scene; that scene must be in Build Settings.

Collected coins restore their original renderer and collider states when their GameObject is re-enabled. If a track tile is moved while it remains active, call `ResetPickup()` on its coin components after moving it. This branch has no project-owned tile-recycling script to call that method automatically.

### Ads Integration
Configure your Ad IDs and show interstitial ads:  
```csharp
AdsManager.ShowInterstitial();

```
 
📂 Project Structure
```Runner-3D/
├── Assets/
│   ├── Scenes/
│   │   └── SampleScene.unity
│   ├── Scripts/
│   │   ├── PlayerController.cs
│   │   ├── ObstacleSpawner.cs
│   │   ├── GameManager.cs
│   │   └── UIManager.cs
│   ├── Prefabs/
│   │   ├── Player.prefab
│   │   ├── Obstacle.prefab
│   │   ├── UICanvas.prefab
│   │   └── AdsManager.prefab
│   └── Materials, Textures, Audio
├── Packages/
├── ProjectSettings/
└── README.md

```

🛠️ How It Works

PlayerController.cs → Handles player movement, swipe detection & collisions

ObstacleSpawner.cs → Spawns obstacles dynamically for infinite gameplay

GameManager.cs → Controls game state, scoring, and restart logic

UIManager.cs → Updates UI elements like score, game over screen

AdsManager.cs → Manages ad integration (monetization ready)

📈 Why Use Runner-3D?

⚡ Save development time with plug-and-play mechanics

📱 Build mobile-ready endless runner games with ease

🏆 Perfect for hyper-casual game prototypes or full releases

🔧 Highly customizable – add your own models, levels, or power-ups

🤝 Contributing

Want to improve Runner-3D?

Fork the repo

Add new features (e.g., power-ups, coins, skins)

Submit a Pull Request

Bug reports and feature requests are welcome in the Issues section.

📜 License

This project is released under the MIT License – free for personal and commercial use.

👨‍💻 Author

Developed by @0xnazmul
⭐ If you like this project, don’t forget to star the repo and share it!
