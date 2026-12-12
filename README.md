# Lantern Maze

A first-person 3D puzzle-exploration game set in a dark, mysterious maze at night. The player carries a lantern, the only source of light, and must collect 5 glowing crystals and reach the exit gate before time runs out.

*Course:* CSC-317, 3D Interactive Computer Game (Phase Two)
*Instructor:* Dr. Muhammad Hataba
*Team:* Haneen Saber Mousa Saber, Alaa Adel Sayed Ahmed Hassan

## Current Status

*Done*
- 21x21 maze built automatically from a text map (MazeBuilder.cs)
- Stone texture on the walls and dirt texture on the floor
- First-person movement (WASD or arrow keys) and mouse look
- Solid walls: the player cannot walk through them
- Lantern point light that follows the player and flickers like a flame
- Dark night atmosphere (no sun, black background)

*Planned*
- 5 collectable crystals that rotate, float and glow
- Crystal counter and countdown timer on screen
- Exit gate that opens after all crystals are collected
- "You Escaped!" and "Game Over" screens
- Ambient sound effects

## Controls

| Key | Action |
|---|---|
| W A S D or arrow keys | Move |
| Mouse | Look around |
| E | Collect a crystal / open the gate (planned) |
| Esc | Release the mouse cursor |

## How to Run

1. Install Unity Hub and Unity version *6000.6.12f1*.
2. Clone this repository.
3. In Unity Hub, click Add, then choose the project folder.
4. Open Assets/Scenes/SampleScene and press Play.

## Tools

- Unity 6 (C#)
- Git and GitHub for version control

## Project Structure

- Assets/MazeBuilder.cs: builds the maze walls and floor from a text map
- Assets/PlayerMove.cs: player movement
- Assets/MouseLook.cs: camera look
- Assets/LanternFlicker.cs: lantern flame flicker

## Team Contributions

See the Team Contribution Sheet submitted with the final report.
