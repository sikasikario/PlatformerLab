# PlatformerLab

A 2D platformer made in Unity 6 (6000.4.7f1) for the Multimedia course.
The game starts in `MovementLab`, continues in `World1` and ends in `World2`.

## How to play

| Key | Action |
| --- | --- |
| A / D or ← / → | Walk |
| Space | Jump (tap for a short hop, hold for a full jump) |

Stomp enemies from above; touching them from the side ends the game.
Falling into a pit or onto spikes also ends it.

## World1 → World2

- The pole at the end of `World1` now plays a sound once instead of ending the game.
- The door after the pole loads `World2` (a trigger with the `Door` script).

## World2

A 212-tile-wide level built with a new Kenney tile set, with looping background music.

**Enemies** (three types)

| Enemy | Script | Movement | Stomp |
| --- | --- | --- | --- |
| Patroller | `PatrolController` | walks and turns at edges and walls | 100 |
| Bee | `FlyerController` | flies back and forth, bobbing up and down | 150 |
| Frog | `JumperController` | rests, then hops; hops at the player when close, never into a pit | 200 |

**Collectibles** (three types, all using the `Coin` script with a different `points` value)

| Collectible | Points | Animation |
| --- | --- | --- |
| Coin | 10 | spin |
| Gem | 50 | bob |
| Star | 100 | spin |

The level ends at a waving flag pole with **Level complete!**

## Kenney packs used

All Kenney assets are released under [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

| Pack | Used for |
| --- | --- |
| [New Platformer Pack](https://kenney.nl/assets/new-platformer-pack) | World2 tiles, bee and frog sprites, gem, star, flag, hills background, `sfx_gem` and `sfx_magic` sounds |
| Music Loops (Kenney, 2015) | World2 background music: `Sad Town` |
| [Pixel Platformer](https://kenney.nl/assets/pixel-platformer) | World1 tiles and characters (from the course project) |
| [Music Jingles](https://kenney.nl/assets/music-jingles) | Win/lose jingles, and the sound of the World1 pole (`jingles_NES12`) (from the course project) |
| [Interface Sounds](https://kenney.nl/assets/interface-sounds) and [Impact Sounds](https://kenney.nl/assets/impact-sounds) | Jump, land, coin and stomp sounds (from the course project) |
