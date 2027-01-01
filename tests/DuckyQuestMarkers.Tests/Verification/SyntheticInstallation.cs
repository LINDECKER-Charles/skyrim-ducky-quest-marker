using DuckyQuestMarkers.Ducks;
using DuckyQuestMarkers.Generation;
using DuckyQuestMarkers.Papyrus;
using DuckyQuestMarkers.Tests.Papyrus;
using DuckyQuestMarkers.Texts;
using DuckyQuestMarkers.Verification;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace DuckyQuestMarkers.Tests.Verification;

/// <summary>
/// A game folder and a World of Ducky reduced to what the build reads, and a mod folder built from them: the tests run
/// without the game. Each mutator alters one input before its file is written.
/// </summary>
internal sealed class SyntheticInstallation : IDisposable
{
    /// <summary>Ducks standing in a walled city: outside any interior cell although "in" their place.</summary>
    private static readonly string[] InCityStreets = ["Imperiucky", "Stormclucky", "Cannibucky"];

    private readonly string _root = Directory.CreateTempSubdirectory("dqm-verify-").FullName;
    private readonly Workspace _repository = Workspace.Locate();

    public SyntheticInstallation()
    {
        Table = DuckTable.Load(_repository.DuckTable);
        Texts = ModTexts.LoadAll(_repository.TextsDirectory, Table);
        Original = WorldOfDuckyPlugin();
    }

    public DuckTable Table { get; }

    public IReadOnlyDictionary<string, ModTexts> Texts { get; }

    /// <summary>World of Ducky, before it is written.</summary>
    public SkyrimMod Original { get; }

    public string ModDirectory => Path.Combine(_root, "mod");

    private string OriginalPath => Path.Combine(_root, "World of Ducky", WorldOfDucky.PluginFileName);

    private string GameData => Path.Combine(_root, "Data");

    public void Dispose() => Directory.Delete(_root, recursive: true);

    public void BuildMod(Action<SkyrimMod>? mutate = null)
    {
        var mod = new PluginBuilder(Table, WorldOfDucky.Resolve(Original, Table), Texts).Build();
        mutate?.Invoke(mod);
        StringTables.WritePlugin(mod, ModDirectory, Path.Combine(_root, "strings"));
        ModLayout.AddMenuTranslations(ModDirectory, Texts);

        var sources = ScriptSources.Of(_repository);
        var compiled = Directory.CreateDirectory(Path.Combine(_root, "pex")).FullName;
        foreach (var script in ModScripts.All)
        {
            File.WriteAllBytes(Path.Combine(compiled, script.CompiledFileName), PexBuilder.Build(PscFile.Parse(File.ReadAllText(sources.PathOf(script)))));
        }

        ModLayout.AddScripts(ModDirectory, new CompiledScripts(compiled, string.Empty), sources);
    }

    public VerificationResult Verify()
    {
        Write(Original, OriginalPath);
        foreach (var master in Table.Ducks.GroupBy(d => d.Place.ModKey))
        {
            var mod = new SkyrimMod(master.Key, SkyrimRelease.SkyrimSE);
            foreach (var place in master.DistinctBy(d => d.Place))
            {
                mod.Locations.Add(new Location(place.Place, SkyrimRelease.SkyrimSE) { Name = place.PlaceName });
            }

            Write(mod, Path.Combine(GameData, master.Key.FileName));
        }

        return new ModVerifier(Table, Texts, ScriptSources.Of(_repository), ModDirectory).Verify([OriginalPath], GameData);
    }

    private SkyrimMod WorldOfDuckyPlugin()
    {
        var mod = new SkyrimMod(WorldOfDucky.PluginKey, SkyrimRelease.SkyrimSE);
        mod.Globals.Add(new GlobalInt(WorldOfDucky.DuckyCount, SkyrimRelease.SkyrimSE));
        var tale = new Quest(WorldOfDucky.Tale, SkyrimRelease.SkyrimSE);
        mod.Quests.Add(tale);

        var item = new MiscItem(new FormKey(mod.ModKey, 0x900), SkyrimRelease.SkyrimSE);
        mod.MiscItems.Add(item);
        var streets = new Cell(new FormKey(mod.ModKey, 0x901), SkyrimRelease.SkyrimSE);
        mod.Worldspaces.Add(new Worldspace(new FormKey(mod.ModKey, 0x902), SkyrimRelease.SkyrimSE) { TopCell = streets });
        var interiors = new CellSubBlock();
        var block = new CellBlock();
        block.SubBlocks.Add(interiors);
        mod.Cells.Records.Add(block);

        uint next = 0xA00;
        foreach (var duck in Table.Ducks)
        {
            var marker = new PlacedObject(new FormKey(mod.ModKey, next++), SkyrimRelease.SkyrimSE);
            var reference = new PlacedObject(duck.Duck, SkyrimRelease.SkyrimSE) { VirtualMachineAdapter = new VirtualMachineAdapter() };
            reference.Base.SetTo(item.FormKey);
            var script = new ScriptEntry { Name = WorldOfDucky.DuckScript };
            script.Properties.Add(new ScriptObjectProperty { Name = WorldOfDucky.MarkerProperty, Object = new FormLink<ISkyrimMajorRecordGetter>(marker.FormKey), Alias = -1 });
            reference.VirtualMachineAdapter.Scripts.Add(script);

            var cell = streets;
            if (duck.PlaceKind == PlaceKind.In && !InCityStreets.Contains(duck.Name))
            {
                cell = new Cell(new FormKey(mod.ModKey, next++), SkyrimRelease.SkyrimSE) { Flags = Cell.Flag.IsInteriorCell };
                cell.Location.SetTo(duck.Place);
                interiors.Cells.Add(cell);
            }

            cell.Persistent.Add(reference);
            cell.Persistent.Add(marker);
            tale.Aliases.Add(Aliases.Reference((uint)duck.TaleAlias, duck.Name, 0, duck.Duck));
        }

        return mod;
    }

    private static void Write(SkyrimMod mod, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        mod.WriteToBinary(path, new BinaryWriteParameters { LowerRangeDisallowedHandler = new NoCheckIfLowerRangeDisallowed() });
    }
}
