<p align="center"><img src="docs/images/banner.png" alt="Ducky Quest Markers: journal quests and markers for the 44 ducks of World of Ducky" width="100%"></p>

# <img src="docs/images/logo.png" alt="" width="48" align="top"> Ducky Quest Markers

**English** | [Français](README.fr.md)

[![License: GPL-3.0-or-later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)

Journal quests for [World of Ducky](https://www.nexusmods.com/skyrimspecialedition/mods/144138) by treboy, for Skyrim
Special Edition. The 44 collectible ducks are split into 11 quests of 4 ducks, by theme. Tick a quest in the menu: it
enters your journal, with a map and compass marker on each duck still to find.

> **Version 0.1.0, not yet tested in game.** Its files are checked, its behaviour in a playthrough is not. Keep a save from
> before the installation. Version 1.0.0 will follow those tests.

## Features

- 11 quests of 4 ducks, each shown or hidden on its own.
- One objective and one marker per duck. Both go as soon as you pick the duck up.
- No-quest mode: one switch takes every unfinished quest of this mod out of the journal. Ducks are still counted.
- A page listing the 44 ducks, each with the place where it waits or *Found*.
- Option, off by default: the ducks you have collected can leave your inventory.
- Option, off by default: hide the markers of World of Ducky's own quest, which marks all the ducks at once.
- Works on a save in progress: the ducks already collected are recognised.

<p align="center"><img src="docs/images/ducks-by-quest.png" alt="The 11 quests and their four ducks" width="100%"></p>

## Requirements

- Skyrim Special Edition or Anniversary Edition.
- [World of Ducky](https://www.nexusmods.com/skyrimspecialedition/mods/144138).
- [SKSE64](https://www.nexusmods.com/skyrimspecialedition/mods/30379) and
  [SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604).

The plugin is light (ESL flag): it takes no regular plugin slot.

## Installation

1. Install World of Ducky, then the archive of the [latest release](https://github.com/LINDECKER-Charles/skyrim-ducky-quest-marker/releases/latest), with
   MO2 or Vortex.
2. Enable `DuckyQuestMarkers.esp` and load it **after** `World of Ducky.esp`, its master. LOOT sorts it that way.
3. In game, open the mod configuration menu, **Ducky Quest Markers**, and tick the quests you want.

No quest is ticked at first. A few seconds after the first load, or once the introduction of a new game gives you the controls, a
message points to the menu.

## The menu

Changes apply when you close the menu. They are saved with your game.

| Quests page | Effect |
|---|---|
| Quests and markers | On by default. Off: no-quest mode, every unfinished quest of this mod leaves the journal. Your ticks are kept. |
| Show every quest, Hide every quest | Ticks or unticks the 11 quests. |
| Collected ducks can be removed | Off by default. World of Ducky locks the ducks in your inventory until all are found. On: drop, store or display the ones you have. Off again: the ones you carry are locked, the others once you pick them up. |
| Hide the original markers | Off by default. Takes World of Ducky's quest out of the journal, so that only the quests ticked here show markers. |
| Quests shown | One box per quest, with its count. A finished quest reads *Completed*. |

The **Ducks** page lists the 44 ducks by quest. A duck still to find shows the place where it waits, or a
well-known place nearby.

## Languages

- The names of the ducks come from the World of Ducky you installed, translation included.
- The names of the places come from the game, in its language.
- The texts of this mod are in English and French. The other languages of the game get the English ones.

To add one: [CONTRIBUTING](.github/CONTRIBUTING.md).

## Compatibility

- **World of Ducky is not edited**: no record of it, nor of the game, is overridden. Its count and its rewards stay its
  own.
- **Translations of World of Ducky** are compatible as long as they keep its FormIDs.
- **Mods that replace its quest** (the "Remix" patch for Legacy of the Dragonborn): a duck then counts as found once
  it has been in your inventory. Not tested in game.

## Limitations

- The compass shows at most 16 quest markers at once, an engine limit; the map shows them all. Four quests at a time fit.
- A duck already collected and then lost before this mod was installed can count as still to find if another mod
  disabled the markers of World of Ducky.
- While *Hide the original markers* is on, World of Ducky's quest is not in the journal. If it is still on when you find
  the last duck, that quest will not appear among the completed ones. The collection and its rewards do not change.
- As with any mod that has scripts, uninstalling in the middle of a playthrough is not recommended. If you do, turn
  *Collected ducks can be removed* off first.

## Troubleshooting

1. The menu says it is counting the ducks: close it and come back a few seconds later.
2. A quest is ticked but shows no marker: open the journal and check that the quest is active.
3. The menu is missing: SkyUI or SKSE is not running.
4. Otherwise, [open an issue](https://github.com/LINDECKER-Charles/skyrim-ducky-quest-marker/issues/new/choose) with the
   lines of your Papyrus log that contain `DuckyQM`.

## How it works

The plugin adds 13 quests and one message, generated by a C# program built on
[Mutagen](https://github.com/Mutagen-Modding/Mutagen) from [`data/ducks.csv`](data/ducks.csv) and
[`data/texts/`](data/texts), then checked against the installed World of Ducky before it is published in `dist/`. The
four Papyrus scripts are in [`src/Papyrus`](src/Papyrus). Details: [docs/TECHNICAL.md](docs/TECHNICAL.md).

## License and credits

[GPL-3.0-or-later](LICENSE) for this repository. World of Ducky is the work of treboy; none of its files are here. The
pictures show content of Skyrim, of World of Ducky and of the authors of its models: it stays theirs, see
[docs/images/CREDITS.md](docs/images/CREDITS.md).
