# World Aqua: Waterpolo

> The First Professional Waterpolo Game.

World Aqua is a high-fidelity water polo simulation game featuring intuitive physics-based controls and tactical gameplay depth inspired by the _EA Sports FC_ series. The project aims to include a comprehensive career mode, competitive online multiplayer, and challenging singleplayer campaigns.

The game is planned for PC, PlayStation, and Xbox.

## Overview

World Aqua focuses on the physical and tactical feel of water polo. Players can move through the pool, use slide movement, receive and protect the ball, pass, shoot, defend, and interact with a physics-driven water environment.

The current development focus is on completing the artificial intelligence and match rules systems. Multiplayer development has not started yet.

### Development Progress

| Feature                 | Status      |
| ----------------------- | ----------- |
| Movement mechanics      | Done        |
| Water physics           | Done        |
| Ball physics            | Done        |
| Defense system          | Done        |
| Passing                 | Done        |
| Shooting                | Done        |
| Artificial intelligence | In progress |
| Match rules             | In progress |
| Multiplayer             | Not started |
| Career mode             | Planned     |
| Singleplayer campaigns  | Planned     |
| Console releases        | Planned     |

## Files and their Purposes

The main gameplay scripts are located in [`Assets/Scripts`](Assets/Scripts).

| File                                                              | Purpose                                                                                                        |
| ----------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| [`Ai.cs`](Assets/Scripts/Ai.cs)                                   | Entry point for player and team artificial intelligence. Currently under development.                          |
| [`Animations.cs`](Assets/Scripts/Animations.cs)                   | Selects player animations for swimming, idling, sliding, blocking, and ball control.                           |
| [`BroadcastCamera.cs`](Assets/Scripts/BroadcastCamera.cs)         | Controls the broadcast-style camera rail, tracking, rotation damping, and dynamic field-of-view zoom.          |
| [`Controls.inputactions`](Assets/Scripts/Controls.inputactions)   | Defines keyboard, mouse, and gamepad input bindings.                                                           |
| [`Controls.cs`](Assets/Scripts/Controls.cs)                       | Unity-generated C# wrapper for the input action asset.                                                         |
| [`Crossing.cs`](Assets/Scripts/Crossing.cs)                       | Reserved for defensive crossing mechanics.                                                                     |
| [`Player_Interactions.cs`](Assets/Scripts/Player_Interactions.cs) | Handles ball possession, charging, passing, shooting, lob passes, blocking, crossing, and trajectory previews. |
| [`Player_Management.cs`](Assets/Scripts/Player_Management.cs)     | Manages teams, active players, player switching, shared input, and the selected-player UI.                     |
| [`Player_Movement.cs`](Assets/Scripts/Player_Movement.cs)         | Handles movement, acceleration, sprinting, sliding, rotation, and idle behavior.                               |
| [`Player_Rotation.cs`](Assets/Scripts/Player_Rotation.cs)         | Handles manual left and right player rotation.                                                                 |
| [`Receive_Script.cs`](Assets/Scripts/Receive_Script.cs)           | Detects the ball entering a player's receive trigger and attaches it to the player's hand.                     |
| [`Rules.cs`](Assets/Scripts/Rules.cs)                             | Reserved for match rules and game-state logic. Currently under development.                                    |

## Usage Notes

### Requirements

- Unity `2022.3.62f3`
- Unity Input System `1.14.2`
- Universal Render Pipeline `14.0.12`
- A supported keyboard or gamepad

### Opening the project

1. Clone the repository.
2. Open the repository root in Unity Hub.
3. Select Unity version `2022.3.62f3`.
4. Open the project and load the relevant scene from [`Assets/Scenes`](Assets/Scenes).
5. Press **Play** in the Unity Editor.

Unity may need to reimport assets and rebuild the `Library` folder when the project is opened on a new machine.

### Controls

| Action        | Keyboard           | Gamepad        |
| ------------- | ------------------ | -------------- |
| Move          | `WASD`             | Left stick     |
| Slide         | Arrow keys         | Right stick    |
| Pass          | `E`                | South button   |
| Shoot         | `F`                | West button    |
| Lob pass      | `C`                | North button   |
| Care for ball | `X`                | East button    |
| Switch player | `V`                | Left shoulder  |
| Sprint        | Left Shift         | Right shoulder |
| Rotate left   | Left mouse button  | Left trigger   |
| Rotate right  | Right mouse button | Right trigger  |

Passing, shooting, and lob passes use charge-and-release input. Holding the relevant action charges the throw; releasing it applies the current force and trajectory.

## Project Structure

```text
World-Aqua/
├── Assets/
│   ├── Animations/              # Player animation assets
│   ├── Materials/               # Materials and visual shaders
│   ├── Models/                  # 3D models
│   ├── Physics/                 # Physics-related assets and settings
│   ├── Prefabs/                 # Reusable Unity prefabs
│   ├── Scenes/                  # Game scenes
│   ├── Scripts/                 # Gameplay and input scripts
│   ├── Settings/                # Project and rendering settings
│   ├── UI/                      # User interface assets
│   └── Used/                    # Imported or supporting assets
├── Packages/
│   ├── manifest.json            # Unity package dependencies
│   └── packages-lock.json       # Resolved package versions
├── ProjectSettings/             # Unity project configuration
├── World-Aqua.sln               # C# solution for the project scripts
└── README.md                    # Project documentation
```

## Current Development Focus

- Build the player and team AI systems.
- Implement match rules and game-state handling.
- Continue tuning physics, controls, and tactical gameplay.
- Begin multiplayer architecture after the core singleplayer systems are stable.
