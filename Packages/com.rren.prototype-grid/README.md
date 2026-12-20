<div align="center">

# 🟧 Prototype Grid

**A world-space greybox grid for Unity URP.**<br>
Scale anything. The grid never stretches.

[![Unity 6](https://img.shields.io/badge/Unity-6-black?logo=unity&logoColor=white)](https://unity.com)
[![URP 17+](https://img.shields.io/badge/URP-17%2B-2b7de9)](https://docs.unity3d.com/Manual/urp/urp-introduction.html)
[![License: MIT](https://img.shields.io/badge/License-MIT-f28c38)](LICENSE.md)

<img src="Documentation~/hero.png" alt="Greybox room with orange stairs leading up to a platform with an arch, and crates in front, all covered by one aligned meter grid" width="100%">

</div>

## ✨ Features

- 📏 **Real meters.** Big cells are 1 m by default, so you can read sizes at a glance.
- 🧊 **No UVs needed.** The grid is projected in world space and lines up across objects.
- 🏁 **Checker and sub-lines.** Both are easy to tune, and lines are anti-aliased.
- 🌗 **Lit.** Responds to realtime Directional, Point and Spot lights, shadows and ambient lighting.
- 🪶 **No textures.** One shader, seven ready materials.

## 📦 Install

In Unity, open **Window > Package Manager**, then **+ > Install package from git URL** and paste:

```text
https://github.com/theRRenDev/prototype-grid.git
```

## 🚀 Use

1. In the Project window, open `Packages/Prototype Grid/Runtime`.
2. Drag a material onto an object. Use `mat_prototype-grid` for gray or `mat_prototype-grid-dark-gray` for dark gray. The other variants use the `-orange`, `-blue`, `-green`, `-red` and `-purple` suffixes.
3. Want another color? Copy a material into your `Assets` folder and edit the copy.

<img src="Documentation~/colors.png" alt="Six cubes with the grid in gray, orange, blue, green, red and purple" width="100%">

<img src="Documentation~/gray-comparison.png" alt="Prototype Grid materials side by side, with the original gray on the left and dark gray on the right" width="100%">

## 🎛️ Settings

| Property | Default | What it does |
|---|---|---|
| **Base Color** | gray | Surface color |
| **Large Cell Size (m)** | `1` | Size of one big cell |
| **Subdivisions Per Cell** | `4` | Small cells inside a big one |
| **Line Width (m)** | `0.02` | Thickness of the big lines |
| **Line Color** | dark gray | Color of all lines |
| **Checker Contrast** | `0.12` | How dark every other cell is. `0` turns it off |

## ⚠️ Good to know

- Works with URP **Forward** and **Forward+**. Deferred, Built-in and HDRP are not supported.
- The grid does not apply fog to the surface.
- The grid is fixed to the world, so it slides over objects that move.
- Tested on Unity 6.6 and 6.7.

## 📄 License

[MIT](LICENSE.md). Made by **Eren** ([@theRRenDev](https://github.com/theRRenDev)).
