using DuckyQuestMarkers.Ducks;

namespace DuckyQuestMarkers.Tests;

public sealed class DuckTableTests
{
    private static readonly string Shipped = File.ReadAllText(Workspace.Locate().DuckTable);

    [Fact]
    public void ShippedTableHoldsElevenQuestsOfFourDucks()
    {
        var table = DuckTable.Parse(Shipped);

        Assert.Equal(DuckTable.DuckCount, table.Ducks.Count);
        Assert.Equal(DuckTable.ThemeCount, table.Themes.Count);
        Assert.Equal(Enumerable.Range(1, DuckTable.DuckCount), table.Ducks.Select(d => d.TaleAlias).Order());
        Assert.All(table.Themes, theme => Assert.Equal([10, 20, 30, 40], table.Of(theme).Select(d => (int)d.Objective)));
    }

    /// <summary>A save stores the progress by rank and FormID: this order is frozen.</summary>
    [Fact]
    public void OrderOfTheQuestsIsFrozen()
    {
        Assert.Equal(
            ["clans", "war", "court", "shadows", "hunters", "night", "lore", "peoples", "sea", "outcasts", "wilds"],
            DuckTable.Parse(Shipped).Themes);
    }

    [Theory]
    [InlineData("clans,2,15,000853", "clans,2,15,00083C", "en double")]
    [InlineData("clans,2,15,000853", "clans,2,6,000853", "en double")]
    [InlineData("clans,2,15,000853", "clans,3,15,000853", "rangs")]
    [InlineData("clans,2,15,000853", "wilds,2,15,000853", "se suivre")]
    [InlineData("clans,2,15,000853", "clans,two,15,000853", "illisible")]
    [InlineData("theme,slot", "slot,theme", "en-tête")]
    public void RefusesAnInconsistentTable(string original, string replacement, string reason)
    {
        var table = Shipped.Replace(original, replacement, StringComparison.Ordinal);

        Assert.NotEqual(Shipped, table);
        Assert.Contains(reason, Assert.Throws<ModException>(() => DuckTable.Parse(table)).Message, StringComparison.Ordinal);
    }
}
