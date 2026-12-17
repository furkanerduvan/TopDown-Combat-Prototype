# TopDown Combat Prototype

A small top-down shooter prototype made with Unity. It focuses on the core of combat: moving, aiming, shooting, simple enemies and hit feedback.

## Features

- Top-down movement and mouse aiming
- Projectiles with a cooldown
- Enemies that chase and shoot when they can see you; walls block their view
- Hit feedback: color flash, sound, camera shake and a short freeze

## Controls

- **WASD:** move
- **Mouse:** aim
- **Left click:** shoot

## Getting started

1. Clone the repository.
2. Open the folder with **Unity 2022.3.62f3**.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Project structure

```
Assets/Scripts/
├── Camera/      CameraControl (follow, shake, freeze)
├── Characters/  Character (base) > Player, Enemy
├── Combat/      Projectile
├── Health/      Health (base) > PlayerHealth, EnemyHealth
└── UI/          PlayerHealthUI
```

`Character` handles moving, aiming and shooting. `Player` drives it with input, `Enemy` with simple AI.
`Health` handles damage and hit feedback. Its subclasses only decide what happens on death.
