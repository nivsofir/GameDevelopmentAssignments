# Game Development in Game Engines – Assignments

Unity 6.3 LTS project. Each assignment is in its own scene under `Assets/Scenes`.

## Submitted By

| Assignment | Name        | ID        |
| ---------- | ----------- | --------- |
| 01         | Niv Sofir   | 207432592 |
| 02         | Niv Sofir   | 207432592 |
| 02         | Nissim Deri | 211569744 |

## Scenes

| Assignment          | Scene                 |
| ------------------- | --------------------- |
| 01 – Coin Collector | `Assignment_01.unity` |
| 02 – Combat System  | `Assignment_02.unity` |

---

## Assignment 01 – Coin Collector

### Overview

A simple 2D coin collection game developed in Unity as part of Assignment 01.

The player must collect coins and reach the target score before being caught by an enemy that continuously chases the player.

### Gameplay

- **Player:** A white capsule controlled using WASD.
- **Enemy:** A red capsule that continuously follows the player.
- **Coins:** Three coin types with different colors and score values:
  - Orange: 50 points
  - Green: 20 points
  - Blue: 10 points

Five coins are generated at random positions when the game starts. Once all five coins are collected, a new batch of five coins is generated.

The coin spawn range, score values, movement speeds, and target score are configurable in the Unity Inspector.

### Win and Lose Conditions

- **Win:** Reach the target score (default: 1000 points).
- **Lose:** Get caught by the enemy before reaching the target score.

The results are printed to the Unity Console.

### Unity Features Used

- C# scripting
- Rigidbody2D and FixedUpdate
- Colliders and Triggers
- Tags and CompareTag
- Prefabs and Prefab Variants
- Instantiate and Destroy
- Random generation
- GameManager for score and game state management

### How to Run

1. Open the project in Unity 6.3.
2. Open `Assets/Scenes/Assignment_01.unity`.
3. Press Play.
4. Use WASD to move the player and collect coins while avoiding the enemy.

### Project Information

- **Engine:** Unity 6.3 LTS
- **Scene:** Assignment_01
- **Assignment:** 01

---

## Assignment 02 – Combat System

### Overview

A simple 2D beat 'em up combat scene: the player fights one enemy that is chosen at random (Normal or Strong).

**Scene:** `Assets/Scenes/Assignment_02.unity`
All assignment files are under `Assets/Assignment_02` (Animations, Prefabs, Scripts).

### Controls

- **W / A / S / D** – walk (W/S move in depth)
- **Left mouse** – punch

### Gameplay

- **Player:** 100 health, punch deals 50 damage.
- **Normal Enemy:** 100 health, 30 damage per attack.
- **Strong Enemy:** 100 health, 60 damage per attack, tinted green.
- The enemy chases the player, attacks while the player is in range, waits 2 seconds between attacks and goes back to chasing when the player leaves the range.
- Getting hurt cancels the enemy's attack and restarts its 2 second timer. The enemy can't attack while hurt or dead.
- **Win / Lose:** "You Won" / "You Lose" is shown in the center of the screen and the game stops (no movement, no attacks).

### Game Style – Movement With Depth

- X axis = left / right, Y axis = depth.
- Punches are horizontal, so a hit needs both characters on the same row (`depthTolerance`).
- The enemy first lines up with the player's row, then attacks.
- Characters lower on the screen are drawn in front (Transparency Sort Mode = Custom Axis (0,1,0) in the 2D Renderer).
- Sorting Layers: Background → Default → Characters.
- The player can walk only inside a walkable area (`minX`, `maxX`, `minY`, `maxY`).

### Implementation

- **CombatHealth** – shared by the player and the enemies. Logs every change, never drops below 0.
- **CombatPlayerMovement** – movement (`Rigidbody2D.MovePosition` in `FixedUpdate`), punch input, player death animation.
- **CombatPunchHitbox / CombatPunchEvents** – a trigger collider on the player's fist. Animation Events in the punch clip turn it on and off, so it is active only during the hit frames. Each punch hits once.
- **EnemyAI** – chasing, attack loop coroutine (punch → wait for the animation to finish with `UtilityFunctions.IsAnimationFinished` → wait 2 seconds), hurt and death. Damage is dealt by an Animation Event at the impact frame.
- **EnemyAttackRange** – trigger collider that tells EnemyAI when the player is in range (`OnTriggerEnter2D` / `OnTriggerExit2D`).
- **EnemySpawner** – spawns a random enemy variant at `EnemySpawnPoint`.
- **Prefab Variants** – `EnemyBase` with `EnemyNormal` and `EnemyStrong` variants (damage, green tint, display name).
- **CombatGameManager** – win / lose check and the result message (TextMeshPro, centered anchor and pivot, Canvas Scaler = Scale With Screen Size).
- **HealthBar** – HUD health bars (UI Slider) for the player and the enemy, with titles. The enemy title shows the enemy type in the enemy's color.
- **CombatUtilities** – tags (`Player`, `Enemy`) in one place and a shared facing (flip) function. No hard-coded tag strings in the scripts.

### Bonus

After the death animation the enemy blinks 3 times during 1 second and disappears (`blinkAfterDeath`, `blinkDuration`, `blinkCount`).
Turn `blinkAfterDeath` off in `EnemyBase` to keep the dead enemy on the ground.

### Physics Note

The player and the enemy use Kinematic Rigidbody2D with **Use Full Kinematic Contacts** on, so trigger events work between them.

### Assets

- **Martial Hero** (player) and **Martial Hero 2** (enemy) by LuizMelo – CC0.
- **Free Pixel Battle Backgrounds** by BG Studio – Unity Asset Store.

### How to Run

1. Open the project in Unity 6.3.
2. Open `Assets/Scenes/Assignment_02.unity`.
3. Press Play.
