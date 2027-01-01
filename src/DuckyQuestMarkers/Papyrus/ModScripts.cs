namespace DuckyQuestMarkers.Papyrus;

/// <summary>A Papyrus script shipped with the mod, compiled from <c>src/Papyrus</c>.</summary>
/// <param name="Parent">Script it extends.</param>
internal sealed record ShippedScript(string Name, string Parent)
{
    public string SourceFileName => Name + ".psc";

    public string CompiledFileName => Name + ".pex";

    public override string ToString() => Name;
}

/// <summary>The scripts of the mod and the names their properties are bound by, shared by the generator and the verifier.</summary>
internal static class ModScripts
{
    /// <summary>State of the collection and of the duck quests (tracker quest).</summary>
    public static readonly ShippedScript Tracker = new("DuckyQM_Tracker", "Quest");

    /// <summary>Reports the pickup of one duck (duck aliases of the tracker quest).</summary>
    public static readonly ShippedScript DuckAlias = new("DuckyQM_DuckAlias", "ReferenceAlias");

    /// <summary>Forwards save loads (player alias of the tracker quest).</summary>
    public static readonly ShippedScript PlayerAlias = new("DuckyQM_PlayerAlias", "ReferenceAlias");

    /// <summary>SkyUI configuration menu (menu quest).</summary>
    public static readonly ShippedScript Config = new("DuckyQM_Config", "SKI_ConfigBase");

    public static readonly IReadOnlyList<ShippedScript> All = [Tracker, DuckAlias, PlayerAlias, Config];

    /// <summary>SkyUI's player alias script: registers the menu again on each save load.</summary>
    public const string SkyUiPlayerLoadGameAlias = "SKI_PlayerLoadGameAlias";

    /// <summary>Function of <see cref="Tracker"/> returning the version as a literal: a save would keep an old property value.</summary>
    public const string VersionFunction = "Version";

    /// <summary>Properties of <see cref="Tracker"/>. The last four are parallel, in the order of the duck table.</summary>
    public static class TrackerProperties
    {
        public const string DuckyTale = "DuckyTale";
        public const string DuckyCount = "DuckyCount";
        public const string WelcomeMessage = "WelcomeMessage";
        public const string ThemeQuests = "ThemeQuests";
        public const string Ducks = "Ducks";
        public const string FoundMarkers = "FoundMarkers";
        public const string TaleAliases = "TaleAliases";
        public const string Places = "Places";
    }

    public const string DuckAliasIndex = "Index";

    public const string ConfigTracker = "Tracker";
}
