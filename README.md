# Customizable OST

<div align="center">

![Project Logo](icon.png "Logo")

</div>

Customizable OST is a BepInEx mod for **Casualties Unknown** that allows replacement of the game's soundtrack with custom music. It can replace individual tracks, add multiple tracks to a music pool, and provide different music for each layer.

The mod does not include music. Supply the audio files and arrange them in the configuration directory described below. Any music contexts without replacements continue to use the game's original track.

## Overview

- Allows adding multiple replacement tracks to a given music context. Customizable OST selects from the pool instead of always playing the same track for the context.
- Allows layer-specific replacements for environment music, combat, drones, trader music, and other contexts. This allows each layer to define its own unique soundtrack.
- Automatically combines replacements from multiple soundtrack packs. Each immediate subdirectory of `config/CustomizableOST` is treated as a separate music mod source, and all mod sources are merged.
- Retains the original game soundtrack for any soundtrack context that is not customized.

## Requirements

Customizable OST supports only the full release of **Casualties Unknown**. Compatibility has only been verified with game version 1.0.2.

Customizable OST requires BepInEx version 5.4.21 or later with BepInEx installed in .../Casualties Unknown/BepInEx/plugins (in the full steam release folder).

Customizable OST does not depend on CUCoreLib.

## Releases

Grab the latest release from the GitHub Releases page or from the mod page on Nexus mods.

## Building from Source

This project is based on the [Casualties Unknown Mod Template](https://github.com/jimmyking9999999/CCLScavTemplate). Building this project is identical to the process documented for the template.

## Installation

Install `CustomizableOST.dll` in the BepInEx plugins directory:

```text
Casualties Unknown/
└── BepInEx/
    └── plugins/
        └── CustomizableOST/
            └── CustomizableOST.dll
```

When loaded, Customizable OST creates the necessary configuration directory for custom tracks:

```text
Casualties Unknown/BepInEx/config/CustomizableOST/
```

For now, a restart is required after adding or removing music files to rebuild the soundtrack pools. Replacements are logged in `BepInEx/LogOutput.txt`.

## Defining a Soundtrack Replacement

Create a named music source directory inside `config/CustomizableOST`. The name can be anything.

The overall layout is:

```text
BepInEx/config/CustomizableOST/<MusicModSourceName>/
├── MainMenu/
├── <MusicContext>/
└── LayerOverrides/
    └── <Layer>/
        └── <MusicContext>/
```

Place audio files in the directory for the context they replace. Every file in a context directory is added to the context's replacement pool. Supported file extensions are `.ogg`, `.wav`, `.aif`, `.aiff`, `.acc`, `.mp3`, `.mpg`, and `.mpeg`. File names do not matter.

For example:

```text
config/CustomizableOST/MySoundtrack/
├── MainMenu/
│   ├── custom_main_menu.ogg
│   └── other_possible_menu_theme.mp3
├── CrawlerCombat/
│   ├── spider_bite.ogg
│   └── arachnophobia.mp3
├── Environment/
│   ├── general_environment.ogg
│   └── potential_environment_music.wav
├── Pain/
│   ├── serious_pain.ogg
│   └── losing_hope.mp3
├── Exhausted/
│   └── need_a_rest.mp3
└── LayerOverrides/
    └── FrozenChasm/
        ├── Environment/
        │   └── custom_frozen_chasm_music.wav
        ├── Pain/
        │   └── cold_and_in_pain.wav
        └── Exhausted/
            └── cold_and_exhausted.wav
```

- The main menu music is customized with `custom_main_menu.ogg` and `other_possible_menu_theme.mp3`. At the main menu, one of the potential tracks is selected randomly to play.
- On any layer, the crawler combat music is customized with `spider_bite.ogg` and `arachnophobia.mp3`. Whenever entering combat with a crawler, one of the potential tracks is selected randomly to play.
- On any layer other than the Frozen Chasm, the tracks that can play for `Environment`, `Pain`, and `Exhausted` are customized.
- While in the Frozen Chasm, the possible tracks that can play for `Environment`, `Pain`, and `Exhausted` override the ones provided under `MySoundtrack/Environment`, `MySoundtrack/Pain`, and `MySoundtrack/Exhausted`.

## Music Contexts

Provide audio files in the following directories to customize the soundtrack for each context.

| Directory            | Played When                                         |
| -------------------- | --------------------------------------------------- |
| `/Pain`              | Pain is high.                                       |
| `/CriticalCondition` | The player is in critical condition.                |
| `/OutOfBreath`       | Stamina is drained.                                 |
| `/Exhausted`         | Energy is critically low.                           |
| `/Radiation`         | Being irradiated.                                   |
| `/CrawlerCombat`     | Entering combat with a crawler.                     |
| `/Despair`           | Mood is critically low.                             |
| `/HostileEncounter`  | A generic hostile encounter begins.                 |
| `/Drowning`          | Drowning.                                           |
| `/TickCombat`        | Entering combat with cave ticks.                    |
| `/ThornbackPhaseOne` | Entering combat with the thornback in phase one.    |
| `/SnowCombat`        | Entering combat with a snow strider.                |
| `/HostileSurvivor`   | A survivor becomes hostile.                         |
| `/Earthquake`        | An earthquake starts.                               |
| `/RadLine`           | The Rad Line is close.                              |
| `/ThornbackPhaseTwo` | Entering combat with the thornback in phase two.    |
| `/TraderMenu`        | The trader menu is open.                            |
| `/TutorialCombat`    | Entering combat in a tutorial level.                |
| `/ParanormalCombat`  | Fighting entities on the eighth layer.              |
| `/LaserDroneCombat`  | Entering combat with a laser drone.                 |
| `/Environment`       | Exploring the layer.                                |
| `/MainMenu`          | At the main menu. Does not support layer overrides. |
| `/Dying`             | Near death.                                         |
| `/Dead`              | Dead.                                               |
| `/ThornbackDefeat`   | The elder thornback is defeated.                    |
| `/LevelUp`           | Leveling up.                                        |
| `/LastStand`         | Last stand activates.                               |

## Layer Overrides

Layer-independent tracks are used for every layer by default. If a layer-specific directory contains at least one track for a context, that layer uses the layer-specific pool instead of the general pool for that context. This allows replacing tracks per layer.

For example, adding files to `LayerOverrides/FrozenChasm/TraderMenu` makes that pool replace the general `TraderMenu` pool in Frozen Chasm without affecting the trader music in any other layer.

Note that some replacement possibilities generally cannot be triggered in normal gameplay without mods or console commands. For example, overriding the thornback combat music in the `GravelLands` layer generally won't trigger because the thornback cannot appear in this layer without mods or console commands. However, should a mod allow the thornback to appear in this layer, the combat music replacement would trigger as anticipated.

For these cases, it is generally better to make the replacement under the top level `<MusicContext>` directory for the mod instead of under a particular `LayerOverrides/<Layer>` directory.

## Layers

Use these exact directory names for `<Layer>` under `LayerOverrides`:

| Directory           | Level                                                                                                            |
| :------------------ | :--------------------------------------------------------------------------------------------------------------- |
| `Tutorial`          | Tutorial levels. Tutorial levels have special treatment for audio and not all replacements may play as expected. |
| `GravelLands`       | The first layer.                                                                                                 |
| `DeeperGravelLands` | The second layer.                                                                                                |
| `DriedDesert`       | The third layer.                                                                                                 |
| `Wasteland`         | The fourth layer.                                                                                                |
| `OvergrownDepths`   | The fifth layer.                                                                                                 |
| `FrozenChasm`       | The sixth layer.                                                                                                 |
| `FungalPools`       | The seventh layer.                                                                                               |
| `CrystallineHollow` | The eighth layer.                                                                                                |
| `GeothermalVents`   | The ninth layer.                                                                                                 |
| `WhereWeMustReach`  | The tenth layer.                                                                                                 |
| `CrimsonAscent`     | The eleventh layer. Note that the environment music for this layer is treated specially, described below.        |
| `LabEscape`         | The lab escape sequence. Note that the environment music for this layer is treated specially, described below.   |

Note that the `CrimsonAscent` and the `LabEscape` overrides for `Environment` are ignored. The environment music for these are customized as described in [Replacing the Crimson Ascent Music](#replacing-the-crimson-ascent-music) and [Replacing the Lab Escape Music](#replacing-the-lab-escape-music).

## Multiple Music Mods

Multiple music mod directories may coexist under `config/CustomizableOST`:

```text
config/CustomizableOST/
├── MySoundtrack/
│   └── ...
└── AnotherSoundtrack/
    └── ...
```

The tracks from both sources are merged into the corresponding pools. This allows separate music packs to contribute to the overall OST customization.

## Replacing the Crimson Ascent Music

In Casualties Unknown, the music played during the Crimson Ascent layer behaves differently than the environment music for other layers.

This layer uses a concept known as _vertical layering_ to fade through four overlay tracks as the player progresses upward. Each of these tracks are the exact same length, and are all started simultaneously when the player starts the layer. Initially, the volume on the first track is set to 100% and the volume for the other tracks is set to 0%.

When the player reaches a certain height, the volume on the current track fades down to 0% as the volume on the next track fades to 100%.

This requires special consideration when customizing the music for this layer.

### Making the Replacement

To define Crimson Ascent tracks, use the following directories in the **root** directory of the music mod (**not** in the `/LayerOverrides/CrimsonAscent` directory).

| Directory  | Description                                                   |
| ---------- | ------------------------------------------------------------- |
| `/Ascent1` | The initial track that plays with the first 30% of the climb. |
| `/Ascent2` | The track that plays between 30% and 60% of the climb.        |
| `/Ascent3` | The track that plays between 60% and 90% of the climb.        |
| `/Ascent4` | The track that plays in the last 10% of the climb.            |

Only one track per directory is supported. Supporting permutations with vertically layered tracks may be overly challenging for OST developers.

Multiple individual OST mods may not simultaneously override the Crimson Ascent music. Only the first OST mod to define a replacement is selected.

If a replacement is not defined, the music from the base game is used instead. If overriding the Crimson Ascent music, ensure a track is provided for each of `/Ascent1`, `/Ascent2`, `/Ascent3`, and `/Ascent4`. Otherwise, the transitions may be jarring to the player.

Note that this is only applies to the layer's environment music. For other custom contexts, `/LayerOverrides/CrimsonAscent/<context to replace>` is still supported.

### Recommended Approach for Crimson Ascent Music

There are a few general approaches for customizing the soundtrack for this layer.

1. Use the exact same audio clip for all four tracks. This does not allow the music to change as the player progresses, but it avoids dissimilar tracks from having jarring transitions.
2. Use tracks that are similar to one another and blend over each other well. As an example, use four simple piano pieces that have similar composition. The transition may be jarring, but if selected correctly, the music pieces may blend nicely with one another.
3. Create or choose tracks that support vertical layering. Some software and online tools may support _stem separation_ to separate the individual instruments from a track. This can be used to define different versions of the same song that add or remove instruments as the player climbs.

## Replacing the Lab Escape Music

The lab escape music uses _vertical layering_ similar to the Crimson Ascent music.

To define Escape tracks, use the following directories in the **root** directory of the music mod (**not** in the `/LayerOverrides/LabEscape` directory).

| Directory       | Description                                              |
| --------------- | -------------------------------------------------------- |
| `/Escape`       | The primary music that plays during the escape sequence. |
| `/EscapeCombat` | The track that is played while in combat.                |

The Escape sequence layers its tracks as the player goes into and out of combat.

If a replacement is not defined, the music from the base game is used instead. If overriding the Escape music, ensure a track is provided for each of `/Escape` and `/EscapeCombat`. Otherwise, the transitions may be jarring to the player.

Note that this is only applies to the layer's environment and combat music. For other custom contexts, `/LayerOverrides/LabEscape/<context to replace>` is still supported. However, many of these drones may not trigger as expected since the player does not lose energy and regains stamina much faster during the escape sequence.

## Mod Compatibility

Customizable OST has not yet been tested with mods that add custom layers. It should generally be compatible, but it currently will not support OST replacements for new layers.

Customizable OST has not yet been tested with mods that fundamentally alter world generation such as those that stitch layers together without a loading screen. Track replacements may not occur or may be incorrect.
