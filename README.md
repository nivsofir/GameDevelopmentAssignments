# Assignment 01 – Game Development in Game Engines

## Overview
A simple 2D coin collection game developed in Unity as part of Assignment 01.

The player must collect coins and reach the target score before being caught by an enemy that continuously chases the player.

## Gameplay
- **Player:** A white capsule controlled using WASD.
- **Enemy:** A red capsule that continuously follows the player.
- **Coins:** Three coin types with different colors and score values:
  - Orange: 50 points
  - Green: 20 points
  - Blue: 10 points

Five coins are generated at random positions when the game starts. Once all five coins are collected, a new batch of five coins is generated.

The coin spawn range, score values, movement speeds, and target score are configurable in the Unity Inspector.

## Win and Lose Conditions
- **Win:** Reach the target score (default: 1000 points).
- **Lose:** Get caught by the enemy before reaching the target score.

The results are printed to the Unity Console.

## Unity Features Used
- C# scripting
- Rigidbody2D and FixedUpdate
- Colliders and Triggers
- Tags and CompareTag
- Prefabs and Prefab Variants
- Instantiate and Destroy
- Random generation
- GameManager for score and game state management

## How to Run
1. Open the project in Unity 6.3.
2. Open `Assets/Scenes/Assignment_01.unity`.
3. Press Play.
4. Use WASD to move the player and collect coins while avoiding the enemy.

## Project Information
- **Engine:** Unity 6.3 LTS
- **Scene:** Assignment_01
- **Assignment:** 01