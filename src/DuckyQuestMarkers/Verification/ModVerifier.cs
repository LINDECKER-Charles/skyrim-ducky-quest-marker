using DuckyQuestMarkers.Ducks;
using DuckyQuestMarkers.Generation;
using DuckyQuestMarkers.Papyrus;
using DuckyQuestMarkers.Texts;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Strings;

namespace DuckyQuestMarkers.Verification;

/// <summary>
/// Reads a built mod folder back from disk and compares it with its sources: the duck table, the texts, the scripts and
/// every installed <c>World of Ducky.esp</c>. It shares the names and FormIDs of the generator, not its code.
/// </summary>
internal sealed class ModVerifier(DuckTable table, IReadOnlyDictionary<string, ModTexts> texts, ScriptSources sources, string modDirectory)
{
    private readonly List<CheckResult> _checks = [];

    /// <param name="worldOfDucky">Installed plugins, original and translations.</param>
    /// <param name="gameDataDirectory">Folder of the game masters.</param>
    public VerificationResult Verify(IReadOnlyList<string> worldOfDucky, string gameDataDirectory)
    {
        var files = ShippedFile.In(modDirectory);
        Check("Fichiers du mod", $"{ModLayout.Files.Count} fichiers", FileProblems(files));
        if (!_checks[0].Passed)
        {
            return new VerificationResult(_checks, files);
        }

        using var plugin = SkyrimMod.CreateFromBinaryOverlay(ModLayout.PathIn(modDirectory, ModInfo.PluginFileName), SkyrimRelease.SkyrimSE);
        var quests = plugin.Quests.ToDictionary(q => q.FormKey);
        Check("En-tête et enregistrements", $"{ModRecords.All(table).Count} enregistrements, tous ajoutés", RecordProblems(plugin));
        Check("Quêtes de canards", $"{table.Themes.Count} quêtes, {table.Ducks.Count} objectifs et cibles", table.Themes.SelectMany((t, i) => ThemeProblems(quests, t, i)));
        Check("Aucun verrou d'inventaire", "aucun alias « objet de quête »", LockProblems(plugin));
        Check("Textes du journal", $"{GameLanguage.All.Count} langues", TextProblems(plugin));
        Check("Textes du menu", $"{GameLanguage.All.Count} langues, clés du script", MenuProblems());
        Check("Scripts", $"{ModScripts.All.Count} scripts, sources et version", ScriptProblems());
        Check("Propriétés des scripts", "toutes liées, types du script compilé", PropertyProblems(quests));
        foreach (var path in worldOfDucky)
        {
            using var original = SkyrimMod.CreateFromBinaryOverlay(path, SkyrimRelease.SkyrimSE);
            Check(
                $"Correspondance avec {WorldOfDucky.PluginFileName}",
                $"« {Path.GetFileName(Path.GetDirectoryName(path))} », SHA-256 `{FileHash.Sha256(path)}`",
                OriginalProblems(quests, original));
        }

        Check("Lieux", "nom du lieu, lieu des cellules intérieures", PlaceProblems(worldOfDucky, gameDataDirectory));
        return new VerificationResult(_checks, files);
    }

    private void Check(string name, string scope, IEnumerable<string> problems) => _checks.Add(new CheckResult(name, scope, [.. problems]));

    private static IEnumerable<string> FileProblems(IReadOnlyList<ShippedFile> files)
    {
        var present = files.Select(f => f.RelativePath).ToList();
        return
        [
            .. ModLayout.Files.Except(present, StringComparer.Ordinal).Select(f => $"{f} : manquant"),
            .. present.Except(ModLayout.Files, StringComparer.Ordinal).Select(f => $"{f} : ne fait pas partie du mod"),
            .. files.Where(f => f.Size == 0).Select(f => $"{f.RelativePath} : vide"),
        ];
    }

    private IEnumerable<string> RecordProblems(ISkyrimModGetter plugin)
    {
        const SkyrimModHeader.HeaderFlag Flags = SkyrimModHeader.HeaderFlag.Small | SkyrimModHeader.HeaderFlag.Localized;
        if (plugin.ModHeader.Flags != Flags)
        {
            yield return $"drapeaux {plugin.ModHeader.Flags} au lieu de {Flags}";
        }

        if (!plugin.ModHeader.MasterReferences.Select(m => m.Master).SequenceEqual(PluginBuilder.Masters))
        {
            yield return $"masters {string.Join(", ", plugin.ModHeader.MasterReferences.Select(m => m.Master))}";
        }

        if (plugin.ModHeader.Description?.StartsWith(ModInfo.VersionStamp, StringComparison.Ordinal) != true)
        {
            yield return $"description sans « {ModInfo.VersionStamp} »";
        }

        var expected = ModRecords.All(table);
        var actual = plugin.EnumerateMajorRecords().ToDictionary(r => r.FormKey, r => r.EditorID);
        foreach (var record in expected.Where(e => actual.GetValueOrDefault(e.Key) != e.Value))
        {
            yield return $"{record.Key} {record.Value} : absent ou renommé";
        }

        foreach (var record in actual.Where(a => !expected.ContainsKey(a.Key)))
        {
            yield return $"{record.Key} {record.Value} : enregistrement inattendu";
        }

        foreach (var key in actual.Keys.Where(k => k.ID is < 0x800 or > 0xFFF))
        {
            yield return $"{key} hors de la plage des plugins légers";
        }
    }

    private IEnumerable<string> ThemeProblems(Dictionary<FormKey, IQuestGetter> quests, string theme, int index)
    {
        if (!quests.TryGetValue(ModRecords.ThemeQuest(index), out var quest))
        {
            yield return $"{theme} : quête absente";
            yield break;
        }

        if (quest.Flags != 0 || quest.Type != Quest.TypeEnum.SideQuest)
        {
            yield return $"{theme} : drapeaux {quest.Flags}, type {quest.Type}";
        }

        var stages = quest.Stages.Select(s => (s.Index, Completes: s.LogEntries.Any(l => l.Flags == QuestLogEntry.Flag.CompleteQuest))).ToList();
        if (!stages.SequenceEqual([(PluginBuilder.StartedStage, false), (PluginBuilder.CompletedStage, true)]))
        {
            yield return $"{theme} : étapes {string.Join(", ", stages)}";
        }

        var aliases = quest.Aliases.ToDictionary(a => a.ID);
        var ducks = table.Of(theme).ToList();
        if (quest.Objectives.Count != ducks.Count || aliases.Count != ducks.Count * 2 || quest.Aliases.Select(a => a.Name).Distinct().Count() != aliases.Count)
        {
            yield return $"{theme} : {quest.Objectives.Count} objectifs et {aliases.Count} alias";
            yield break;
        }

        foreach (var (duck, objective) in ducks.Zip(quest.Objectives))
        {
            var target = objective.Targets.Count == 1 ? aliases.GetValueOrDefault((uint)objective.Targets[0].AliasID) : null;
            var place = aliases.Values.FirstOrDefault(a => a.Name == PluginBuilder.PlaceAlias(duck.Slot));
            if (objective.Index != duck.Objective || target?.ForcedReference.FormKey != duck.Duck || target.Name != PluginBuilder.DuckAlias(duck.Slot))
            {
                yield return $"{theme} : l'objectif {objective.Index} ne suit pas {duck}";
            }

            if (place?.Type != QuestAlias.TypeEnum.Location || place.SpecificLocation.FormKey != duck.Place)
            {
                yield return $"{theme} : lieu de {duck} différent de la table";
            }

            foreach (var alias in new[] { target, place }.Where(a => a?.Flags != Aliases.NamedInText))
            {
                yield return $"{theme} : alias {alias?.Name} avec les drapeaux {alias?.Flags}";
            }
        }
    }

    private static IEnumerable<string> LockProblems(ISkyrimModGetter plugin) =>
        from quest in plugin.Quests
        from alias in quest.Aliases
        where alias.Flags is { } flags && flags.HasFlag(QuestAlias.Flag.QuestObject)
        select $"{quest.EditorID} : {alias.Name}";

    /// <summary>Looks up every text of the plugin in the tables of every language, with a reader of its own.</summary>
    private List<string> TextProblems(ISkyrimModGetter plugin)
    {
        var problems = new List<string>();
        foreach (var language in GameLanguage.All)
        {
            var expected = texts[language.TextsName];
            var strings = Table(language, "STRINGS");
            var logs = Table(language, "DLSTRINGS");
            void Expect(IReadOnlyDictionary<uint, string> source, ITranslatedStringGetter? text, string value, string what)
            {
                if ((text as TranslatedString)?.StringsKey is not { } key || source.GetValueOrDefault(key) != value)
                {
                    problems.Add($"{language.Name}, {what} : texte absent ou différent");
                }
            }

            foreach (var (theme, index) in table.Themes.Select((t, i) => (t, i)))
            {
                var quest = plugin.Quests[ModRecords.ThemeQuest(index)];
                Expect(strings, quest.Name, expected.Themes[theme].Title, $"{theme}, titre");
                Expect(logs, quest.Stages[0].LogEntries[0].Entry, expected.Themes[theme].Started, $"{theme}, début");
                Expect(logs, quest.Stages[1].LogEntries[0].Entry, expected.Themes[theme].Completed, $"{theme}, fin");
                foreach (var (duck, objective) in table.Of(theme).Zip(quest.Objectives))
                {
                    var pattern = duck.PlaceKind == PlaceKind.In ? expected.Objectives.In : expected.Objectives.Near;
                    var value = pattern
                        .Replace(ObjectiveTexts.DuckSlot, $"<Alias=Duck{duck.Slot}>", StringComparison.Ordinal)
                        .Replace(ObjectiveTexts.PlaceSlot, $"<Alias=Place{duck.Slot}>", StringComparison.Ordinal);
                    Expect(strings, objective.DisplayText, value, $"{duck}");
                }
            }

            Expect(logs, plugin.Messages.First().Description, expected.Welcome, "message d'accueil");
        }

        return problems;
    }

    private IReadOnlyDictionary<uint, string> Table(GameLanguage language, string extension) =>
        StringTableFile.Read(File.ReadAllBytes(ModLayout.PathIn(modDirectory, ModLayout.StringTable(language, extension))), extension != "STRINGS");

    private IEnumerable<string> MenuProblems()
    {
        var used = PscFile.Keys(File.ReadAllText(sources.PathOf(ModScripts.Config)), MenuTranslations.KeyPrefix);
        foreach (var language in GameLanguage.All)
        {
            var shipped = MenuTranslations.Read(File.ReadAllBytes(ModLayout.PathIn(modDirectory, ModLayout.MenuTranslation(language))));
            foreach (var key in used.Except(shipped.Keys))
            {
                yield return $"{language.Name} : {key} sans texte";
            }

            foreach (var key in shipped.Keys.Except(used))
            {
                yield return $"{language.Name} : {key} jamais affiché";
            }

            foreach (var entry in texts[language.TextsName].Menu.Where(e => shipped.GetValueOrDefault(MenuTranslations.KeyPrefix + e.Key) != e.Value))
            {
                yield return $"{language.Name} : {entry.Key} différent de la source";
            }
        }
    }

    private IEnumerable<string> ScriptProblems()
    {
        foreach (var script in ModScripts.All)
        {
            var compiled = Pex(script);
            var source = File.ReadAllText(sources.PathOf(script));
            var declared = PscFile.Parse(source);
            if (!compiled.IsNormalizedFor(script))
            {
                yield return $"{script} : trace de la machine de compilation dans le fichier compilé";
            }

            if (compiled.Object.Name != script.Name || compiled.Object.Parent != script.Parent || declared.Parent != script.Parent)
            {
                yield return $"{script} : compilé comme {compiled.Object.Name} extends {compiled.Object.Parent}";
            }

            if (!SameProperties(declared.AutoProperties, compiled.Object.AutoProperties))
            {
                yield return $"{script} : propriétés compilées différentes de la source";
            }

            if (!File.ReadAllBytes(ModLayout.PathIn(modDirectory, ModLayout.ShippedSource(script))).AsSpan().SequenceEqual(ModLayout.CrlfText(sources.PathOf(script))))
            {
                yield return $"{script} : source livrée différente de src/Papyrus";
            }
        }

        var version = PscFile.ReturnedLiteral(File.ReadAllText(sources.PathOf(ModScripts.Tracker)), ModScripts.VersionFunction);
        if (version != ModInfo.Version)
        {
            yield return $"version {version ?? "illisible"} dans {ModScripts.Tracker} au lieu de {ModInfo.Version}";
        }
    }

    private static bool SameProperties(IReadOnlyList<PapyrusProperty> left, IReadOnlyList<PapyrusProperty> right) =>
        left.Count == right.Count && left.All(l => right.Any(l.Matches));

    private IEnumerable<string> PropertyProblems(Dictionary<FormKey, IQuestGetter> quests)
    {
        var tracker = quests[ModRecords.TrackerQuest].VirtualMachineAdapter!;
        var menu = quests[ModRecords.MenuQuest].VirtualMachineAdapter!;
        var aliases = tracker.Aliases.ToDictionary(a => a.Property.Alias, a => a.Scripts.Single());
        IEnumerable<string> problems =
        [
            .. BindingProblems(ModScripts.Tracker, tracker.Scripts),
            .. BindingProblems(ModScripts.Config, menu.Scripts),
            .. BindingProblems(ModScripts.PlayerAlias, [aliases[0]]),
            .. Enumerable.Range(0, table.Ducks.Count).SelectMany(i => BindingProblems(ModScripts.DuckAlias, [aliases[(short)(i + 1)]])),
            .. menu.Aliases.Single().Scripts.Single().Name == ModScripts.SkyUiPlayerLoadGameAlias ? Array.Empty<string>() : ["alias du menu sans le script de SkyUI"],
        ];
        foreach (var problem in problems)
        {
            yield return problem;
        }

        for (var i = 0; i < table.Ducks.Count; i++)
        {
            if (aliases[(short)(i + 1)].Properties.OfType<IScriptIntPropertyGetter>().Single().Data != i)
            {
                yield return $"alias {i + 1} du suivi : rang différent de {i}";
            }
        }
    }

    private IEnumerable<string> BindingProblems(ShippedScript script, IReadOnlyList<IScriptEntryGetter> attached)
    {
        if (attached.Count != 1 || attached[0].Name != script.Name)
        {
            return [$"{script} non attaché"];
        }

        var bound = attached[0].Properties.ToDictionary(p => p.Name, TypeOf);
        var declared = Pex(script).Object.AutoProperties.Where(p => !p.Hidden).ToDictionary(p => p.Name, p => p.IsArray ? Kind(p.ElementType) + "[]" : Kind(p.Type));
        return
        [
            .. declared.Where(d => bound.GetValueOrDefault(d.Key) != d.Value).Select(d => $"{script}.{d.Key} : {d.Value} attendu, {bound.GetValueOrDefault(d.Key) ?? "non liée"}"),
            .. bound.Keys.Except(declared.Keys).Select(name => $"{script}.{name} inconnue du script"),
        ];
    }

    private static string Kind(string papyrusType) => papyrusType.Equals("Int", StringComparison.OrdinalIgnoreCase) ? "int" : "objet";

    private static string TypeOf(IScriptPropertyGetter property) => property switch
    {
        IScriptObjectPropertyGetter => "objet",
        IScriptObjectListPropertyGetter => "objet[]",
        IScriptIntPropertyGetter => "int",
        IScriptIntListPropertyGetter => "int[]",
        _ => property.GetType().Name,
    };

    private PexFile Pex(ShippedScript script) => PexFile.Read(ModLayout.PathIn(modDirectory, ModLayout.CompiledScript(script)));

    /// <summary>The arrays of the tracker script against the installed plugin: same duck, alias and marker at each rank.</summary>
    private IEnumerable<string> OriginalProblems(Dictionary<FormKey, IQuestGetter> quests, ISkyrimModGetter original)
    {
        IReadOnlyList<TrackedDuck> ducks;
        try
        {
            ducks = WorldOfDucky.Resolve(original, table);
        }
        catch (ModException ex)
        {
            return [ex.Message];
        }

        var tracker = quests[ModRecords.TrackerQuest];
        var script = tracker.VirtualMachineAdapter!.Scripts.Single();
        IEnumerable<FormKey> Objects(string name) => script.Properties.OfType<IScriptObjectListPropertyGetter>().Single(p => p.Name == name).Objects.Select(o => o.Object.FormKey);
        FormKey Object(string name) => script.Properties.OfType<IScriptObjectPropertyGetter>().Single(p => p.Name == name).Object.FormKey;
        var taleAliases = script.Properties.OfType<IScriptIntListPropertyGetter>().Single(p => p.Name == ModScripts.TrackerProperties.TaleAliases).Data;
        (string What, bool Same)[] comparisons =
        [
            ("canards", Objects(ModScripts.TrackerProperties.Ducks).SequenceEqual(ducks.Select(d => d.Entry.Duck))),
            ("marqueurs", Objects(ModScripts.TrackerProperties.FoundMarkers).SequenceEqual(ducks.Select(d => d.Marker))),
            ("alias d'origine", taleAliases.SequenceEqual(ducks.Select(d => d.Entry.TaleAlias))),
            ("lieux", Objects(ModScripts.TrackerProperties.Places).SequenceEqual(ducks.Select(d => d.Entry.Place))),
            ("quêtes", Objects(ModScripts.TrackerProperties.ThemeQuests).SequenceEqual(table.Themes.Select((_, i) => ModRecords.ThemeQuest(i)))),
            ("quête d'origine", Object(ModScripts.TrackerProperties.DuckyTale) == WorldOfDucky.Tale),
            ("compteur d'origine", Object(ModScripts.TrackerProperties.DuckyCount) == WorldOfDucky.DuckyCount),
            ("alias du suivi", tracker.Aliases.Skip(1).Select(a => a.ForcedReference.FormKey).SequenceEqual(ducks.Select(d => d.Entry.Duck))),
        ];
        return comparisons.Where(c => !c.Same).Select(c => $"{c.What} : ordre ou valeurs différents");
    }

    private IEnumerable<string> PlaceProblems(IReadOnlyList<string> worldOfDucky, string gameDataDirectory)
    {
        var names = new Dictionary<FormKey, string?>();
        foreach (var master in table.Ducks.Select(d => d.Place.ModKey).Distinct())
        {
            using var mod = SkyrimMod.CreateFromBinaryOverlay(Path.Combine(gameDataDirectory, master.FileName), SkyrimRelease.SkyrimSE);
            foreach (var location in mod.Locations.Where(l => table.Ducks.Any(d => d.Place == l.FormKey)))
            {
                names[location.FormKey] = location.Name?.String;
            }
        }

        foreach (var duck in table.Ducks.Where(d => names.GetValueOrDefault(d.Place) != d.PlaceName))
        {
            yield return $"{duck} : lieu {duck.Place} nommé « {names.GetValueOrDefault(duck.Place) ?? "(absent)"} », « {duck.PlaceName} » dans la table";
        }

        using var original = SkyrimMod.CreateFromBinaryOverlay(worldOfDucky[0], SkyrimRelease.SkyrimSE);
        var interiors = original.Cells.EnumerateMajorRecords<ICellGetter>()
            .SelectMany(cell => cell.Persistent.Concat(cell.Temporary).Select(placed => (placed.FormKey, Location: cell.Location.FormKey)))
            .ToDictionary(p => p.FormKey, p => p.Location);
        foreach (var duck in table.Ducks.Where(d => interiors.TryGetValue(d.Duck, out var location) && (location != d.Place || d.PlaceKind != PlaceKind.In)))
        {
            yield return $"{duck} : la cellule appartient à {interiors[duck.Duck]}";
        }
    }
}
