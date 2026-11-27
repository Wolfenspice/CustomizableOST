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
| `/LastStand`         | The player is in critical condition.                |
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

## Layer Overrides

Layer-independent tracks are used for every layer by default. If a layer-specific directory contains at least one track for a context, that layer uses the layer-specific pool instead of the general pool for that context. This allows replacing tracks per layer.

For example, adding files to `LayerOverrides/FrozenChasm/TraderMenu` makes that pool replace the general `TraderMenu` pool in Frozen Chasm without affecting the trader music in any other layer.

Note that some replacement possibilities generally cannot be triggered in normal gameplay without mods or console commands. For example, overriding the thornback combat music in the `GravelLands` layer generally won't trigger because the thornback cannot appear in this layer without mods or console commands. However, should a mod allow the thornback to appear in this layer, the combat music replacement would trigger as anticipated.

For these cases, it is generally better to make the replacement under the top level `<MusicContext>` directory for the mod instead of under a particular `LayerOverrides/<Layer>` directory.

## Layers

Use these exact directory names for `<Layer>` under `LayerOverrides`:

| Directory           | Level                                                                                                                          |
| :------------------ | :----------------------------------------------------------------------------------------------------------------------------- |
| `Tutorial`          | Tutorial levels. Tutorial levels have special treatment for audio and not all replacements may play as expected.               |
| `GravelLands`       | The first layer.                                                                                                               |
| `DeeperGravelLands` | The second layer.                                                                                                              |
| `DriedDesert`       | The third layer.                                                                                                               |
| `Wasteland`         | The fourth layer.                                                                                                              |
| `OvergrownDepths`   | The fifth layer.                                                                                                               |
| `FrozenChasm`       | The sixth layer.                                                                                                               |
| `FungalPools`       | The seventh layer.                                                                                                             |
| `CrystallineHollow` | The eighth layer.                                                                                                              |
| `GeothermalVents`   | The ninth layer.                                                                                                               |
| `WhereWeMustReach`  | The tenth layer.                                                                                                               |
| `CrimsonAscent`     | The final layer and escape sequence. This is not yet supported, as the game treats the music for this layer differently.       |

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

## Mod Compatibility

Customizable OST has not yet been tested with mods that add custom layers. It should generally be compatible, but it currently will not support OST replacements for new layers.

Customizable OST has not yet been tested with mods that fundamentally alter world generation such as those that stitch layers together without a loading screen. Track replacements may not occur or may be incorrect.

## Future Features

- Improve mod compatibility
- Support ascent and escape music
