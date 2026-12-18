# Lantern Maze

A first-person 3D puzzle-exploration game set in a dark, mysterious maze at night. The player carries a lantern, the only source of light, and must collect 5 glowing crystals and reach the exit gate before the 5-minute timer runs out.

**Course:** CSC-317, 3D Interactive Computer Game (Final Project)
**Instructor:** Dr. Muhammad Hataba
**Team:** Haneen Saber Mousa Saber (320240154), Alaa Adel Sayed Ahmed Hassan (320240194)

## How to Play

1. Explore the maze with the keyboard and the mouse.
2. Walk up to a glowing crystal and press **E** to collect it.
3. When only one crystal is left (4 / 5), an arrow appears on screen and points toward it.
4. After collecting all 5 crystals, the golden exit gate opens.
5. Walk out through the gate before the timer reaches 00:00 to win.

If the timer runs out, the game ends with a **TIME'S UP!** screen. After winning or losing, press **R** to play again.

## Controls

| Key | Action |
|---|---|
| W A S D or arrow keys | Move |
| Mouse | Look around |
| E | Collect a crystal (stand close to it) |
| R | Restart after winning or losing |

## Features

- 21 x 21 maze built automatically from a text map (`MazeBuilder.cs`)
- Stone texture on the walls and dirt texture on the floor
- First-person movement and mouse look, with solid walls
- Lantern point light that follows the player and flickers like a flame
- 5 crystals with a glowing emissive material that rotate and float
- On-screen crystal counter and countdown timer (turns red in the last 30 seconds)
- Exit gate that opens smoothly after all crystals are collected, with its own golden look, dark bars and green light
- Direction arrow that points to the last remaining crystal
- **YOU ESCAPED!** and **TIME'S UP!** screens
- Sound effects for picking up a crystal, opening the gate, winning and losing (generated in code, no audio files)

## How to Run

1. Install **Unity 6** (version `6000.6.12f1`) using Unity Hub.
2. Clone this repository:
   ```
   git clone https://github.com/HaneenElmalaki1/LanternMaze.git
   ```
3. Open Unity Hub, choose **Add project from disk**, and select the `LanternMaze` folder.
4. Open the scene `Assets/Scenes/SampleScene`.
5. Press the **Play** button, then click inside the **Game** tab so the keyboard and mouse work.

## Project Structure

| Script | What it does |
|---|---|
| `MazeBuilder.cs` | Builds the walls, pillars, floor, gate and crystals from the text map |
| `PlayerMove.cs` | WASD / arrow keys movement |
| `MouseLook.cs` | Mouse look (first-person camera) |
| `LanternFlicker.cs` | Makes the lantern light flicker |
| `CrystalSpin.cs` | Rotates and floats the crystals |
| `CrystalPickup.cs` | Collects a crystal with the E key and counts them |
| `CrystalCounter.cs` | Shows the crystal counter on screen |
| `CrystalArrow.cs` | Shows an arrow toward the last crystal |
| `GateController.cs` | Gate look and smooth opening after all crystals are collected |
| `GameTimer.cs` | Countdown timer |
| `EndScreen.cs` | YOU ESCAPED! / TIME'S UP! screens and restart |
| `GameSounds.cs` | Sound effects |

## Graphics Techniques

- **3D world and transformations:** wall, pillar and gate pieces are placed with translate and scale.
- **Camera:** first-person perspective camera controlled by the keyboard and the mouse.
- **Lighting:** realtime point light on the lantern with a flicker; diffuse and specular shading from the URP Lit material.
- **Textures and materials:** stone and ground textures; emissive materials for the crystals and the gate.
- **Animation:** rotating and floating crystals, flickering lantern, smoothly opening gate.

## Team Contributions

**Haneen:** maze, walls, floor and textures, pillars, player movement and mouse look, lantern and its flicker, countdown timer, exit gate look, direction arrow.

**Alaa:** crystal and its prefab, crystal placement, pickup with E, crystal counter, gate opening linked to the crystals, win and lose screens, sounds.

## Use of AI

We used an AI assistant (Claude, by Anthropic) to help write and explain the C# scripts. Team members pasted, tested, fixed and connected the code in Unity, and every commit is recorded under the team member who made it.