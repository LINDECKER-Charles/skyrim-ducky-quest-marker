; Ducky Quest Markers
; Copyright (C) 2026 LINDECKER Charles
;
; This program is free software: you can redistribute it and/or modify it under the terms of the GNU General
; Public License as published by the Free Software Foundation, either version 3 of the License, or (at your
; option) any later version. This program is distributed in the hope that it will be useful, but WITHOUT ANY
; WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
; GNU General Public License for more details: <https://www.gnu.org/licenses/>.

Scriptname DuckyQM_Config extends SKI_ConfigBase
{SkyUI configuration menu: which duck quests are shown, the no-quest mode and the options on World of Ducky.}

; SkyUI shows a page only once OnPageReset returns: the pages only read what DuckyQM_Tracker computed outside the menu.
; The $ texts come from Interface/translations/DuckyQuestMarkers_<language>.txt; the names of the quests, ducks and
; places are already in the language of the game and of World of Ducky.

DuckyQM_Tracker Property Tracker Auto

Int questModeOption
Int trackAllOption
Int trackNoneOption
Int unlockOption
Int hideTaleOption
Int[] questOptions

Int Function GetVersion()
	Return 1
EndFunction

Event OnConfigInit()
	ModName = "Ducky Quest Markers"
	Pages = new String[2]
	Pages[0] = "$DQM_PageQuests"
	Pages[1] = "$DQM_PageDucks"
EndEvent

Event OnPageReset(String a_page)
	questModeOption = -1
	trackAllOption = -1
	trackNoneOption = -1
	unlockOption = -1
	hideTaleOption = -1
	questOptions = new Int[11]
	SetCursorFillMode(TOP_TO_BOTTOM)
	If !Tracker.IsReady()
		AddTextOption("$DQM_NotReady", "", OPTION_FLAG_DISABLED)
	ElseIf a_page == "$DQM_PageDucks"
		ShowDucksPage()
	Else
		ShowQuestsPage()
	EndIf
EndEvent

Function ShowQuestsPage()
	Bool questsShown = Tracker.QuestsShown()
	Int questFlag = OPTION_FLAG_NONE
	If !questsShown
		questFlag = OPTION_FLAG_DISABLED
	EndIf

	AddHeaderOption("$DQM_HeaderQuestMode")
	questModeOption = AddToggleOption("$DQM_QuestMode", questsShown)
	trackAllOption = AddTextOption("$DQM_TrackAll", "", questFlag)
	trackNoneOption = AddTextOption("$DQM_TrackNone", "", questFlag)
	AddEmptyOption()
	AddHeaderOption("$DQM_HeaderTale")
	unlockOption = AddToggleOption("$DQM_Unlock", Tracker.AreDucksUnlocked())
	hideTaleOption = AddToggleOption("$DQM_HideTale", Tracker.IsTaleHidden())
	AddEmptyOption()
	AddHeaderOption("$DQM_HeaderStatus")
	AddTextOption("$DQM_Found", Tracker.TotalFound() + " / 44", OPTION_FLAG_DISABLED)
	AddTextOption("$DQM_Version", Tracker.Version(), OPTION_FLAG_DISABLED)

	SetCursorPosition(1)
	AddHeaderOption("$DQM_HeaderQuests")
	String[] titles = Tracker.QuestTitles()
	Int i = 0
	While i < titles.Length
		Int count = Tracker.FoundIn(i)
		If count == Tracker.DucksPerQuest()
			questOptions[i] = AddTextOption(titles[i], "$DQM_Completed", OPTION_FLAG_DISABLED)
		Else
			questOptions[i] = AddToggleOption(titles[i] + " (" + count + "/" + Tracker.DucksPerQuest() + ")", Tracker.IsQuestWanted(i), questFlag)
		EndIf
		i += 1
	EndWhile
EndFunction

; Six quests in the left column, five in the right one.
Function ShowDucksPage()
	String[] titles = Tracker.QuestTitles()
	String[] ducks = Tracker.DuckTitles()
	String[] places = Tracker.PlaceTitles()
	Int duck = 0
	Int theme = 0
	While theme < titles.Length
		If theme == 6
			SetCursorPosition(1)
		EndIf
		AddHeaderOption(titles[theme])
		Int end = duck + Tracker.DucksPerQuest()
		While duck < end
			If Tracker.IsFound(duck)
				AddTextOption(ducks[duck], "$DQM_FoundState", OPTION_FLAG_DISABLED)
			Else
				AddTextOption(ducks[duck], places[duck])
			EndIf
			duck += 1
		EndWhile
		AddEmptyOption()
		theme += 1
	EndWhile
EndFunction

Event OnOptionHighlight(Int a_option)
	If CurrentPage == "$DQM_PageDucks"
		SetInfoText("$DQM_DuckInfo")
	ElseIf a_option == questModeOption
		SetInfoText("$DQM_QuestModeInfo")
	ElseIf a_option == trackAllOption
		SetInfoText("$DQM_TrackAllInfo")
	ElseIf a_option == trackNoneOption
		SetInfoText("$DQM_TrackNoneInfo")
	ElseIf a_option == unlockOption
		SetInfoText("$DQM_UnlockInfo")
	ElseIf a_option == hideTaleOption
		SetInfoText("$DQM_HideTaleInfo")
	ElseIf questOptions.Find(a_option) >= 0
		SetInfoText("$DQM_QuestInfo")
	EndIf
EndEvent

Event OnOptionSelect(Int a_option)
	If CurrentPage == "$DQM_PageDucks"
		Return
	EndIf

	If a_option == questModeOption
		Tracker.ShowQuests(!Tracker.QuestsShown())
		ForcePageReset()
	ElseIf a_option == trackAllOption
		Tracker.WantAllQuests(True)
		ForcePageReset()
	ElseIf a_option == trackNoneOption
		Tracker.WantAllQuests(False)
		ForcePageReset()
	ElseIf a_option == unlockOption
		Tracker.UnlockDucks(!Tracker.AreDucksUnlocked())
		SetToggleOptionValue(unlockOption, Tracker.AreDucksUnlocked())
	ElseIf a_option == hideTaleOption
		Tracker.HideTale(!Tracker.IsTaleHidden())
		SetToggleOptionValue(hideTaleOption, Tracker.IsTaleHidden())
	Else
		Int theme = questOptions.Find(a_option)
		If theme >= 0
			Tracker.WantQuest(theme, !Tracker.IsQuestWanted(theme))
			SetToggleOptionValue(a_option, Tracker.IsQuestWanted(theme))
		EndIf
	EndIf
EndEvent

Event OnOptionDefault(Int a_option)
	If CurrentPage == "$DQM_PageDucks"
		Return
	EndIf

	If a_option == questModeOption && !Tracker.QuestsShown()
		OnOptionSelect(a_option)
	ElseIf a_option == unlockOption && Tracker.AreDucksUnlocked()
		OnOptionSelect(a_option)
	ElseIf a_option == hideTaleOption && Tracker.IsTaleHidden()
		OnOptionSelect(a_option)
	ElseIf questOptions.Find(a_option) >= 0 && Tracker.IsQuestWanted(questOptions.Find(a_option))
		OnOptionSelect(a_option)
	EndIf
EndEvent
