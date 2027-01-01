using DuckyQuestMarkers.Ducks;
using DuckyQuestMarkers.Generation;
using DuckyQuestMarkers.Papyrus;
using DuckyQuestMarkers.Texts;
using DuckyQuestMarkers.Verification;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;

namespace DuckyQuestMarkers.Tests.Verification;

/// <summary>The mod passes as built; each alteration of one file is caught by the check meant for it, and by it alone.</summary>
public sealed class ModVerifierTests : IDisposable
{
    private readonly SyntheticInstallation _installation = new();

    public void Dispose() => _installation.Dispose();

    [Fact]
    public void TheModAsBuiltPassesEveryCheck()
    {
        _installation.BuildMod();

        var result = _installation.Verify();

        Assert.Empty(result.Checks.SelectMany(c => c.Problems));
        Assert.Equal(10, result.Checks.Count);
        Assert.Equal(ModLayout.Files, result.Files.Select(f => f.RelativePath));
    }

    [Fact]
    public void ACopyOfTheModIsBuiltByteForByte()
    {
        using var other = new SyntheticInstallation();
        _installation.BuildMod();
        other.BuildMod();

        Assert.Equal(ShippedFile.In(_installation.ModDirectory), ShippedFile.In(other.ModDirectory));
    }

    [Fact]
    public void CatchesAMissingFile()
    {
        _installation.BuildMod();
        File.Delete(Built(ModLayout.MenuTranslation(GameLanguage.All[1])));

        AssertOnlyFailure("Fichiers du mod");
    }

    [Fact]
    public void CatchesAnObjectiveFollowingTheWrongDuck()
    {
        _installation.BuildMod(mod => Theme(mod).Objectives[0].Targets[0].AliasID = 1);

        AssertOnlyFailure("Quêtes de canards");
    }

    [Fact]
    public void CatchesAQuestThatCouldNotBeStartedAgain()
    {
        _installation.BuildMod(mod => Theme(mod).Flags = Quest.Flag.RunOnce);

        AssertOnlyFailure("Quêtes de canards");
    }

    [Fact]
    public void CatchesAnAliasLockingItsDuck()
    {
        _installation.BuildMod(mod => mod.Quests[ModRecords.TrackerQuest].Aliases[1].Flags |= QuestAlias.Flag.QuestObject);

        AssertOnlyFailure("Aucun verrou d'inventaire");
    }

    [Fact]
    public void CatchesARecordThatDoesNotBelongToTheMod()
    {
        _installation.BuildMod(mod => mod.Quests.GetOrAddAsOverride(_installation.Original.Quests[WorldOfDucky.Tale]));

        AssertOnlyFailure("En-tête et enregistrements");
    }

    [Fact]
    public void CatchesATextTableOfAnotherLanguage()
    {
        _installation.BuildMod();
        File.Copy(Built(ModLayout.StringTable(GameLanguage.All[0], "STRINGS")), Built(ModLayout.StringTable(GameLanguage.All[1], "STRINGS")), overwrite: true);

        AssertOnlyFailure("Textes du journal");
    }

    [Fact]
    public void CatchesAMenuTextMissingFromALanguage()
    {
        _installation.BuildMod();
        var english = _installation.Texts[GameLanguage.English];
        ModLayout.Write(
            _installation.ModDirectory,
            ModLayout.MenuTranslation(GameLanguage.All[0]),
            MenuTranslations.Write(english with { Menu = english.Menu.Skip(1).ToDictionary() }));

        AssertOnlyFailure("Textes du menu");
    }

    [Fact]
    public void CatchesAnUnboundScriptProperty()
    {
        _installation.BuildMod(mod => TrackerProperties(mod).RemoveAll(p => p.Name == ModScripts.TrackerProperties.WelcomeMessage));

        AssertOnlyFailure("Propriétés des scripts");
    }

    [Fact]
    public void CatchesAnAliasReportingAnotherDuck()
    {
        _installation.BuildMod(mod =>
            ((ScriptIntProperty)((QuestAdapter)mod.Quests[ModRecords.TrackerQuest].VirtualMachineAdapter!).Aliases[3].Scripts[0].Properties[0]).Data = 0);

        AssertOnlyFailure("Propriétés des scripts");
    }

    [Fact]
    public void CatchesShiftedScriptArrays()
    {
        _installation.BuildMod(mod =>
            TrackerProperties(mod).OfType<ScriptObjectListProperty>().Single(p => p.Name == ModScripts.TrackerProperties.FoundMarkers).Objects.Reverse());

        AssertOnlyFailure($"Correspondance avec {WorldOfDucky.PluginFileName}");
    }

    [Fact]
    public void CatchesASourceOfAnotherVersion()
    {
        _installation.BuildMod();
        File.AppendAllText(Built(ModLayout.ShippedSource(ModScripts.Tracker)), "; edited\r\n");

        AssertOnlyFailure("Scripts");
    }

    [Fact]
    public void CatchesAWorldOfDuckyThatMovedADuckToAnotherAlias()
    {
        _installation.BuildMod();
        var aliases = _installation.Original.Quests[WorldOfDucky.Tale].Aliases;
        (aliases[0].ID, aliases[1].ID) = (aliases[1].ID, aliases[0].ID);

        AssertOnlyFailure($"Correspondance avec {WorldOfDucky.PluginFileName}");
    }

    [Fact]
    public void CatchesADuckInTheCellOfAnotherPlace()
    {
        _installation.BuildMod();
        _installation.Original.Cells.Records[0].SubBlocks[0].Cells[0].Location.SetTo(_installation.Table.Ducks[^1].Place);

        AssertOnlyFailure("Lieux");
    }

    private static Quest Theme(SkyrimMod mod) => mod.Quests[ModRecords.ThemeQuest(0)];

    private static Noggog.ExtendedList<ScriptProperty> TrackerProperties(SkyrimMod mod) =>
        mod.Quests[ModRecords.TrackerQuest].VirtualMachineAdapter!.Scripts[0].Properties;

    private string Built(string relativePath) => ModLayout.PathIn(_installation.ModDirectory, relativePath);

    private void AssertOnlyFailure(string check) =>
        Assert.Equal([check], _installation.Verify().Checks.Where(c => !c.Passed).Select(c => c.Name));
}
