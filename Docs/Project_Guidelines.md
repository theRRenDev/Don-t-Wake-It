# Don't Wake It — Project Guidelines

## Project baseline

This handbook defines the project's contributor conventions. [AGENTS.md](../AGENTS.md) gives assistants the corresponding working rules. If they diverge, follow this handbook for project conventions and bring both documents back into agreement.

Open the project in **Unity 6000.7.0f1**. Check [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt) and the [package manifest](../Packages/manifest.json) before changing toolchains. The project uses Universal Render Pipeline (URP) **17.7.0**, Input System **6.7.0**, Unity UI **2.7.0**, and Unity Pipeline **1.2.0**. Prototype Grid is embedded in [Packages/com.rren.prototype-grid](../Packages/com.rren.prototype-grid).

The enabled build scene and template default are both `Assets/!Project/Levels/Scenes/scene_main_game.unity`. The project retains two quality levels, PC and Mobile. Treat rendering and input changes as shared changes.

| Under `Assets/Settings/` | Role |
| --- | --- |
| `rp_pc.asset`, `rp_pc_renderer.asset` | PC pipeline and renderer |
| `rp_mobile.asset`, `rp_mobile_renderer.asset` | Mobile pipeline and renderer |
| `rp_global-settings.asset`, `vol_default.asset` | Global URP settings and their default volume profile |
| `vol_main.asset` | Profile shared by both pipelines and the main scene's Global Volume |
| `input_player.inputactions` | Project-wide input asset with `Player` and `UI` maps |

Use `rp_` for pipelines, renderers and URP settings, `vol_` for volume profiles and `input_` for input assets. For a local lighting experiment, assign a separate profile in a sandbox. Editing `vol_main` directly changes the shared look. Preserve project-wide action IDs and bindings when reorganizing input files.

## Where files belong

Put authored content in **`Assets/!Project/`**. All paths in the table are relative to that folder. Names in the example column illustrate the conventions. They do not imply that a feature exists.

| Folder | Purpose | Example |
| --- | --- | --- |
| `_Scripts/Core/` | Startup and shared services | `SessionBootstrap.cs` |
| `_Scripts/Player/` | Player controller and abilities | `PlayerMovement.cs` |
| `_Scripts/Gameplay/` | World behavior and interactions | `DoorController.cs` |
| `_Scripts/Interfaces/` | Small capability contracts | `IInteractable.cs` |
| `_Scripts/UI/` | Screen behavior | `MenuView.cs` |
| `_Scripts/Editor/` | Editor tools and inspectors | `LayoutInspector.cs` |
| `Audio/Music/`, `Audio/SFX/` | Exported music and effects | `mus_menu.ogg`, `snd_step_01.wav` |
| `Data/` | ScriptableObject tuning and configuration | `data_camera.asset` |
| `Graphics/Animations/` | Clips and Animator controllers | `anim_door_open.anim`, `ac_door.controller` |
| `Graphics/Materials/` | Materials | `mat_wall_straight.mat` |
| `Graphics/Models/` | Exported meshes | `mesh_wall_straight.fbx` |
| `Graphics/Shaders/` | Shaders and Shader Graphs | `shader_glass.shadergraph` |
| `Graphics/Textures/` | Texture maps | `tex_wall_straight_albedo.png`, `tex_wall_straight_normal.png` |
| `Graphics/VFX/` | Particle prefabs and effect graphs | `vfx_dust.prefab` |
| `Levels/Physics/` | Physics materials | `phys_wood` |
| `Levels/Prefabs/` | World, prop and actor prefabs | `p_wall_straight.prefab` |
| `Levels/Scenes/` | Shipping scenes | `scene_main_game.unity` |
| `Levels/Scenes/Sandbox/` | Isolated tests | `scene_sandbox_lighting.unity` |
| `Prototype/` | Disposable experiments | `proto_mat_greybox.mat` |
| `UI/Fonts/`, `UI/Prefabs/`, `UI/Sprites/` | Fonts, screen prefabs and sprites | `fnt_main_sdf.asset`, `p_menu.prefab`, `ui_button_play.png` |

- Name authored assets `prefix_subject_detail` in lowercase English. Use ASCII letters, digits, underscores between fields and optional hyphens within a compound subject. Add texture suffixes such as `_mask`, `_ao` and `_emission` by role. Prefix temporary assets with `proto_` before the usual prefix.
- Reuse the same subject across related files. Searching for `wall_straight` finds the mesh, material, textures and prefab in the examples above.
- Keep folder names short. In `_Scripts/Player/`, the parent already identifies scripts, so skip the redundant suffix in `PlayerScripts`. Keep empty layout folders with `.gitkeep`. Shipping scenes, prefabs, scripts and data must never depend on `Prototype/`.
- Keep vendor packages and filenames intact in `Assets/ThirdParty/`. Make permitted customizations in a separate authored copy. Keep `.blend`, `.psd`, `.spp` and audio workstation projects outside `Assets/`. Import exported files such as FBX, PNG, WAV and OGG.
- Put contributor and design documents in `Docs/`, architecture decisions in `Docs/Architecture/` and implementation plans in `Docs/Plans/`.

## Move assets safely

Unity references imported assets by GUID. Before a move, check the target path, existing references and any unsaved scene or prefab changes. With the Editor running, work in Edit Mode through the Project window or `AssetDatabase.MoveAsset`. Defer any operation that would overwrite or reload unsaved work.

Only move files offline with Unity closed. Move every asset and folder together with its original `.meta`. On deletion, check dependencies first and remove the matching metadata. Preserve existing GUIDs and give new assets unique ones. Check build scene paths, build profiles, `templateDefaultScene` and any code loading by path after a rename.

Keep scene-specific baked lighting and navigation data alongside their scene. Respect Unity's special folders, including `Editor`, `Resources`, `StreamingAssets`, `Gizmos` and `Plugins`. Preserve any existing `TMP Settings.asset` in its Resources folder. Diagnose broken references before editing serialized files.

## Blender naming rules

Use lowercase ASCII `snake_case` for new Blender names, with the bone side suffixes below as the exception. Before the first export, replace default names such as `Cube` and automatic suffixes such as `.001` with descriptive names.

| Element | Convention | Examples |
| --- | --- | --- |
| Objects | Name by role. Use `_left` and `_right` for pairs and `_01`, `_02` for repeats. | `cabinet` with moving child `drawer_top` |
| Mesh data | Prefix with `mesh_` and include the parent subject for parts. Linked instances retain the shared data name. | `mesh_cabinet`, `mesh_cabinet_drawer_top` |
| Collections | Prefix the subject with `col_`. | `col_cabinet` |
| Materials | Use `mat_<subject>_<finish>` and match the Unity `.mat` filename stem. | `mat_cabinet_oak` |
| Modifiers | Use `mod_<type>_<purpose>`. | `mod_bevel_edges` |
| Armatures | Use `rig_` for the object and `arm_` for its data. | `rig_player`, `arm_player` |
| Bones | End paired names with `.L` or `.R` after any number. Match deform vertex group names exactly to their bones. | `root`, `spine_01`, `hand.L`, `hand.R`, `finger_01.L`, `finger_01.R` |

Export the cabinet as one `mesh_cabinet.fbx` and keep child names such as `drawer_top` intact in Unity. Preserve established hierarchy paths, third-party rigs and existing bindings during re-export.

## Art delivery

1. Export one FBX per prop or modular piece. Keep moving parts in that FBX as child meshes with lowercase names such as `door` or `drawer_top`. Start with doors and drawers closed.
2. In Blender, use Metric units and place the root at the world origin. Press **Numpad 1** for Front View. The front should face you along −Y and import facing Unity +Z. One Unity unit equals one metre.
3. In Object Mode, select the root and use **Ctrl+A → All Transforms**. Verify zero location and rotation and unit scale. Set each moving child's origin at its working pivot. Test a hinged part by rotating around its local hinge axis, then restore its rest pose.
4. Check the Face Orientation overlay for red, reversed faces on visible surfaces. Mark sharp edges where needed and inspect shading under scene lighting.
5. Place the model beside a 1.8 m reference capsule in a sandbox. Check scale, forward direction, snapping and moving parts. Fix import issues in the source and re-export. Keep prefab transforms free of corrective offsets.

| Asset | Pivot |
| --- | --- |
| Freestanding prop or character | Base centre or between the feet |
| Hinged part | Hinge axis |
| Wall-mounted object | Centre of the back contact surface |
| Modular wall or floor | Grid corner for seamless snapping |

## Scenes, prefabs and UI

Create `Levels/Scenes/Sandbox/scene_sandbox_<topic>.unity` and keep it out of every build scene list. For example, place two wall modules in `scene_sandbox_lighting.unity` and inspect their seam in Play Mode. Exit Play Mode, review the instance's **Overrides** and apply only the intended changes to the prefab. Test a fresh instance before placing it in the main scene.

Keep the six main-scene dividers as **empty root siblings** tagged `EditorOnly`. Each has only a Transform. Place actual content immediately after its divider at the same hierarchy depth. Unity strips each divider and its children from builds.

| Order | Divider | Following root objects |
| --- | --- | --- |
| 1 | `[SYSTEM]` | Main Camera, Directional Light, Global Volume and services |
| 2 | `[UI]` | Screen canvases and EventSystem |
| 3 | `[ACTORS]` | Actors |
| 4 | `[WORLD]` | Floor, static geometry and environment prefabs |
| 5 | `[INTERACTABLE]` | Interactive objects and triggers |
| 6 | `[DYNAMIC]` | Last divider, followed by runtime spawns |

Use PascalCase for new GameObjects created in Unity. Number repeated objects `WallStraight_01`, `WallStraight_02` and clean up automatic duplicate names such as `WallStraight (1)` before wiring references. Keep existing referenced names stable.

- **Single mesh.** Put colliders and behavior on the model prefab variant root. Avoid empty wrappers.
- **Composed actor.** Put the controller, main physics body and primary collider on a renderer-free root. Keep visuals, moving parts, camera anchors and secondary triggers on children.
- **Inspector order.** Arrange Transform or RectTransform first, then physics, rendering, animation, audio, lights, cameras and UI. Put project scripts last with the controller first. Define runtime order explicitly in code.
- **Screen UI.** Place screen prefabs after `[UI]`. To hide a panel while keeping it active, set its `CanvasGroup` to `alpha = 0`, `interactable = false` and `blocksRaycasts = false`. Restore all three values when showing it to avoid invisible input blockers.

## C# conventions

| Member | Convention | Example |
| --- | --- | --- |
| Public type and filename | One public type per file, matching PascalCase names | `CameraRig.cs` |
| Serialized field | `[SerializeField] private` with camelCase | `moveAction` |
| Other private field | Underscore and camelCase | `_isInitialized` |
| Property, constant, static readonly field, enum and enum value | PascalCase | `IsReady`, `InputThreshold` |
| Method, parameters and locals | Verb in PascalCase, values in camelCase | `SetDirection`, `moveDirection` |
| Interface | I followed by PascalCase | `IInteractable` |
| Event and handler | On plus past-tense event, Handle plus event name | `OnStateChanged`, `HandleStateChanged` |

Use explicit access modifiers and read-only public properties for behavior state. Reserve public fields for plain serialization payloads. Name booleans as questions. Group Inspector fields with `[Header]`, explain tuning with `[Tooltip]`, and apply relevant `[Min]` or `[Range]` constraints.

Use early returns. Keep a braceless guard on one line, as in `if (!_isInitialized) return;`. Use Allman braces for multiline blocks. Omit redundant `this.` qualifiers. Use `#region Input`, `#region Components` and `#region State` in larger controllers. Put one `//` sentence above each class describing its responsibility. Keep other comments to short explanations of non-obvious decisions, engine workarounds or actionable TODOs.

## Architecture, input and Unity 6

- Give each actor a controller and focused components. Use the same initialization path in sandbox and shipping scenes. Cache required local components in `Awake` with `[RequireComponent]` and `GetComponent<T>()`. Wire child, cross-object and asset references through the Inspector. Avoid name and hierarchy searches.
- Validate required references in `Awake` and give editor feedback in `OnValidate` where useful. Log a contextual error with `Debug.LogError(message, this)` and disable the affected behavior on failure. Use `== null` on Unity objects. The `?.` and `??` operators bypass Unity's destroyed-object check.
- Call each dependent component's `Initialize(...)` in order. Allow updates only after setup succeeds. Match each subscription to an unsubscribe at the corresponding lifetime boundary. Limit singletons to genuinely persistent global services. Keep gameplay rules in testable C# classes and use narrow interfaces across systems.
- Use `UnityEngine.InputSystem` exclusively. Give the player controller sole responsibility for reading gameplay actions such as `Player/Move`. Let the UI input module handle UI actions such as `UI/Navigate`. Prefer serialized action references. Assign one owner to each map's enabled state. Consumers of shared project-wide actions should detach their callbacks without disabling actions other consumers still need.
- Read gameplay input in `Update` or action callbacks. Forward plain values and requests to components. Buffer one-frame physics requests until consumed once in `FixedUpdate`. Apply Rigidbody forces and movement there. Use Unity 6 properties such as `linearVelocity` and `linearDamping`. Scale continuous motion by the appropriate time step.
- Keep runtime object identity in the `EntityId` type returned by `GetEntityId()`. If discovery is essential, use `FindAnyObjectByType<T>()` or `FindObjectsByType<T>()` outside frame loops. Never depend on discovery order. Gate costly diagnostics with `Debug.isDebugBuild`.
- For asynchronous Unity work, tie cancellation to the owner's lifetime. Pass `destroyCancellationToken` where supported and await each Unity `Awaitable` instance once. Keep rendering code compatible with URP and isolate editor-only dependencies from runtime builds.

### Example of controller composition

In this example, assign the shared `Player/Move` action in the Inspector. Its owner manages the action map. The example assumes a `PlayerMovement` component with `bool Initialize()` and `void SetMoveInput(Vector2 input)`. It illustrates the handoff between components without requiring a particular movement implementation.

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

// Passes player movement intent to the movement component.
[RequireComponent(typeof(PlayerMovement))]
public sealed class PlayerController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;

    private PlayerMovement _movement;
    private bool _isInitialized;

    private void Awake()
    {
        _movement = GetComponent<PlayerMovement>();
        if (_movement == null || moveAction == null || moveAction.action == null)
        {
            Debug.LogError("Assign PlayerMovement and the Move action.", this);
            enabled = false;
            return;
        }

        _isInitialized = _movement.Initialize();
        if (_isInitialized) return;

        Debug.LogError("PlayerMovement initialization failed.", this);
        enabled = false;
    }

    private void Update()
    {
        if (!_isInitialized) return;
        _movement.SetMoveInput(moveAction.action.ReadValue<Vector2>());
    }
}
```

## Performance and verification

Use **60 FPS on the target PC** as a profiling goal, roughly 16.7 ms per frame. Measure representative play before and after changes under the same quality level, resolution and hardware. Record the observed results separately.

Keep tuning in `data_*` assets and mutable session state in runtime instances. For example, a movement asset can hold acceleration, deceleration, coyote time and the jump buffer duration. The controller tracks the time of the last jump request.

Target zero managed allocations in steady-state frame loops. Reuse physics buffers and cached references. Avoid per-frame LINQ, boxing, string construction and capturing lambdas. Use `ProfilerMarker` around expensive work and selected-object gizmos for spatial probes. Test isolated rules in Edit Mode where possible and verify integration in Unity.

## Git and collaboration

Run `git status` and `git branch --show-current` before preparing a change. Git writes require authorization. The initial commit requires explicit user approval. Once initialized, protect `main` from direct commits and pushes. Use a topic branch from the agreed base, with `codex/<topic>` as the Codex default.

Keep each commit and pull request focused on one concern. Write an imperative message prefixed with one of `[PLAYER]`, `[GAMEPLAY]`, `[UI]`, `[ART]`, `[AUDIO]`, `[LEVEL]`, `[FIX]` or `[PROJECT]`. A suitable example is `[LEVEL] Organize main scene dividers`.

When collaborating, confirm who has the latest copy of a shared scene or prefab and agree on one editor at a time. Before starting, name the asset and intended change, such as “I’m placing the tested wall prefab in `scene_main_game`.” At handoff, identify the available revision, summarize the edits and tests, and confirm the scene is free. Use the team's agreed review process for pull requests.

## Delivery checklist

- [ ] Check scope, branch, paths, names and matching asset metadata. Confirm moved GUIDs resolve and no unrelated changes entered the work.
- [ ] Check the Unity Console for compile errors and new warnings. Run relevant tests and exercise the change in a sandbox. Apply only intended prefab overrides.
- [ ] Inspect scene changes for accidental camera or transform edits. Verify all six dividers, the enabled main scene and the absence of sandbox scenes and prototype dependencies in builds.
- [ ] For art, verify Blender names, imported hierarchy paths, bindings, scale, pivots, normals and shading. For shared settings, check both quality levels, renderers, volume links and input maps as affected.
- [ ] Report tests run, observed results and outstanding checks. Distinguish file inspection from Editor, play mode and player build verification.
