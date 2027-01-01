using System.Text.Json;
using DuckyQuestMarkers.Ducks;

namespace DuckyQuestMarkers.Texts;

/// <summary>Journal texts of one duck quest.</summary>
internal sealed record ThemeTexts(string Title, string Started, string Completed);

/// <summary>Objective patterns, by <see cref="PlaceKind"/>, with the <c>{duck}</c> and <c>{place}</c> slots.</summary>
internal sealed record ObjectiveTexts(string In, string Near)
{
    public const string DuckSlot = "{duck}";
    public const string PlaceSlot = "{place}";

    public string For(PlaceKind kind, string duck, string place) =>
        (kind == PlaceKind.In ? In : Near)
            .Replace(DuckSlot, duck, StringComparison.Ordinal)
            .Replace(PlaceSlot, place, StringComparison.Ordinal);
}

/// <summary>Every text the mod adds, in one language: <c>data/texts/&lt;language&gt;.json</c>.</summary>
/// <param name="Menu">MCM texts by key, without the <see cref="MenuTranslations.KeyPrefix"/>.</param>
internal sealed record ModTexts(
    ObjectiveTexts Objectives,
    string Welcome,
    IReadOnlyDictionary<string, ThemeTexts> Themes,
    IReadOnlyDictionary<string, string> Menu)
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    /// <summary>Texts of every file named by <see cref="GameLanguage.All"/>, by file name.</summary>
    public static IReadOnlyDictionary<string, ModTexts> LoadAll(string directory, DuckTable table)
    {
        var all = GameLanguage.All.Select(l => l.TextsName).Distinct().ToDictionary(name => name, name => Load(Path.Combine(directory, name + ".json")));
        var problems = all.SelectMany(t => t.Value.Problems(table, all[GameLanguage.English]).Select(p => $"{t.Key} : {p}")).ToList();
        return problems.Count == 0 ? all : throw ModException.WithDetails("Textes invalides :", problems);
    }

    public IEnumerable<string> Problems(DuckTable table, ModTexts reference)
    {
        foreach (var pattern in new[] { Objectives.In, Objectives.Near })
        {
            foreach (var slot in new[] { ObjectiveTexts.DuckSlot, ObjectiveTexts.PlaceSlot })
            {
                if (pattern.Split(slot).Length != 2)
                {
                    yield return $"objectif « {pattern} » : {slot} attendu une fois";
                }
            }
        }

        foreach (var theme in table.Themes.Except(Themes.Keys))
        {
            yield return $"thème {theme} absent";
        }

        foreach (var theme in Themes.Keys.Except(table.Themes))
        {
            yield return $"thème {theme} inconnu";
        }

        foreach (var key in reference.Menu.Keys.Except(Menu.Keys))
        {
            yield return $"texte de menu {key} absent";
        }

        foreach (var key in Menu.Keys.Except(reference.Menu.Keys))
        {
            yield return $"texte de menu {key} inconnu";
        }

        // A tab or a line break would end the entry in the menu file; '<' opens a text tag in the journal.
        var texts = Menu.Values.Append(Welcome).Concat(Themes.Values.SelectMany(t => new[] { t.Title, t.Started, t.Completed }));
        foreach (var text in texts.Where(t => string.IsNullOrWhiteSpace(t) || t.AsSpan().IndexOfAny("\t\r\n<>") >= 0))
        {
            yield return $"texte vide ou avec un caractère réservé : « {text} »";
        }
    }

    private static ModTexts Load(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<ModTexts>(File.ReadAllText(path), Json) ?? throw new ModException($"{path} vide.");
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            throw new ModException($"{path} illisible : {ex.Message}", ex);
        }
    }
}
