# Don't Wake It — Agent Rules

Follow the user's global agent preferences alongside these project rules. The [Project Guidelines](Docs/Project_Guidelines.md) are authoritative for project conventions. If the two documents disagree, follow the handbook and align this file.

## Project baseline

- Unity `6000.7.0f1`, URP `17.7.0`, Input System `6.7.0`, uGUI `2.7.0`. Check `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` before using version-sensitive APIs.
- Main build scene is `Assets/!Project/Levels/Scenes/scene_main_game.unity`. Keep the build list and `templateDefaultScene` consistent.
- In `Assets/Settings/`, preserve both URP pairs (`rp_pc` / `rp_pc_renderer` and `rp_mobile` / `rp_mobile_renderer`). Both pipelines and the main scene use `vol_main`. The global settings asset `rp_global-settings` uses `vol_default`.
- Project-wide input lives in `Assets/Settings/input_player.inputactions`. Preserve the `Player` and `UI` maps, bindings, action IDs and project assignment.

## Asset routing and names

Use the following paths relative to `Assets/!Project/`. Keep the established top-level folders and short subfolder names. Keep empty layout leaves with `.gitkeep`.

| Path | Contents and prefixes |
| --- | --- |
| `_Scripts/Core/`, `_Scripts/Player/`, `_Scripts/Gameplay/` | Startup and shared services, player components, world mechanics |
| `_Scripts/Interfaces/`, `_Scripts/UI/`, `_Scripts/Editor/` | Contracts, UI logic, editor-only tools |
| `Audio/Music/`, `Audio/SFX/` | `mus_`, `snd_` in exported WAV or OGG |
| `Data/` | ScriptableObject configuration `data_` |
| `Graphics/Animations/` | Clips `anim_`, controllers `ac_` |
| `Graphics/Materials/`, `Graphics/Models/`, `Graphics/Textures/` | `mat_`, `mesh_`, `tex_` with map suffixes such as `_albedo`, `_normal`, `_mask`, `_ao`, `_emission` |
| `Graphics/Shaders/`, `Graphics/VFX/` | Shaders and graphs `shader_`, effects `vfx_` |
| `Levels/Physics/`, `Levels/Prefabs/` | Physics materials `phys_`, world and actor prefabs `p_` |
| `Levels/Scenes/`, `Levels/Scenes/Sandbox/` | `scene_main_*`, `scene_sandbox_*` |
| `Prototype/` | Temporary assets with `proto_` before the usual prefix |
| `UI/Fonts/`, `UI/Prefabs/`, `UI/Sprites/` | `fnt_`, screen prefabs `p_`, sprites `ui_` |

- Name authored assets in lowercase English `prefix_subject_detail`. Use ASCII letters, digits, underscores between fields and hyphens within a concept. Settings use `rp_`, `vol_`, `input_`. Keep vendor names intact.
- Name new Unity-created GameObjects in PascalCase, numbering duplicates with `_01`, `_02`. Preserve imported names, existing Unity names and the six scene markers.
- Keep design documents in `Docs/`, architecture notes in `Docs/Architecture/` and plans in `Docs/Plans/`. Keep raw Blender, Photoshop, Substance and audio projects outside `Assets/`.
- Treat `Assets/ThirdParty/` as read-only. Customize a separate copy in `!Project/`. Shipping content must have no dependency on `Prototype/`.

## Blender naming rules

Use lowercase ASCII snake_case in Blender. Reserve terminal `.L` and `.R` for paired bones and their matching deform groups. Use `_left` and `_right` for object pairs and `_01`, `_02` for repeats.

| Element | Rule and example |
| --- | --- |
| Objects | Name by role. For example, export `cabinet` and its moving child `drawer_top` together in `mesh_cabinet.fbx`. |
| Mesh data | Use `mesh_<subject>[_<part>]`, e.g. `mesh_cabinet` and `mesh_cabinet_drawer_top`. Preserve shared mesh data across linked duplicates. |
| Collections | Use `col_<subject>`, e.g. `col_cabinet`. |
| Materials | Use `mat_<subject>_<finish>`, e.g. `mat_cabinet_oak`. Keep the same filename stem in Unity. |
| Modifiers | Use `mod_<type>_<purpose>`, e.g. `mod_bevel_edges`. |
| Armatures | Use `rig_<subject>` for the object and `arm_<subject>` for its data, e.g. `rig_player` and `arm_player`. |
| Bones | Use `root`, `spine_01`, `hand.L` and `hand.R`. Keep side suffixes last, as in `finger_01.L`. Match each deform vertex group to its bone name exactly. |

Replace default names and automatic `.001` suffixes before the first export. Preserve established animation paths, bindings and third-party names.

## Unity asset safety

Use the Project window or `AssetDatabase` for asset operations in a running editor. Check Play Mode and unsaved scenes first. Never save over, close or reload a user's dirty scene. Only move files offline with the editor closed. Move, rename and delete each asset or folder together with its original `.meta`. Preserve GUIDs on moves and give new assets unique GUIDs. Inspect serialized references before changing YAML.

Preserve scene-linked lighting and NavMesh paths. Keep `TMP Settings.asset` in `Resources/` and avoid reimporting TMP essentials. Reserve Unity's special folders for their engine-defined purposes.

## Scene, prefab and art workflow

Test features and visual changes in `Levels/Scenes/Sandbox/scene_sandbox_<topic>.unity`. Keep sandbox scenes out of builds. Apply only intentional prefab changes before integrating tested prefabs into the main scene.

Keep these six empty root markers tagged `EditorOnly`, in order. Place content as **siblings** after the relevant marker. Unity strips every marker and its descendants from builds.

1. `[SYSTEM]` — camera, lighting, global volume and managers
2. `[UI]` — screen canvases and event system
3. `[ACTORS]` — player and other actors
4. `[WORLD]` — floor, static geometry and props
5. `[INTERACTABLE]` — interactive props and triggers
6. `[DYNAMIC]` — final marker for runtime spawns

- Put colliders and scripts directly on a single-mesh prefab variant. For composed actors, put logic and physics on a renderer-free root with visuals and moving parts on children.
- Order components by transform, physics, rendering, animation/audio/camera/light/UI, then scripts with the controller first. Set execution order explicitly in code.
- Manage screen panel visibility with `CanvasGroup`. Update `alpha`, `interactable` and `blocksRaycasts` together while keeping the panel active.
- Export one prop or module per FBX with moving parts as named children. Use metric scale, applied transforms, a rest pose at the origin and Blender −Y facing Unity +Z. Check pivots, normals and shading against a 1.8 m reference in Sandbox. Fix import errors at source.

## C# and architecture

- Use one public type per file, matching its PascalCase name. Use PascalCase for methods, properties, enum values, constants and static readonly fields. Prefix interfaces with `I`. Name booleans as questions. Use `OnHealthChanged` / `HandleHealthChanged` as the event and handler pattern.
- Use `[SerializeField] private camelCase`, private runtime fields `_camelCase`, and camelCase parameters and locals. Expose read-only properties. Reserve public fields for behavior-free serializable data. Group Inspector fields with `[Header]`, constrain values with `[Min]` or `[Range]` and explain designer controls with `[Tooltip]`.
- Use explicit access modifiers, Allman braces and early returns. Keep unbraced statements on one line, e.g. `if (!_isInitialized) return;`. Brace multiline conditions and bodies. Omit redundant `this.`. Use Input, Components and State regions in large controllers.
- Give every class a single `//` responsibility sentence. Keep other comments to short explanations of non-obvious reasons, workarounds or actionable TODOs. Avoid narration and change history.
- Compose actors from a controller and focused abilities. Use one deterministic startup path in every scene, including Sandbox. Cache same-object dependencies with `[RequireComponent]` and `GetComponent<T>()` in `Awake`. Wire cross-object and asset references in the Inspector. Avoid runtime searches by name, parent or child.
- Keep `GameObject.Find`, `Transform.Find`, `GetComponentInChildren` and `GetComponentInParent` out of gameplay wiring. When discovery is essential, use `FindAnyObjectByType<T>()` or `FindObjectsByType<T>()` outside hot loops. Never depend on the result order.
- Validate required references in `Awake` and provide editor feedback in `OnValidate`. Log failures with context and disable the affected behavior. Use Unity's null comparison for `UnityEngine.Object`. Avoid `?.` and `??` on Unity objects.
- Call `Initialize(...)` in explicit order and guard work until it succeeds. Pair subscriptions with cleanup, including partial initialization. Use small capability interfaces. Reserve singletons for persistent global services. Keep mutable state out of statics and shared configuration assets.

## Input, timing and performance

- Use `UnityEngine.InputSystem` exclusively. The player controller reads gameplay actions through serialized action references in `Update` or action callbacks and passes plain intent to abilities. Leave UI input to its UI owner. Only the lifecycle owner enables or disables an action or map. Consumers unsubscribe without disabling shared actions.
- Buffer one-frame requests until consumed. Apply Rigidbody movement and forces in `FixedUpdate`. Use `linearVelocity` and `linearDamping`. Make motion frame-rate independent. Store gameplay tuning in `data_*` ScriptableObjects, including acceleration, deceleration, coyote time and jump buffering where applicable. Keep session changes in runtime state.
- Prefer cancellable Unity `Awaitable` operations tied to `destroyCancellationToken`. Await each instance once. Use `GetEntityId()` for runtime identity and retain the `EntityId` type. Gate diagnostic work with `Debug.isDebugBuild` as appropriate.
- Target zero steady-state managed allocations in hot loops. Cache buffers and use non-allocating queries. Avoid LINQ, boxing, closures and string building per frame. Keep rules testable in plain C#. Draw selected gizmos for spatial checks and instrument expensive work with `ProfilerMarker`.
- Use 60 FPS on target PC hardware as a profiling goal. Measure before and after optimization and report the actual conditions and results.

## Git and delivery

Run `git status --short --branch` and `git branch --show-current` before any authorized Git write. Only stage, commit, branch, merge, push or open a PR when authorized. The initial commit requires explicit user approval. After initialization, protect `main` from direct commits and pushes. Work on topic branches, defaulting to `codex/<topic>` for Codex.

Use one concern per commit or PR. Use `[TAG] Imperative description` with one of `[PLAYER]`, `[GAMEPLAY]`, `[UI]`, `[ART]`, `[AUDIO]`, `[LEVEL]`, `[FIX]`, `[PROJECT]`. When collaborating, coordinate shared scene and map prefab edits and follow the agreed review process. Obtain authorization before external messages.

Before handoff, check the applicable items.

- Review paths, prefixes, paired metadata, GUIDs and serialized references. Preserve unrelated user edits.
- Inspect scene changes for accidental transforms, marker order, build entries and prototype dependencies.
- Check compilation, Console errors and new warnings. Exercise the changed behavior in Sandbox and run relevant tests. Verify Blender and Unity naming, art scale, pivots, materials and prefab overrides when applicable.
- Report exactly what ran, what passed, what remains unverified and any relevant risks. Never infer a successful build or playtest from a file inspection.
