using DuckyQuestMarkers.Ducks;
using DuckyQuestMarkers.Papyrus;
using DuckyQuestMarkers.Texts;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Strings;
using Noggog;

namespace DuckyQuestMarkers.Generation;

/// <summary>
/// Builds the plugin from the duck table and the texts: a hidden tracker quest, the quest of the menu, and one journal
/// quest per theme. It only adds records: nothing of the game nor of World of Ducky is overridden.
/// </summary>
internal sealed class PluginBuilder(DuckTable table, IReadOnlyList<TrackedDuck> ducks, IReadOnlyDictionary<string, ModTexts> texts)
{
    public const ushort StartedStage = 10;
    public const ushort CompletedStage = 100;

    /// <summary>Header version read by every Special Edition runtime.</summary>
    public const float HeaderVersion = 1.70f;

    /// <summary>Start Game Enabled, with the bit the Creation Kit writes along with it.</summary>
    public const Quest.Flag AlwaysOn = (Quest.Flag)0x11;

    /// <summary>Record version of Special Edition and quest version, as the Creation Kit writes them.</summary>
    public const ushort FormVersion = 44;
    public const byte QuestFormVersion = 255;

    private const byte ThemeQuestPriority = 50;

    /// <summary>Time the welcome notification stays on screen; 2 on those of the game.</summary>
    private const uint WelcomeSeconds = 6;

    /// <summary>Dawnguard is needed by one place name; the game always loads it.</summary>
    public static readonly IReadOnlyList<ModKey> Masters =
        [ModKey.FromFileName("Skyrim.esm"), ModKey.FromFileName("Dawnguard.esm"), WorldOfDucky.PluginKey];

    public static string DuckAlias(int slot) => $"Duck{slot}";

    public static string PlaceAlias(int slot) => $"Place{slot}";

    public static uint DuckAliasId(int slot) => (uint)slot - 1;

    public static uint PlaceAliasId(int slot) => (uint)(slot - 1 + DuckTable.DucksPerTheme);

    /// <summary>Alias of a duck in the tracker quest: 0 is the player.</summary>
    public static uint TrackerAliasId(int duckIndex) => (uint)duckIndex + 1;

    /// <summary>Objective text of a duck, with the tags the journal replaces by the names of its aliases.</summary>
    public static string ObjectiveText(ModTexts texts, DuckEntry duck) =>
        texts.Objectives.For(duck.PlaceKind, Aliases.TextTag(DuckAlias(duck.Slot)), Aliases.TextTag(PlaceAlias(duck.Slot)));

    public SkyrimMod Build()
    {
        var mod = new SkyrimMod(ModInfo.PluginKey, SkyrimRelease.SkyrimSE, HeaderVersion);
        mod.ModHeader.Flags |= SkyrimModHeader.HeaderFlag.Small | SkyrimModHeader.HeaderFlag.Localized;
        mod.ModHeader.Author = ModInfo.Author;
        mod.ModHeader.Description = $"{ModInfo.VersionStamp} journal quests and markers for the 44 ducks of World of Ducky.";
        mod.ModHeader.MasterReferences.SetTo(Masters.Select(m => new MasterReference { Master = m }));

        mod.Quests.Add(TrackerQuest());
        mod.Quests.Add(MenuQuest());
        for (var i = 0; i < table.Themes.Count; i++)
        {
            mod.Quests.Add(ThemeQuest(i));
        }

        mod.Messages.Add(new Message(ModRecords.WelcomeMessage, SkyrimRelease.SkyrimSE)
        {
            EditorID = ModRecords.WelcomeMessageEditorId,
            FormVersion = FormVersion,
            Description = Translated(t => t.Welcome),
            DisplayTime = WelcomeSeconds,

            // Unused by the game, always four bytes in its own messages.
            INAM = new byte[4],
        });
        mod.ModHeader.Stats.NextFormID = ModRecords.All(table).Keys.Max(k => k.ID) + 1;
        return mod;
    }

    private Quest TrackerQuest()
    {
        var quest = NewQuest(ModRecords.TrackerQuest, ModRecords.TrackerQuestEditorId);
        quest.Flags = AlwaysOn;
        quest.Aliases.Add(Aliases.Player());
        for (var i = 0; i < ducks.Count; i++)
        {
            quest.Aliases.Add(Aliases.Reference(TrackerAliasId(i), $"Duck{i + 1:00}", Aliases.Lenient, ducks[i].Entry.Duck));
        }

        quest.NextAliasID = TrackerAliasId(ducks.Count);
        quest.VirtualMachineAdapter = ScriptBindings.Adapter(
            quest.FormKey,
            ScriptBindings.Script(
                ModScripts.Tracker,
                ScriptBindings.Object(ModScripts.TrackerProperties.DuckyTale, WorldOfDucky.Tale),
                ScriptBindings.Object(ModScripts.TrackerProperties.DuckyCount, WorldOfDucky.DuckyCount),
                ScriptBindings.Objects(ModScripts.TrackerProperties.ThemeQuests, table.Themes.Select((_, i) => ModRecords.ThemeQuest(i))),
                ScriptBindings.Objects(ModScripts.TrackerProperties.Ducks, ducks.Select(d => d.Entry.Duck)),
                ScriptBindings.Objects(ModScripts.TrackerProperties.FoundMarkers, ducks.Select(d => d.Marker)),
                ScriptBindings.Ints(ModScripts.TrackerProperties.TaleAliases, ducks.Select(d => d.Entry.TaleAlias)),
                ScriptBindings.Objects(ModScripts.TrackerProperties.Places, ducks.Select(d => d.Entry.Place)),
                ScriptBindings.Object(ModScripts.TrackerProperties.WelcomeMessage, ModRecords.WelcomeMessage)),
            [
                (Aliases.PlayerId, ScriptBindings.Script(ModScripts.PlayerAlias)),
                .. ducks.Select((_, i) => (TrackerAliasId(i), ScriptBindings.Script(ModScripts.DuckAlias, ScriptBindings.Int(ModScripts.DuckAliasIndex, i)))),
            ]);
        return quest;
    }

    private static Quest MenuQuest()
    {
        var quest = NewQuest(ModRecords.MenuQuest, ModRecords.MenuQuestEditorId);
        quest.Flags = AlwaysOn;
        quest.Aliases.Add(Aliases.Player());
        quest.NextAliasID = Aliases.PlayerId + 1;
        quest.VirtualMachineAdapter = ScriptBindings.Adapter(
            quest.FormKey,
            ScriptBindings.Script(ModScripts.Config, ScriptBindings.Object(ModScripts.ConfigTracker, ModRecords.TrackerQuest)),
            [(Aliases.PlayerId, ScriptBindings.Script(ModScripts.SkyUiPlayerLoadGameAlias))]);
        return quest;
    }

    /// <summary>Not Run Once: starting the quest again after it was hidden resets its stages and objectives.</summary>
    private Quest ThemeQuest(int index)
    {
        var theme = table.Themes[index];
        var quest = NewQuest(ModRecords.ThemeQuest(index), ModRecords.ThemeQuestEditorId(theme));
        quest.Name = Translated(t => t.Themes[theme].Title);
        quest.Type = Quest.TypeEnum.SideQuest;
        quest.Priority = ThemeQuestPriority;
        quest.Stages.Add(Stage(StartedStage, Translated(t => t.Themes[theme].Started), flags: null));
        quest.Stages.Add(Stage(CompletedStage, Translated(t => t.Themes[theme].Completed), QuestLogEntry.Flag.CompleteQuest));
        foreach (var duck in table.Of(theme))
        {
            quest.Aliases.Add(Aliases.Reference(DuckAliasId(duck.Slot), DuckAlias(duck.Slot), Aliases.NamedInText, duck.Duck));
            var objective = new QuestObjective { Index = duck.Objective, Flags = 0, DisplayText = Translated(t => ObjectiveText(t, duck)) };
            objective.Targets.Add(new QuestObjectiveTarget { AliasID = (int)DuckAliasId(duck.Slot) });
            quest.Objectives.Add(objective);
        }

        foreach (var duck in table.Of(theme))
        {
            quest.Aliases.Add(Aliases.Place(PlaceAliasId(duck.Slot), PlaceAlias(duck.Slot), Aliases.NamedInText, duck.Place));
        }

        quest.NextAliasID = PlaceAliasId(DuckTable.DucksPerTheme) + 1;
        return quest;
    }

    private static Quest NewQuest(FormKey key, string editorId) => new(key, SkyrimRelease.SkyrimSE)
    {
        EditorID = editorId,
        FormVersion = FormVersion,
        QuestFormVersion = QuestFormVersion,
        Type = Quest.TypeEnum.None,
    };

    private static QuestStage Stage(ushort index, TranslatedString log, QuestLogEntry.Flag? flags)
    {
        var stage = new QuestStage { Index = index };
        stage.LogEntries.Add(new QuestLogEntry { Flags = flags ?? 0, Entry = log });
        return stage;
    }

    private TranslatedString Translated(Func<ModTexts, string> text) =>
        new(Language.English, StringTables.Written.Select(w => new KeyValuePair<Language, string>(w.Language, text(texts[w.TextsName]))));
}
