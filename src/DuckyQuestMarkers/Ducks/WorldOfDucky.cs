using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace DuckyQuestMarkers.Ducks;

/// <param name="Marker">Marker the script of the duck disables on its first pickup.</param>
internal sealed record TrackedDuck(DuckEntry Entry, FormKey Marker);

/// <summary>
/// What this mod relies on in <c>World of Ducky.esp</c>, read from the plugin and checked against the duck table. A
/// translation keeps the same FormIDs and passes; any other edition that moved them is refused.
/// </summary>
internal static class WorldOfDucky
{
    public const string PluginFileName = "World of Ducky.esp";

    /// <summary>Script of the placed ducks and its property holding <see cref="TrackedDuck.Marker"/>.</summary>
    public const string DuckScript = "_TRE_WoD_DuckyGotSCR";
    public const string MarkerProperty = "XMarker";

    public static readonly ModKey PluginKey = ModKey.FromFileName(PluginFileName);

    /// <summary>Quest "A Ducky Tale".</summary>
    public static readonly FormKey Tale = new(PluginKey, 0x801);

    /// <summary>Global counting the ducks found.</summary>
    public static readonly FormKey DuckyCount = new(PluginKey, 0x803);

    /// <summary>The ducks of <paramref name="table"/>, in its order, with their markers.</summary>
    public static IReadOnlyList<TrackedDuck> Resolve(ISkyrimModGetter plugin, DuckTable table)
    {
        var problems = new List<string>();
        var placed = plugin.EnumerateMajorRecords<IPlacedObjectGetter>().ToDictionary(r => r.FormKey);
        var items = plugin.MiscItems.ToDictionary(m => m.FormKey);
        var tale = plugin.Quests.FirstOrDefault(q => q.FormKey == Tale);
        if (tale is null)
        {
            problems.Add($"quête {Tale} absente");
        }

        if (plugin.Globals.All(g => g.FormKey != DuckyCount))
        {
            problems.Add($"globale {DuckyCount} absente");
        }

        var aliases = (tale?.Aliases ?? []).Where(a => !a.ForcedReference.IsNull).ToDictionary(a => a.ID, a => a.ForcedReference.FormKey);
        var ducks = new List<TrackedDuck>();
        foreach (var entry in table.Ducks)
        {
            if (!placed.TryGetValue(entry.Duck, out var reference) || !items.ContainsKey(reference.Base.FormKey))
            {
                problems.Add($"{entry} : référence d'objet absente");
                continue;
            }

            if (aliases.GetValueOrDefault((uint)entry.TaleAlias) != entry.Duck)
            {
                problems.Add($"{entry} : l'alias {entry.TaleAlias} ne tient pas ce canard");
            }

            if (MarkerOf(reference) is { } marker && placed.ContainsKey(marker))
            {
                ducks.Add(new TrackedDuck(entry, marker));
            }
            else
            {
                problems.Add($"{entry} : marqueur absent du script {DuckScript}");
            }
        }

        problems.AddRange(aliases.Keys.Except(table.Ducks.Select(d => (uint)d.TaleAlias)).Select(id => $"alias {id} sans canard dans la table"));
        problems.AddRange(ducks.GroupBy(d => d.Marker).Where(g => g.Count() > 1).Select(g => $"marqueur {g.Key} partagé"));
        return problems.Count == 0 ? ducks : throw ModException.WithDetails($"{PluginFileName} ne correspond pas à la table des canards :", problems);
    }

    private static FormKey? MarkerOf(IPlacedObjectGetter reference) =>
        reference.VirtualMachineAdapter?.Scripts
            .FirstOrDefault(s => s.Name.Equals(DuckScript, StringComparison.OrdinalIgnoreCase))?.Properties
            .OfType<IScriptObjectPropertyGetter>()
            .FirstOrDefault(p => p.Name.Equals(MarkerProperty, StringComparison.OrdinalIgnoreCase))?.Object.FormKeyNullable;
}
