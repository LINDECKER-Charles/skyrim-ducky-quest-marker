using DuckyQuestMarkers.Ducks;
using DuckyQuestMarkers.Game;
using DuckyQuestMarkers.Mo2;

namespace DuckyQuestMarkers;

/// <summary>What the build reads on this machine: the game, and every <c>World of Ducky.esp</c> MO2 provides.</summary>
/// <param name="WorldOfDucky">The original and its translations: all must match the duck table.</param>
internal sealed record ModEnvironment(Mo2Instance Mo2, GameInstallation Game, IReadOnlyList<string> WorldOfDucky)
{
    /// <param name="mo2Ini">ModOrganizer.ini to use; by default, the global instance that holds World of Ducky.</param>
    /// <param name="worldOfDucky">Plugin to use instead of those of MO2.</param>
    public static ModEnvironment Resolve(string? mo2Ini, string? worldOfDucky)
    {
        var inis = mo2Ini is not null
            ? [mo2Ini]
            : Mo2Instance.FindGlobalInstanceInis(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
        foreach (var instance in inis.Select(Mo2Instance.Load))
        {
            var plugins = worldOfDucky is not null ? [Path.GetFullPath(worldOfDucky)] : ProvidersIn(instance.ModsDirectory);
            if (plugins.Count > 0)
            {
                return new ModEnvironment(instance, GameInstallation.Load(instance.GamePath), plugins);
            }
        }

        throw new ModException($"{Ducks.WorldOfDucky.PluginFileName} introuvable dans les instances MO2 : installer World of Ducky, ou passer --mo2-ini ou --world-of-ducky.");
    }

    private static List<string> ProvidersIn(string modsDirectory) =>
        Directory.Exists(modsDirectory)
            ? [.. Directory.EnumerateDirectories(modsDirectory)
                .Select(mod => Path.Combine(mod, Ducks.WorldOfDucky.PluginFileName))
                .Where(File.Exists)
                .Order(StringComparer.OrdinalIgnoreCase)]
            : [];
}
