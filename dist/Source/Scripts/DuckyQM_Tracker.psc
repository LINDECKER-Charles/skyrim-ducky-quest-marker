; Ducky Quest Markers
; Copyright (C) 2026 LINDECKER Charles
;
; This program is free software: you can redistribute it and/or modify it under the terms of the GNU General
; Public License as published by the Free Software Foundation, either version 3 of the License, or (at your
; option) any later version. This program is distributed in the hope that it will be useful, but WITHOUT ANY
; WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
; GNU General Public License for more details: <https://www.gnu.org/licenses/>.

Scriptname DuckyQM_Tracker extends Quest
{Knows which ducks are found, runs the duck quests ticked in the MCM and applies its two options on the quest of World of Ducky.}

; A duck found stays found: it may be dropped, stored or displayed later. Every choice made in the MCM is only
; recorded; OnUpdate, which the engine never runs while a menu is open, brings the quests in line with the choices and
; the ducks found. That pass can run at any time and as often as needed: it only changes what differs.
;
; Nothing of World of Ducky is edited. Its quest holds each duck in an alias flagged as quest object, which is what
; locks the ducks in the inventory: emptying the alias of a duck already collected unlocks it, filling it locks it
; again. World of Ducky counts its ducks without those aliases, so its rewards are unaffected.
;
; Every property is set by the generator. Ducks, FoundMarkers, TaleAliases and Places are parallel arrays, four ducks
; per quest in the order of ThemeQuests. A save keeps the values it first got: they must not change between releases,
; so the version lives in Version().

Quest Property DuckyTale Auto
{Quest of World of Ducky.}

GlobalVariable Property DuckyCount Auto
{Number of ducks found, as counted by World of Ducky.}

Quest[] Property ThemeQuests Auto
ObjectReference[] Property Ducks Auto

ObjectReference[] Property FoundMarkers Auto
{Marker World of Ducky disables when the duck is picked up for the first time.}

Int[] Property TaleAliases Auto
{Alias of each duck in DuckyTale.}

Location[] Property Places Auto
Message Property WelcomeMessage Auto

; Choices made in the MCM.
Bool questsEnabled = True
Bool ducksUnlocked
Bool taleHidden
Bool[] wanted

; State.
Bool[] found
Bool[] freed
Bool taleObjectiveHidden
Bool welcomed
Bool scanPending
Int taleTries
Bool busy

; Texts of the MCM, read outside the menu: each comes from a native call that may wait for the next frame.
String[] questNames
String[] duckNames
String[] placeNames
Bool ready

Event OnInit()
	If !found
		wanted = new Bool[11]
		found = new Bool[44]
		freed = new Bool[44]
		questNames = new String[11]
		duckNames = new String[44]
		placeNames = new String[44]
	EndIf
	scanPending = True
	RegisterForSingleUpdate(5.0)
EndEvent

; Called by DuckyQM_PlayerAlias on every save load. The names are read again: World of Ducky may have been translated.
Function OnGameLoaded()
	busy = False
	scanPending = True
	RegisterForSingleUpdate(5.0)
EndFunction

; Called by DuckyQM_DuckAlias. The delay lets World of Ducky start its own quest on the first duck. A duck unlocked
; earlier and picked up again may have to be locked again.
Function OnDuckTaken(Int aiDuck)
	If !found[aiDuck]
		found[aiDuck] = True
		taleTries = 10
		RegisterForSingleUpdate(1.0)
	ElseIf freed[aiDuck]
		RegisterForSingleUpdate(1.0)
	EndIf
EndFunction

Event OnUpdate()
	If busy
		RegisterForSingleUpdate(1.0)
		Return
	EndIf
	busy = True
	If scanPending
		scanPending = False
		ReadNames()
		ScanDucks()
		ready = True
	EndIf

	Int theme = 0
	While theme < ThemeQuests.Length
		ApplyTheme(theme)
		theme += 1
	EndWhile
	ApplyTaleOptions()

	If !welcomed
		Welcome()
	EndIf
	busy = False
EndEvent

; Points to the MCM once. The introduction of a new game hides the HUD and disables the menus: the message waits.
Function Welcome()
	If TotalFound() == found.Length || AnyQuestWanted()
		welcomed = True
	ElseIf Game.IsMenuControlsEnabled()
		welcomed = True
		WelcomeMessage.Show()
	Else
		RegisterForSingleUpdate(10.0)
	EndIf
EndFunction

; Version of the mod, checked against the generator by the build.
String Function Version()
	Return "1.0.0"
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Ducks

; Finds the ducks collected before this mod was installed.
Function ScanDucks()
	Bool[] disabled = new Bool[44]
	Int disabledCount = 0
	Int i = 0
	While i < FoundMarkers.Length
		If FoundMarkers[i] && FoundMarkers[i].IsDisabled()
			disabled[i] = True
			disabledCount += 1
		EndIf
		i += 1
	EndWhile

	; World of Ducky disables one marker per duck it counts. More markers disabled than ducks counted: another mod
	; disabled them, they tell nothing.
	Bool markersReliable = disabledCount <= DuckyCount.GetValueInt()
	Bool taleCompleted = DuckyTale && DuckyTale.IsCompleted()
	Actor player = Game.GetPlayer()
	i = 0
	While i < Ducks.Length
		If !found[i]
			If taleCompleted || (markersReliable && disabled[i])
				found[i] = True
			ElseIf Ducks[i] && player.GetItemCount(Ducks[i].GetBaseObject()) > 0
				found[i] = True
			EndIf
		EndIf
		i += 1
	EndWhile
EndFunction

Function ReadNames()
	Int i = 0
	While i < ThemeQuests.Length
		questNames[i] = ThemeQuests[i].GetName()
		i += 1
	EndWhile
	i = 0
	While i < Ducks.Length
		If Ducks[i]
			duckNames[i] = Ducks[i].GetBaseObject().GetName()
		EndIf
		If Places[i]
			placeNames[i] = Places[i].GetName()
		EndIf
		i += 1
	EndWhile
EndFunction

Int Function DucksPerQuest()
	Return 4
EndFunction

Bool Function IsFound(Int aiDuck)
	Return found[aiDuck]
EndFunction

Int Function FoundIn(Int aiTheme)
	Int count = 0
	Int i = aiTheme * DucksPerQuest()
	Int end = i + DucksPerQuest()
	While i < end
		If found[i]
			count += 1
		EndIf
		i += 1
	EndWhile
	Return count
EndFunction

Int Function TotalFound()
	Int count = 0
	Int i = 0
	While i < found.Length
		If found[i]
			count += 1
		EndIf
		i += 1
	EndWhile
	Return count
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Duck quests

; Objective of a duck in its quest: 10, 20, 30 and 40.
Int Function ObjectiveOf(Int aiDuck)
	Return (aiDuck % DucksPerQuest() + 1) * 10
EndFunction

Function ApplyTheme(Int aiTheme)
	Quest themeQuest = ThemeQuests[aiTheme]
	If themeQuest.IsCompleted()
		Return
	EndIf

	Bool shown = questsEnabled && wanted[aiTheme]
	If themeQuest.IsRunning()
		If shown
			UpdateQuest(themeQuest, aiTheme)
		Else
			HideQuest(themeQuest, aiTheme)
		EndIf
	ElseIf shown && FoundIn(aiTheme) < DucksPerQuest()
		StartQuest(themeQuest, aiTheme)
	EndIf
EndFunction

; Start resets the stages and objectives left by an earlier run: the duck quests are not Run Once.
Function StartQuest(Quest akQuest, Int aiTheme)
	Int tries = 0
	While akQuest.IsStopping() && tries < 50
		Utility.Wait(0.1)
		tries += 1
	EndWhile
	If !akQuest.Start()
		Return
	EndIf

	akQuest.SetStage(10)
	Int i = aiTheme * DucksPerQuest()
	Int end = i + DucksPerQuest()
	While i < end
		akQuest.SetObjectiveDisplayed(ObjectiveOf(i))
		i += 1
	EndWhile
	akQuest.SetActive()
	UpdateQuest(akQuest, aiTheme)
EndFunction

Function UpdateQuest(Quest akQuest, Int aiTheme)
	Int i = aiTheme * DucksPerQuest()
	Int end = i + DucksPerQuest()
	While i < end
		If found[i] && !akQuest.IsObjectiveCompleted(ObjectiveOf(i))
			akQuest.SetObjectiveCompleted(ObjectiveOf(i))
		EndIf
		i += 1
	EndWhile
	If FoundIn(aiTheme) == DucksPerQuest()
		akQuest.SetStage(100)
		akQuest.Stop()
	EndIf
EndFunction

; The objectives are hidden first: a quest stopped before its completion must leave nothing in the journal.
Function HideQuest(Quest akQuest, Int aiTheme)
	akQuest.SetActive(False)
	Int i = aiTheme * DucksPerQuest()
	Int end = i + DucksPerQuest()
	While i < end
		akQuest.SetObjectiveDisplayed(ObjectiveOf(i), False)
		i += 1
	EndWhile
	akQuest.Stop()
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Quest of World of Ducky

; Only the aliases of ducks already found are emptied: the others carry the original markers. Once all ducks are found,
; World of Ducky stops its quest, which empties them all.
Function ApplyTaleOptions()
	If !DuckyTale
		Return
	EndIf
	If !DuckyTale.IsRunning()
		; The first duck starts that quest, which takes a while when many scripts run.
		If taleTries > 0 && !DuckyTale.IsCompleted()
			taleTries -= 1
			RegisterForSingleUpdate(2.0)
		EndIf
		Return
	EndIf
	taleTries = 0

	; Read once: the MCM may change it during the loop, and schedules another pass when it does.
	Bool unlock = ducksUnlocked
	Int i = 0
	While i < Ducks.Length
		If found[i] && Ducks[i] && freed[i] != unlock
			ApplyLock(i, unlock)
		EndIf
		i += 1
	EndWhile

	If taleHidden && DuckyTale.IsObjectiveDisplayed(0)
		DuckyTale.SetObjectiveDisplayed(0, False)
		taleObjectiveHidden = True
	ElseIf !taleHidden && taleObjectiveHidden
		DuckyTale.SetObjectiveDisplayed(0, True, True)
		taleObjectiveHidden = False
	EndIf
EndFunction

; A duck left somewhere is only locked again once picked up: its alias would put the original marker back on it.
Function ApplyLock(Int aiDuck, Bool abUnlock)
	If !abUnlock && Game.GetPlayer().GetItemCount(Ducks[aiDuck].GetBaseObject()) == 0
		Return
	EndIf

	ReferenceAlias lock = DuckyTale.GetAlias(TaleAliases[aiDuck]) As ReferenceAlias
	If lock
		If abUnlock
			lock.Clear()
		Else
			lock.ForceRefTo(Ducks[aiDuck])
		EndIf
	EndIf
	freed[aiDuck] = abUnlock
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; MCM

; Whether the ducks were counted and the names read at least once.
Bool Function IsReady()
	Return ready
EndFunction

String[] Function QuestTitles()
	Return questNames
EndFunction

String[] Function DuckTitles()
	Return duckNames
EndFunction

String[] Function PlaceTitles()
	Return placeNames
EndFunction

Bool Function QuestsShown()
	Return questsEnabled
EndFunction

Function ShowQuests(Bool abShow)
	questsEnabled = abShow
	ApplySoon()
EndFunction

Bool Function IsQuestWanted(Int aiTheme)
	Return wanted[aiTheme]
EndFunction

Bool Function AnyQuestWanted()
	Return wanted.Find(True) >= 0
EndFunction

Function WantQuest(Int aiTheme, Bool abWanted)
	wanted[aiTheme] = abWanted
	ApplySoon()
EndFunction

Function WantAllQuests(Bool abWanted)
	Int i = 0
	While i < wanted.Length
		wanted[i] = abWanted
		i += 1
	EndWhile
	ApplySoon()
EndFunction

Bool Function AreDucksUnlocked()
	Return ducksUnlocked
EndFunction

Function UnlockDucks(Bool abUnlock)
	ducksUnlocked = abUnlock
	ApplySoon()
EndFunction

Bool Function IsTaleHidden()
	Return taleHidden
EndFunction

Function HideTale(Bool abHide)
	taleHidden = abHide
	ApplySoon()
EndFunction

; Runs once the menu is closed. A scan still pending stays pending and runs with it.
Function ApplySoon()
	RegisterForSingleUpdate(0.1)
EndFunction
