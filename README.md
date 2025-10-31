# Flappy Bird Prototype | CSGD Mini-Degree Project #2

![Flappy Bird Screenshot](<Assets\Game Images\start screen 2.png>)

This repository contains a fully functional 2D Flappy Bird-style game prototype built using the Unity engine. Developed as the second project in the Ceylon School of Game Design (CSGD) Game Development Mini-Degree, it serves as a practical exercise to solidify fundamental game development concepts.

## ✨ Features Implemented

* **Tap-to-Fly Mechanics:** Classic physics-based bird movement using `Rigidbody2D` impulse forces.
* **Procedural Obstacle Generation:** Dynamic spawning of pipe obstacles with randomized gaps.
* **Scrolling Background:** Immersive background elements that continuously scroll, mimicking movement.
* **Scoring System:** Incrementing score when the bird successfully navigates through pipe gaps, using trigger colliders.
* **High Score Tracking:** Persistent high score storage using `PlayerPrefs`.
* **Game Over & Restart Flow:** Clear visual and audio feedback upon collision, with a restart option.
* **Dedicated Main Menu Scene:** A separate scene for the game's start menu, high score display, and navigation.
* **Interactive UI:** Responsive buttons and dynamic score display.
* **Audio Integration:** Sound effects for flapping, collision, button clicks, and background/game over music.
* **Cross-Platform Ready:** Configured for WebGL and Android builds (with minor input adjustments for touch).

## 🚀 Learning Outcomes

Through the development of this prototype, the following core game development skills were reinforced:

* **Unity Editor Workflow:** Scene setup, GameObject manipulation, component usage.
* **Physics-based Movement:** Understanding `Rigidbody2D` for gravity, velocity, and force application.
* **Input Handling:** Detecting tap, click, and key presses for player interaction.
* **Prefab Management:** Efficiently creating and instantiating reusable game objects.
* **Collision Detection:** Implementing `OnCollisionEnter2D` and `OnTriggerEnter2D` for game logic.
* **Game State Management:** Using a `GameManager` (Singleton pattern) to control game flow (Start, Playing, Game Over).
* **UI Development:** Creating interactive menus, score displays, and panels using Unity's UI Canvas system.
* **Audio Integration:** Adding and triggering SFX and background music.
* **Persistent Data Storage:** Utilizing `PlayerPrefs` for saving game data like high scores.
* **Scene Management:** Transitioning between different game scenes (e.g., Main Menu to Gameplay).
* **Coroutines:** Implementing time-delayed events for smoother gameplay transitions.

## 🎮 How to Play

* **Tap/Click/Spacebar:** Make the bird flap to avoid obstacles.
* **Goal:** Fly as far as possible without hitting pipes or the ground.
* **Restart:** Click the "RESTART" button on the Game Over screen.

## 🛠️ Technologies Used

* **Game Engine:** Unity (2022.3 LTS or similar)
* **Scripting Language:** C#
* **UI System:** Unity UI (TextMeshPro)

## 📦 Project Structure Highlights

* **`Assets/Scenes/`**: Contains `StartMenuScene.unity` and `Flappy.unity`.
* **`Assets/Scripts/`**: Organizes `Bird.cs`, `GameManager.cs`, `MainMenuManager.cs`, `MoveLeft.cs`, `PipeSpawner.cs`, `ScoreZone.cs`.
* **`Assets/Prefabs/`**: Stores reusable game objects like `Pipe Prefab`.
* **`Assets/Sprites/`**: All 2D graphic assets.
* **`Assets/Audio/`**: Sound effects and music tracks.

## 🎓 Mini-Degree Details

This project is part of the Game Development Mini-Degree program offered by the Ceylon School of Game Design (CSGD). It aims to provide hands-on experience in building a complete game prototype from scratch.

---

