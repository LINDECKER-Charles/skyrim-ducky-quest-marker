# Ducky Quest Markers
# Copyright (C) 2026 LINDECKER Charles
# SPDX-License-Identifier: GPL-3.0-or-later
"""The mod as its sources describe it: data/ducks.csv, data/texts/english.json and the Papyrus scripts.

Everything the images say comes from here. The places of the ducks come from work/game-assets/ducks/ducks.json, read
from World of Ducky.esp by GameAssets and checked against ducks.csv.
"""
import csv
import json
import math
import re
from dataclasses import dataclass
from functools import cached_property
from pathlib import Path

from game import CELL

ROOT = Path(__file__).resolve().parents[2]
DUCKS, QUESTS, PER_QUEST = 44, 11, 4
NEAR = 7  # cells: a duck stands at most this far from the map marker of its place


@dataclass(frozen=True)
class Duck:
    index: int
    theme: int
    name: str
    place: str
    objective: str
    model: str  # path in World of Ducky
    x: float  # position on the world map: the duck, or the door that leads to it
    y: float


@dataclass(frozen=True)
class Theme:
    key: str
    title: str
    started: str


class Mod:
    def __init__(self, assets):
        self.texts = json.loads((ROOT / "data/texts/english.json").read_text(encoding="utf-8"))
        with open(ROOT / "data/ducks.csv", encoding="utf-8", newline="") as fh:
            rows = list(csv.DictReader(fh))
        placed = {d["ref"]: d for d in json.loads((Path(assets) / "ducks/ducks.json").read_text(encoding="utf-8"))}
        keys = list(dict.fromkeys(r["theme"] for r in rows))
        if (len(rows), len(keys), set(placed)) != (DUCKS, QUESTS, {r["duck_ref"] for r in rows}):
            raise SystemExit("ducks.csv and World of Ducky.esp do not hold the same 44 ducks in 11 quests")
        if [(r["theme"], r["slot"]) for r in rows] != [(k, str(s + 1)) for k in keys for s in range(PER_QUEST)]:
            raise SystemExit("ducks.csv is not sorted by quest and slot")
        self.themes = [Theme(k, self.texts["themes"][k]["title"], self.texts["themes"][k]["started"]) for k in keys]
        self.ducks = []
        for i, r in enumerate(rows):
            d = placed[r["duck_ref"]]
            if d["name"] != r["name"]:
                raise SystemExit(f"{r['duck_ref']}: {r['name']} in ducks.csv, {d['name']} in World of Ducky.esp")
            objective = self.texts["objectives"][r["place_kind"]].format(duck=r["name"], place=r["place_name"])
            self.ducks.append(Duck(i, i // PER_QUEST, r["name"], r["place_name"], objective,
                                   d["model"], d["x"], d["y"]))

    def quest(self, theme):
        return self.ducks[theme * PER_QUEST:(theme + 1) * PER_QUEST]

    def named(self, name):
        return next(d for d in self.ducks if d.name == name)

    def check_positions(self, markers):
        """Ducks near a place that has a map marker must stand near that marker: a wrong door or axis shows up."""
        by_name = {m["name"]: m for m in markers}
        known = [(d, by_name[d.place]) for d in self.ducks if d.place in by_name]
        for d, m in known:
            cells = math.hypot(d.x - m["x"], d.y - m["y"]) / CELL
            if cells > NEAR:
                raise SystemExit(f"{d.name} is {cells:.1f} cells away from {d.place}")
        return len(known)

    # ------------------------------------------------------------ scripts
    @cached_property
    def config_psc(self):
        return (ROOT / "src/Papyrus/DuckyQM_Config.psc").read_text(encoding="utf-8-sig")

    @cached_property
    def name(self):
        return re.search(r'ModName = "([^"]+)"', self.config_psc)[1]

    @cached_property
    def version(self):
        """What Version() of the tracker returns: the "Version" row of the MCM shows it."""
        tracker = (ROOT / "src/Papyrus/DuckyQM_Tracker.psc").read_text(encoding="utf-8-sig")
        return re.search(r'String Function Version\(\)\s+Return "([^"]+)"', tracker)[1]

    def menu(self, key):
        """English text of the menu entry $DQM_<key>, which the script must use."""
        if f'"$DQM_{key}"' not in self.config_psc:
            raise SystemExit(f"$DQM_{key} is no longer used by DuckyQM_Config.psc")
        return self.texts["menu"][key]


# One save, shown by every illustration: the ducks around Whiterun are found, two quests are ticked in the MCM.
FOUND = ("Battlebucky", "Graymucky", "Blady", "Wereducky", "Ducky", "Staggy", "Lumberjucky", "Psiducky")
TICKED = ("clans", "hunters", "wilds")
TRACKED = "clans"  # quest open in the journal
STANDING_AT = "Staggy"  # the last duck found: the compass is read from there


class Scenario:
    """What the save above gives on screen, by the rules of DuckyQM_Tracker."""

    def __init__(self, mod):
        keys = [t.key for t in mod.themes]
        self.found = {mod.named(n).index for n in FOUND}
        self.ticked = {keys.index(k) for k in TICKED}
        self.tracked = keys.index(TRACKED)
        self.count = [sum(d.index in self.found for d in mod.quest(t)) for t in range(QUESTS)]
        self.completed = {t for t in range(QUESTS) if self.count[t] == PER_QUEST}
        self.running = sorted(self.ticked - self.completed)
        self.marked = [d for d in mod.ducks if d.theme in self.running and d.index not in self.found]
        self.standing = mod.named(STANDING_AT)
        if (self.tracked not in self.running or not 0 < self.count[self.tracked] or not self.completed
                or self.standing.index not in self.found
                or len(self.marked) != PER_QUEST * len(self.running) - sum(self.count[t] for t in self.running)):
            raise SystemExit("the scenario of the illustrations contradicts itself")
