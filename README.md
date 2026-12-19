# Don't Wake It

Don't Wake It is a 3D project built with Unity **6000.7.0f1** and the Universal Render Pipeline (URP). It includes PC and Mobile quality settings.

See the [Project Guidelines](Docs/Project_Guidelines.md) for contributor conventions and [Agent Rules](AGENTS.md) for assistant workflows.

## Open the project

1. In Unity Hub, install or select Editor **6000.7.0f1**.
2. Under **Projects**, add the folder containing `Assets`, `Packages` and `ProjectSettings`. Open it and let Unity resolve packages and import assets.
3. In the Project window, open [`Assets/!Project/Levels/Scenes/scene_main_game.unity`](Assets/!Project/Levels/Scenes/scene_main_game.unity).

Test new work in [Sandbox](Assets/!Project/Levels/Scenes/Sandbox/) before integrating it into the main scene. Keep sandbox scenes out of builds.

## Project layout

```text
Assets/
  !Project/
    _Scripts/    Core, Player, Gameplay, Interfaces, UI, Editor
    Audio/       Music, SFX
    Data/        ScriptableObject configuration
    Graphics/    Animations, Materials, Models, Shaders, Textures, VFX
    Levels/      Physics, Prefabs, Scenes, Scenes/Sandbox
    Prototype/   Isolated experiments
    UI/          Fonts, Prefabs, Sprites
  Settings/      URP pipelines, renderers, volume profiles, input_player
  ThirdParty/    Unmodified vendor assets
Docs/            Project_Guidelines.md, Architecture, Plans
```

## Packages

| Package | Version or source | Purpose |
| --- | --- | --- |
| `com.unity.render-pipelines.universal` | 17.7.0 | PC and Mobile rendering |
| `com.unity.inputsystem` | 6.7.0 | [Player and UI actions](Assets/Settings/input_player.inputactions) |
| `com.unity.ugui` | 2.7.0 | Canvas UI and TextMesh Pro |
| `com.unity.pipeline` | 1.2.0 | Unity Editor automation |
| `com.unity.ide.rider` | 3.0.40 | Rider integration |
| `com.unity.ide.visualstudio` | 2.0.29 | Visual Studio integration |
| `com.unity.collab-proxy` | 2.15.0 | Unity Version Control integration |
| `com.rren.prototype-grid` | [Git revision `65b2966`](https://github.com/theRRenDev/prototype-grid/tree/65b29661d8f6c669163e82a05f8c11064868fc30) | Prototype Grid shader and materials for greyboxing |

See the [manifest](Packages/manifest.json) for dependencies and the [lockfile](Packages/packages-lock.json) for resolved versions.

## Branch policy

Git writes require authorization. The initial commit requires explicit user approval. After initialization, protect `main` from direct commits and pushes. Work on topic branches from the agreed base. Codex uses `codex/<topic>` by default. Keep each commit and pull request focused on one concern.
