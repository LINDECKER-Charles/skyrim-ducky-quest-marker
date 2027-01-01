using System.Globalization;
using Mutagen.Bethesda.Plugins;

namespace DuckyQuestMarkers.Ducks;

/// <summary>
/// The 44 ducks grouped by quest, in the order of every array of the tracker script. That order is part of the save
/// format: it must not change between releases.
/// </summary>
internal sealed class DuckTable
{
    public const int DucksPerTheme = 4;
    public const int ThemeCount = 11;
    public const int DuckCount = ThemeCount * DucksPerTheme;

    private static readonly string[] Header = ["theme", "slot", "tale_alias", "duck_ref", "name", "place_kind", "place", "place_name"];

    private DuckTable(IReadOnlyList<DuckEntry> ducks)
    {
        Ducks = ducks;
        Themes = [.. ducks.Select(d => d.Theme).Distinct()];
    }

    public IReadOnlyList<DuckEntry> Ducks { get; }

    /// <summary>Theme keys, in quest order.</summary>
    public IReadOnlyList<string> Themes { get; }

    public IEnumerable<DuckEntry> Of(string theme) => Ducks.Where(d => d.Theme == theme);

    public static DuckTable Load(string path) => Parse(File.ReadAllText(path));

    public static DuckTable Parse(string csv)
    {
        var rows = Csv.Parse(csv);
        if (rows.Count == 0 || !rows[0].SequenceEqual(Header))
        {
            throw new ModException($"Table des canards : en-tête attendu {string.Join(",", Header)}.");
        }

        var ducks = rows.Skip(1).Select((row, i) => ParseRow(row, i + 2)).ToList();
        var problems = Problems(ducks).ToList();
        return problems.Count == 0 ? new DuckTable(ducks) : throw ModException.WithDetails("Table des canards invalide :", problems);
    }

    private static DuckEntry ParseRow(IReadOnlyList<string> row, int line)
    {
        if (row.Count != Header.Length
            || !int.TryParse(row[1], NumberStyles.None, CultureInfo.InvariantCulture, out var slot)
            || !int.TryParse(row[2], NumberStyles.None, CultureInfo.InvariantCulture, out var alias)
            || !uint.TryParse(row[3], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var reference)
            || !Enum.TryParse<PlaceKind>(row[5], ignoreCase: true, out var kind)
            || !FormKey.TryFactory(row[6], out var place))
        {
            throw new ModException($"Table des canards, ligne {line} illisible : {string.Join(",", row)}");
        }

        return new DuckEntry(row[0], slot, alias, new FormKey(WorldOfDucky.PluginKey, reference), row[4], kind, place, row[7]);
    }

    private static IEnumerable<string> Problems(List<DuckEntry> ducks)
    {
        var expectedSlots = Enumerable.Range(1, DucksPerTheme).ToList();
        var themes = ducks.Select(d => d.Theme).Distinct().ToList();
        if (themes.Count != ThemeCount)
        {
            yield return $"{themes.Count} thèmes au lieu de {ThemeCount}";
        }

        for (var i = 0; i < ducks.Count; i++)
        {
            if (ducks[i].Theme != themes[Math.Min(i / DucksPerTheme, themes.Count - 1)])
            {
                yield return $"{ducks[i]} : les canards d'un thème doivent se suivre";
            }
        }

        foreach (var theme in ducks.GroupBy(d => d.Theme).Where(t => !t.Select(d => d.Slot).SequenceEqual(expectedSlots)))
        {
            yield return $"{theme.Key} : rangs {string.Join(", ", theme.Select(d => d.Slot))} au lieu de {string.Join(", ", expectedSlots)}";
        }

        foreach (var duplicate in ducks.GroupBy(d => d.Duck).Where(g => g.Count() > 1))
        {
            yield return $"référence {duplicate.Key} en double";
        }

        foreach (var duplicate in ducks.GroupBy(d => d.TaleAlias).Where(g => g.Count() > 1))
        {
            yield return $"alias {duplicate.Key} en double";
        }
    }
}
