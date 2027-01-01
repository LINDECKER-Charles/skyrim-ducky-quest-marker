using DuckyQuestMarkers.Ducks;
using DuckyQuestMarkers.Texts;

namespace DuckyQuestMarkers.Tests;

public sealed class TextsTests
{
    private static readonly Workspace Repository = Workspace.Locate();
    private static readonly DuckTable Table = DuckTable.Load(Repository.DuckTable);
    private static readonly IReadOnlyDictionary<string, ModTexts> Texts = ModTexts.LoadAll(Repository.TextsDirectory, Table);

    private static ModTexts English => Texts[GameLanguage.English];

    [Fact]
    public void EveryGameLanguageHasTexts()
    {
        string[] ofTheGame = ["ENGLISH", "FRENCH", "GERMAN", "ITALIAN", "SPANISH", "POLISH", "RUSSIAN", "JAPANESE", "CHINESE"];

        Assert.Empty(ofTheGame.Except(GameLanguage.All.Select(l => l.Name)));
        Assert.All(GameLanguage.All, l => Assert.Contains(l.TextsName, Texts.Keys));
    }

    [Fact]
    public void FrenchTextsAreTranslated()
    {
        var french = Texts[GameLanguage.French];

        Assert.All(Table.Themes, theme => Assert.NotEqual(English.Themes[theme], french.Themes[theme]));
        Assert.Equal("Trouver A (B)", french.Objectives.For(PlaceKind.In, "A", "B"));
    }

    [Fact]
    public void ReportsMissingAndUnknownTexts()
    {
        var broken = English with
        {
            Objectives = English.Objectives with { Near = "Find {duck}" },
            Menu = English.Menu.Skip(1).Append(new("Typo", "text")).ToDictionary(),
            Welcome = "two\tcolumns",
        };

        var problems = broken.Problems(Table, English).ToList();

        Assert.Equal(4, problems.Count);
        Assert.Contains(problems, p => p.Contains("{place}", StringComparison.Ordinal));
        Assert.Contains(problems, p => p.Contains("Typo inconnu", StringComparison.Ordinal));
        Assert.Contains(problems, p => p.Contains("PageQuests absent", StringComparison.Ordinal));
        Assert.Contains(problems, p => p.Contains("caractère réservé", StringComparison.Ordinal));
    }

    [Fact]
    public void MenuFileIsUtf16WithAByteOrderMarkAndRoundTrips()
    {
        var content = MenuTranslations.Write(Texts[GameLanguage.French]);

        Assert.Equal([0xFF, 0xFE], content[..2]);
        Assert.Equal("Quêtes", MenuTranslations.Read(content)["$DQM_PageQuests"]);
        Assert.Throws<ModException>(() => MenuTranslations.Read(content[2..]));
    }
}
