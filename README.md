# Action Combat Framework

A melee combat framework for Unity, built from scratch to show combat feel and the tooling behind it. One generic state machine runs the player, the enemies and the UI, and three custom Editor windows make every state change, hitbox and hit inspectable.

Portfolio page: [jaygoneelz.github.io](https://jaygoneelz.github.io/#work)

## What's in it

**Core architecture**
- Generic finite state machine with transition priority, a debug history and forced-state interrupts ([`StateMachine.cs`](Assets/Project/Scripts/Core/StateMachine/StateMachine.cs))
- ScriptableObject game events and a small service locator to keep systems decoupled

**Player combat**
- 3-hit light combo, heavy attack, dodge with i-frames, block with configurable damage reduction, jump and lock-on
- Input buffering (0.15s by default) so attacks queued during a swing still land
- Data-driven hitbox/hurtbox system with per-swing duplicate-hit prevention ([`HitboxController.cs`](Assets/Project/Scripts/Combat/Hitbox/HitboxController.cs))

**Enemy AI**
- Built on the same state machine as the player: idle, chase, attack, stagger and death
- Detection range, attack cooldowns and stats set per enemy type through `EnemyData` assets

**Game feel**
- Frame-precise hitstop, Cinemachine impulse screen shake, hit sparks, weapon trails and floating damage popups

**Editor tools** (under `Window > ActionCombat`)
- **State Machine Debugger**: a dockable window showing live states and transition history ([`StateMachineDebugWindow.cs`](Assets/Project/Scripts/Editor/StateMachineDebugWindow.cs))
- **Hitbox Editor**: view and tune hitbox placement and size, drawn live in the Scene view
- **Combat Log**: a running log of combat events, exportable to CSV

## Controls

| Action | Keyboard & mouse | Gamepad |
|---|---|---|
| Move | WASD | Left stick |
| Look | Mouse | Right stick |
| Light attack (combo) | Left click | West button |
| Heavy attack | Right click | North button |
| Dodge | Left Shift | South button |
| Jump | Space | South button |
| Block | Left Ctrl | Left trigger |
| Lock on | Middle click | Right stick press |

## Running it

1. Install **Unity 2022.3 LTS** (made with 2022.3.62f3).
2. Open the project folder in Unity Hub. It uses URP, Cinemachine and the Input System, all pulled in by `Packages/manifest.json`.
3. Open `Assets/Project/Scenes/CombatArena.unity` and press Play.

## Project layout

```
Assets/Project/
  Scripts/
    Core/        state machine, events, service locator
    Player/      controller, input handling, player states
    AI/          enemy controller, data and states
    Combat/      hitboxes, damage, feedback effects
    UI/          health bars, damage popups
    Editor/      debugger, hitbox editor, combat log and setup tools
  Scenes/        CombatArena
  Input/         Input System actions
```

## Credits

Character animations are from [Mixamo](https://www.mixamo.com/) (Adobe).

## Licence

[PolyForm Noncommercial 1.0.0](LICENSE). You're free to use, study and change this code for any noncommercial purpose. Commercial use needs my written permission.
