# TopDown Combat Prototype

A small top-down shooter made with Unity. Aim with the mouse, shoot the enemies and use the walls to stay out of their sight.

<img src="Docs/screenshot.png" width="600" alt="Gameplay: the player aiming at two enemies inside a house">

## Features

- Move with WASD, aim with the mouse, shoot with the left button
- Enemies chase and shoot when they can see you
- Walls stop projectiles and block enemy vision
- Hits flash, shake the camera and freeze the game for a moment

## Getting started

1. Clone the repository.
2. Open the folder with **Unity 2022.3.62f3**.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Project structure

```
Assets/
├── Prefabs/         Projectile
├── Scenes/          SampleScene
├── Scripts/
│   ├── Camera/      CameraControl (follow, shake, freeze)
│   ├── Characters/  Character (base) > Player, Enemy
│   ├── Combat/      Projectile
│   ├── Health/      Health (base) > PlayerHealth, EnemyHealth
│   └── UI/          PlayerHealthUI
├── Sound/
└── Sprites/
```

`Character` handles moving, aiming and shooting. `Player` controls it with input, `Enemy` with simple AI.

## Adding an enemy

1. Duplicate an `Enemy` object in the `SampleScene` scene and move it where you want.
2. Change its speed, distances and shoot cooldown on the `Enemy` component.
3. Change its health on the `EnemyHealth` component.

Keep the `Enemy` tag on the object, otherwise the player's projectiles won't hurt it.
