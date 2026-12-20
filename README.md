<div align="center">

<img src="Docs/Images/banner.svg" alt="Don't Wake It. Specimen 07. Keep the egg asleep. Five minutes. Three cracks." width="100%">

<h1>🥚 Don't Wake It</h1>

**A short psychological horror game about keeping a mysterious egg asleep.**<br>
One desk. Three buttons. Five minutes until the containment team arrives.

[![Unity 6000.7.0f1](https://img.shields.io/badge/Unity-6000.7.0f1-14140f?logo=unity&logoColor=white)](https://unity.com)
[![URP 17.7](https://img.shields.io/badge/URP-17.7-2f5f9e)](https://docs.unity3d.com/Manual/urp/urp-introduction.html)
![Genre: Horror](https://img.shields.io/badge/Genre-Psychological_Horror-b3261e)
![Status: Early development](https://img.shields.io/badge/Status-Early_development-d4a017)
![AI use: Docs and ideas only](https://img.shields.io/badge/AI_use-Docs_and_ideas_only-3f7a4d)

<img src="https://raw.githubusercontent.com/theRRenDev/Don-t-Wake-It/countdown/countdown.svg" alt="Countdown in days to the project deadline, 31 December 2026 at 23:59 Turkey time" width="420">

[The game](#game) · [How to play](#play) · [Three cracks](#cracks) · [Patterns](#patterns) · [Progress](#progress)

</div>

<img src="Docs/Images/concept_station.jpg" alt="Concept art of a pale egg on a rusty desk in a dark laboratory, with a heater, a fan, a music box, a red 05:00 clock and HEAT, MUSIC and COOL buttons" width="100%">

> [!NOTE]
> This is a course project in early development. The pictures on this page are **AI-generated concept art** from the design document, not screenshots. The sections below describe the planned game.

> [!IMPORTANT]
> **AI use:** In this project, AI was used only for documentation and for discussing ideas. The making of the game itself contains no AI elements.

<a id="game"></a>

## 🧪 The game

You sit alone in an abandoned underground laboratory, watching **Specimen 07**. The previous researcher left a note taped to the desk. Read it for as long as you like. The clock only starts when you press the button.

<img src="Docs/Images/concept_note.jpg" alt="Handwritten note: Specimen 07, care instructions. Shivering? Apply heat. Steam? Activate cooling. Restlessness? Play the music box. Stop treatment when symptoms disappear. Whatever you do, don't let it hatch. Next to it is a BEGIN EXPERIMENT button" width="100%">

There are no health bars and no prompts. Everything you need to know comes from the egg, the desk and the sound.

<a id="play"></a>

## 🎛️ How to play

Watch the shell, then **hold** the matching button with the mouse.

| Cold | Hot | Agitated |
|:---:|:---:|:---:|
| <img src="Docs/Images/concept_egg_cold.jpg" alt="Egg with small shiver marks on both sides" width="260"> | <img src="Docs/Images/concept_egg_hot.jpg" alt="Egg with steam rising from the top" width="260"> | <img src="Docs/Images/concept_egg_agitated.jpg" alt="Egg tilted to one side while rocking" width="260"> |
| Tiny, fast shivers and chattering teeth | Slow pulsing, steam and heavy breathing | Wide rocking, scratching and knocking |
| ![Hold HEAT](https://img.shields.io/badge/HOLD-HEAT-b3261e?style=for-the-badge) | ![Hold COOL](https://img.shields.io/badge/HOLD-COOL-2f5f9e?style=for-the-badge) | ![Hold MUSIC](https://img.shields.io/badge/HOLD-MUSIC-d4a017?style=for-the-badge) |

> [!WARNING]
> **Let go when the egg settles.** You have one second. Hold too long and a cold egg overheats, a hot egg gets too cold, and an agitated egg gets restless again.

Ignoring the egg raises a hidden danger level. The wrong button raises it faster. Listen to the heartbeat: louder and faster means you are running out of time.

<a id="cracks"></a>

## 💀 Three cracks

When danger peaks, the shell cracks. Cracks never heal.

| First | Second | Third |
|:---:|:---:|:---:|
| <img src="Docs/Images/concept_egg_crack_01.jpg" alt="Egg with one thin crack" width="260"> | <img src="Docs/Images/concept_egg_crack_02.jpg" alt="Egg with a long branching crack" width="260"> | <img src="Docs/Images/concept_egg_crack_03.jpg" alt="Egg split by deep cracks across the whole shell" width="260"> |
| Something scratches inside | Something moves beneath the shell | The egg suddenly stops moving |

Reach `00:00` with fewer than three cracks and you survive.

<a id="patterns"></a>

## 🧬 Design patterns

I am making this game for a Design Patterns course (DOT303). Two patterns shape the planned code:

- **State** controls the egg. It is always in one state: Sleeping, Cold, Hot, Agitated or Hatching.
- **Observer** announces damage. One crack event updates the shell and the sound separately, through a ScriptableObject channel.

```mermaid
stateDiagram-v2
    [*] --> Sleeping
    Sleeping --> Cold
    Sleeping --> Hot
    Sleeping --> Agitated
    Cold --> Sleeping: treated or cracked
    Hot --> Sleeping: treated or cracked
    Agitated --> Sleeping: treated or cracked
    Cold --> Hot: too much heat
    Hot --> Cold: too much cooling
    Agitated --> Agitated: too much music
    Cold --> Hatching: third crack
    Hot --> Hatching: third crack
    Agitated --> Hatching: third crack
    Hatching --> [*]
```

<a id="progress"></a>

## 🕯️ Progress

- [x] Game design document
- [x] Project setup
- [x] Simple blockout of the desk, egg, devices and buttons
- [ ] Egg states, hold controls and the five-minute loop
- [ ] Models and scene
- [ ] Lighting and effects
- [ ] Sound and both endings
- [ ] Testing and balance

Read the full [Game Design Document](Docs/Dont-Wake-It-GDD.pdf) for every rule and number. It contains spoilers for both endings.

---

<div align="center">

Made by **Eren** ([@theRRenDev](https://github.com/theRRenDev))

*Whatever you do, don't let it hatch.*

</div>
