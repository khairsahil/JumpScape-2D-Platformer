# JumpScape – 2D Platformer

![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

JumpScape is a 2D side-scrolling platformer where players explore a locked dungeon filled with monsters, traps, and collectibles.

Developed as a **Bachelor of Science in Information Technology final year project**.

---

## Features
- **Dynamic Movement:** Supports running, jumping, double jumping, and attacking.
- **Challenging Environment:** Features both grounded and air-suspended platforms with increasing difficulty levels.
- **Interactive Elements:** Collect items like cherries and use various potions to modify character behavior.
- **Enemies & Traps:** Encounter patrolled, stationed, and targeting enemies alongside a variety of traps.
- **Game Management:** Includes a full UI with a Start Menu, Pause Menu (Resume/Restart/Quit), and an End Screen.

---

## Repository Structure
```
JumpScape-2D-Platformer
 ├── Assets
 ├── Packages
 ├── ProjectSettings
 ├── docs
 │   └── JumpScape_Blackbook.pdf
 ├── README.md
 ├── LICENSE
 └── .gitignore
```
---

## Screenshots

![Gameplay](docs/gameplay.PNG)
![Level](docs/Level1.PNG)

---

## Technical Specifications
- **Game Engine:** Unity3D 
- **Programming Language:** C# 
- **IDE:** Microsoft Visual Studio 
- **Art/Graphics:** Created using Gimp 
- **Platform:** Windows (64-bit) 

---

## Project Structure
The game logic is divided into modular C# scripts for better maintainability:
- **PlayerMovement.cs:** Handles physics-based movement and animation states.
- **PlayerLife.cs:** Manages collision detection with traps and respawn logic.
- **ItemCollector.cs**: Manages the collection of in-game items.
- **CameraController.cs:** Implements a smooth camera follow system.

---

## Getting Started
### Prerequisites
Windows 7 SP1+ / 10 / 11 (64-bit) 
Unity Engine (compatible with version used during development) 

---

### Installation
1. Clone the repository: `git clone https://github.com/khairsahil/JumpScape-2D-Platformer.git`
2. Open the project folder in **Unity Hub**.
3. Load the `StartMenu` scene from the `Scenes` folder.

---

## Future Enhancements
- Porting the game to the **Android** platform.
- Adding more complex enemy AI and additional NPC types.
- Implementing more diverse levels and new particle system animations.

---

## Author
**Sahil Khair** [LinkedIn](https://www.linkedin.com/in/sahil-khair-1268a6272) | [Email](mailto:khairsahil0@gmail.com)