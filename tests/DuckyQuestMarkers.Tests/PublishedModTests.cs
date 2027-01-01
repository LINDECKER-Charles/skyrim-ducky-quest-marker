using System.Text.RegularExpressions;

namespace DuckyQuestMarkers.Tests;

/// <summary>The versioned mod folder is the one its verification report vouches for.</summary>
public sealed partial class PublishedModTests
{
    private static readonly Workspace Repository = Workspace.Locate();

    [Fact]
    public void DistHoldsExactlyTheVerifiedFiles()
    {
        var report = File.ReadAllText(Repository.VerificationReport);
        var verified = FileRow().Matches(report).Select(m => (m.Groups["path"].Value, m.Groups["sha"].Value));

        Assert.Equal(ModLayout.Files, ShippedFile.In(Repository.DistDirectory).Select(f => f.RelativePath));
        Assert.Equal(verified, ShippedFile.In(Repository.DistDirectory).Select(f => (f.RelativePath, f.Sha256)));
        Assert.Contains($"{ModInfo.Name} {ModInfo.Version}", report, StringComparison.Ordinal);
        Assert.DoesNotContain("ÉCHEC", report, StringComparison.Ordinal);
    }

    [GeneratedRegex(@"^\| `(?<path>[^`]+)` \| \d+ \| `(?<sha>[0-9A-F]{64})` \|\r?$", RegexOptions.Multiline)]
    private static partial Regex FileRow();
}
