# Image credits

The images of this folder are rendered by [`tools/visuals/`](../../tools/visuals/README.md) from an installed copy of
**The Elder Scrolls V: Skyrim Special Edition**, from **World of Ducky**, and from the data and texts of this
repository. No file of the game or of World of Ducky is stored here, not even converted: what the generator reads stays
in the gitignored `work/`, only the rendered PNGs are versioned.

**The `illustration-*.png` are illustrations, not screenshots.** Each one says so in a corner. They show pieces of the
game's interface laid out around one scenario.

## World of Ducky

[World of Ducky](https://www.nexusmods.com/skyrimspecialedition/mods/144138), created by **treboy**. The ducks of
`logo.png`, `banner.png`, `nexus-cover.png` and `ducks-by-quest.png` are rendered from its meshes (`meshes/Dae/`) and
textures (`textures/Dae/`); the names and positions of the ducks come from `World of Ducky.esp`.

Its `Permissions.txt` credits the authors of the 3D models it uses:

| Model | Author |
|---|---|
| [Rubber duck](https://skfb.ly/6TsSv) | Ikki_3d |
| [Wizard hat](https://skfb.ly/ozxOQ) | Enkarra |
| [Chicken Wing 2](https://skfb.ly/oMuTU) | Andrei Alexandrescu |
| [Dahmer Glasses](https://skfb.ly/ozMWX) | abtinma1382 |
| [FREE Male Fashion Hair collection 02 lowpoly](https://skfb.ly/oVr9P) | Vincent Page |
| [NiehausJ Elf Ear 1](https://skfb.ly/6WMos) | warhawkgamer11 |
| [Rec room Dracula boss no rope](https://skfb.ly/oTJVI) | Romeo rios vr |
| [Neck Tie](https://skfb.ly/6RV6U) | neutralize |
| [Eyepatch](https://skfb.ly/LPGu) | Vladimir E. |
| [Pirate](https://skfb.ly/6Rwot) | Dandelion |
| [Beanie](https://skfb.ly/o8FCt) | oluwaphemi |
| [classic THERMOMETER red](https://skfb.ly/owEYt) | Son.Sinpivong |
| [Bandana](https://skfb.ly/oMvRX) | Gnossiennes |
| [Witch Hat](https://skfb.ly/6uBHY) | Kashif |
| [Hand - Low Poly](https://skfb.ly/6S7Vq) | Enalya |
| [Beast Hunter Character Model](https://skfb.ly/ooJIJ) | RedDevon |
| [Glasses](https://skfb.ly/6Ruqv) | Marius.Eder |
| [Tooth Buddies](https://skfb.ly/ouqNJ) | 321Blender |

## Skyrim Special Edition (ZeniMax Media / Bethesda Softworks)

| Game files | Used for |
|---|---|
| `Skyrim.esm`: landscape heights, water levels, map markers, load doors | relief and coastlines, hold capitals, position of the ducks inside buildings |
| `textures/terrain/tamriel/` (terrain LOD) | colour of the terrain |
| `textures/armor/`, `clothes/`, `weapons/`, `clutter/`, `actors/`, `cubemaps/`, `dlc01/`, `dlc02/` | what the ducks wear and carry (base game, Dawnguard and Dragonborn) |
| `interface/map.swf` | the quest marker and the emblems of the hold capitals |
| `interface/hudmenu.swf`, `interface/quest_journal.swf`, `interface/translate_english.txt` | compass and journal |
| `interface/exported/hudmenu_i2e2.dds` | glow line under the titles |
| `interface/fonts_en.swf` | all the text, rasterized from the glyph outlines of its Futura Condensed faces |

Skyrim, The Elder Scrolls and Bethesda are trademarks of ZeniMax Media Inc. and its affiliates. This project is not
affiliated with them, and none of their logos appears in any image.

**No SkyUI file.** The pages of the configuration menu are a plain panel drawn here in the typefaces of the game.

## Colours

The colours of the quests are derived from the **Okabe-Ito** colour-blind-safe palette (Masataka Okabe and Kei Ito).

## License

The generator (`tools/visuals/`) is under the [GPL-3.0-or-later license](../../LICENSE) of this repository. The PNGs are
**not** under GPL-3.0-or-later as a whole: they show content of Skyrim Special Edition (ZeniMax Media / Bethesda
Softworks), of World of Ducky (treboy) and of the authors listed above, which remains theirs and appears here as
mod-page material. What this repository adds to them (layout, drawn elements) is under GPL-3.0-or-later.
