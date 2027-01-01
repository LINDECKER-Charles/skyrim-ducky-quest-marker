using Mutagen.Bethesda.Plugins;

namespace DuckyQuestMarkers.Ducks;

/// <summary>How a duck stands relative to its place: the objective text says so.</summary>
internal enum PlaceKind
{
    /// <summary>Inside the named place.</summary>
    In,

    /// <summary>Outside, the place being the nearest one the game names.</summary>
    Near,
}

/// <summary>One row of <c>data/ducks.csv</c>.</summary>
/// <param name="Theme">Key of the quest, as in the text files.</param>
/// <param name="Slot">Position in the quest, from 1.</param>
/// <param name="TaleAlias">Alias of the duck in the quest of World of Ducky.</param>
/// <param name="Duck">Placed reference of the duck.</param>
/// <param name="Name">English name of the item, to check the row; the game shows the installed one.</param>
/// <param name="PlaceName">English name of the location, to check the row; the game shows its own.</param>
internal sealed record DuckEntry(
    string Theme,
    int Slot,
    int TaleAlias,
    FormKey Duck,
    string Name,
    PlaceKind PlaceKind,
    FormKey Place,
    string PlaceName)
{
    /// <summary>Journal index of the duck's objective.</summary>
    public ushort Objective => (ushort)(Slot * 10);

    public override string ToString() => $"{Name} ({Duck})";
}
