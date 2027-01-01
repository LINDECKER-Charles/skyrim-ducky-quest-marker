#!/usr/bin/env python3
# Ducky Quest Markers
# Copyright (C) 2026 LINDECKER Charles
# SPDX-License-Identifier: GPL-3.0-or-later
"""Regenerate every image of docs/images/ from the installed Skyrim Special Edition and World of Ducky.

Usage (from anywhere; -I because the scripts parse files of the game and of the mod):
    python -I tools/visuals/build.py --game DIR --ducky DIR [--keep]

1. GameAssets (C# + Mutagen) reads both, read-only, into work/game-assets/ (gitignored): terrain, map markers, places
   and models of the ducks, interface files, and the game textures the ducks wear.
2. duck.py renders the 44 ducks, cached in work/game-assets/renders/.
3. render.py composes the logo and the visuals, illustrations.py the illustration-*.png.
Only the rendered PNGs leave work/.
"""
import argparse
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import duck  # noqa: E402
import illustrations  # noqa: E402
import render  # noqa: E402
from data import ROOT, Mod  # noqa: E402
from game import ARCHIVE_PATTERNS, Game  # noqa: E402

PROJECT = ROOT / "tools/visuals/GameAssets"
ASSETS = ROOT / "work/game-assets"


def extract(game_dir, ducky):
    dotnet = shutil.which("dotnet", path=os.environ.get("DOTNET_ROOT")) or shutil.which("dotnet")
    if dotnet is None:
        sys.exit("dotnet not found: the .NET SDK of global.json is needed to read the game files")
    env = {**os.environ, "DOTNET_CLI_TELEMETRY_OPTOUT": "1"}
    subprocess.run([dotnet, "build", str(PROJECT), "-c", "Release", "-v", "quiet", "--nologo"], check=True, env=env)

    def run(command, out, *args):
        subprocess.run([dotnet, "run", "--no-build", "--project", str(PROJECT), "-c", "Release", "--", command,
                        "--game", str(game_dir), "--out", str(out), *args], check=True, env=env)

    run("world", ASSETS / "world")
    run("ducks", ASSETS / "ducks", "--ducky", str(ducky))
    worn = {name.replace("\\", "/").lower() for d in Mod(ASSETS).ducks for name in duck.texture_names(ducky / d.model)}
    worn = sorted(name for name in worn if not (ducky / name).is_file())
    run("extract", ASSETS, *ARCHIVE_PATTERNS, *(f"^{re.escape(name)}$" for name in worn))


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--game", type=Path, required=True, help="Skyrim Special Edition folder")
    ap.add_argument("--ducky", type=Path, required=True, help="World of Ducky folder (holds World of Ducky.esp)")
    ap.add_argument("--keep", action="store_true", help="reuse work/game-assets/ instead of reading the files again")
    args = ap.parse_args()
    if not args.keep:
        if ASSETS.exists():
            shutil.rmtree(ASSETS)
        extract(args.game, args.ducky)
    game, mod = Game(ASSETS), Mod(ASSETS)
    checked = mod.check_positions(game.world["mapMarkers"])
    print(f"positions: {checked} ducks checked against the map marker of their place")
    ducks = render.Flock(mod, [args.ducky, ASSETS], ASSETS / "renders")
    render.main(game, mod, ducks)
    illustrations.main(game, mod)


if __name__ == "__main__":
    main()
