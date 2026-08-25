# Flappy Birb 🐦

A Flappy Bird-inspired endless runner built in Unity (C#), featuring obstacle avoidance, score tracking, and fast-paced gameplay.

## Gameplay

Tap or press a key to make the bird flap and stay airborne while dodging a continuous stream of pipes. The longer you survive, the higher your score climbs — one hit and it's game over.

- **Endless obstacle course** – procedurally spawned pipes with increasing challenge
- **Score tracking** – live score as you pass through obstacles
- **Simple one-input controls** – flap on tap/click/key press
- **Fast-paced, arcade-style difficulty**

## Built With

- [Unity](https://unity.com/) (C#)
- Unity's built-in 2D physics and animation systems

## Project Structure

```
Flappy-Birb/
├── Assets/            # Game scripts, sprites, scenes, and prefabs
├── Packages/           # Unity package manifest and dependencies
├── ProjectSettings/    # Unity project configuration
├── .vscode/            # Editor workspace settings
├── .gitattributes      # Git LFS / line-ending rules
└── .gitignore          # Excludes Unity-generated cache/build folders
```

## Getting Started

### Prerequisites

- [Unity Hub](https://unity.com/download) with a Unity Editor version compatible with this project (check `ProjectSettings/ProjectVersion.txt` for the exact version used)
- Git (with [Git LFS](https://git-lfs.github.com/) installed, since some assets are tracked via LFS)

### Setup

1. Clone the repo:
   ```bash
   git clone https://github.com/SiddharthMuneshwar26/Flappy-Birb.git
   ```
2. Open Unity Hub → **Add project** → select the cloned `Flappy-Birb` folder.
3. Let Unity import all assets and resolve packages.
4. Open the main scene from `Assets/Scenes/` and press **Play** in the Editor to test.

## Controls

| Action | Input |
|--------|-------|
| Flap / Jump | `Space` or Left Mouse Click / Tap |

## Contributing

This is currently a personal/learning project. Feel free to fork it, experiment, and open a pull request if you'd like to suggest improvements.

## License

No license has been specified yet — all rights reserved by default. Add a `LICENSE` file if you'd like to open this up for reuse.
