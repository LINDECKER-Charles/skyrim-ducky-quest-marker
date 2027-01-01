# How Ducky Quest Markers works

For contributors. The player-facing description is in the [README](../README.md), the reasons behind the choices in
[DESIGN.md](DESIGN.md) (in French). Paths are relative to the repository root.

## What is shipped

`dist/` is the mod folder, identical in the archive and in MO2 (`src/DuckyQuestMarkers/ModLayout.cs`).

| File | Role |
|---|---|
| `DuckyQuestMarkers.esp` | generated plugin, light and localized: 13 quests and one message, no override |
| `Strings/*` | quest texts, one set of tables per language of the game |
| `Interface/translations/*` | menu texts, same languages |
| `Scripts/*.pex`, `Source/Scripts/*` | the 4 scripts, their sources and the license |

Masters: `Skyrim.esm`, `Dawnguard.esm` (the name of one place) and `World of Ducky.esp`.

## Records

| FormID | Record | Content |
|---|---|---|
| `0x800` | `DuckyQM_TrackerQuest` | always running, script `DuckyQM_Tracker`. Alias 0 is the player, aliases 1 to 44 the ducks; each carries a script that reports its event |
| `0x801` | `DuckyQM_MenuQuest` | the SkyUI menu |
| `0x802` | `DuckyQM_WelcomeMessage` | points to the menu once |
| `0x810` to `0x81A` | `DuckyQM_Quest_<Theme>` | the 11 duck quests: 4 objectives (10, 20, 30, 40), stage 10 to start, stage 100 to complete |

These FormIDs, and the order of `data/ducks.csv`, are stored in saves: they never change between releases.

A duck quest has 8 aliases: `Duck1` to `Duck4`, forced on the placed ducks, and `Place1` to `Place4`, on locations. An
objective reads `Find <Alias=Duck1> in <Alias=Place1>`, so the journal shows the names of the installed plugins. None
of these aliases is a *quest object*: the mod never adds a lock.

## What World of Ducky does

Each placed duck has a script with a marker. On the first pick-up it disables that marker and adds one to a global;
the first duck starts the quest, the last one completes it. The quest holds the 44 ducks in aliases flagged *quest
object*, which locks them in the inventory and feeds its single objective.

`DuckyQM_Tracker` reads that state and never writes to it, except for the two options:

- **Found**: the duck's marker is disabled, or the duck is in the inventory, or the quest is completed. From then on
  the duck is found for good, whatever happens to it. Markers are trusted only if no more of them are disabled than
  World of Ducky counted: beyond that, another mod disabled them.
- **Unlock**: `Clear()` on the aliases of the ducks already found; `ForceRefTo()` to lock them again, only
  for a duck the player carries: filled for a duck left at home, the alias would put the original marker back on it. The
  aliases of the ducks still to find stay, for the original markers.
- **Hide the original markers**: hides the objective of its quest. The journal only lists quests with a displayed
  objective, so the quest leaves it too.

## One pass for everything

Menu choices and pick-ups only record a fact and ask for an update. `OnUpdate`, which the engine does not run while a
menu is open, then compares each quest with what it should be and changes what differs. It can run at any time, in any
order, as often as needed.

A quest unticked is stopped after its objectives are hidden. Ticked again, it starts afresh, and the ducks found in
the meantime are completed at once.

The menu only reads values computed outside it, names included: native calls made while a menu is open wait for the
next frame, and a page of 44 lines would open slowly.

## Build and verification

```
dotnet run --project src/DuckyQuestMarkers -- build
```

1. `Ducks/` reads `data/ducks.csv` and resolves each line in the installed `World of Ducky.esp`: placed reference,
   alias, marker.
2. `Generation/` writes the plugin and its text tables to `work/build/`.
3. `Papyrus/` compiles the scripts, or takes those of `dist/` when they come from the current sources: the compiler
   never produces the same bytes twice.
4. `Verification/` reads the folder back from disk and compares it with the table, the texts, the sources and every
   installed `World of Ducky.esp`, translations included.
5. Only a folder that passes replaces `dist/`, with its report, [verification.md](verification.md).

`package` and `deploy` verify `dist/` again first. `package --from-dist`, for a machine without the game, only accepts
the files listed in the committed report.

The tests need neither the game nor World of Ducky: they build a small equivalent of both, then break one file at a
time and expect the matching check, and only that one, to fail.

Nothing here runs the game: behaviour in game is checked by hand.
