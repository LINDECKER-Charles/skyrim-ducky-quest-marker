; Ducky Quest Markers
; Copyright (C) 2026 LINDECKER Charles
;
; This program is free software: you can redistribute it and/or modify it under the terms of the GNU General
; Public License as published by the Free Software Foundation, either version 3 of the License, or (at your
; option) any later version. This program is distributed in the hope that it will be useful, but WITHOUT ANY
; WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
; GNU General Public License for more details: <https://www.gnu.org/licenses/>.

Scriptname DuckyQM_DuckAlias extends ReferenceAlias
{One per duck of the tracker quest: tells DuckyQM_Tracker when its duck is picked up.}

; Position of the duck in the arrays of DuckyQM_Tracker.
Int Property Index Auto

Event OnContainerChanged(ObjectReference akNewContainer, ObjectReference akOldContainer)
	If akNewContainer
		(GetOwningQuest() As DuckyQM_Tracker).OnDuckTaken(Index)
	EndIf
EndEvent
