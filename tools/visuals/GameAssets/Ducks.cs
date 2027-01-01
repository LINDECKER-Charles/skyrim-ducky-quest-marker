using System.Text.Json;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GameAssets;

/// <summary>
/// Ducks placed by "World of Ducky.esp": reference, item name, model and position on the world map. A duck in an
/// interior stands at the exterior door that leads to it, found by following the load doors of Skyrim.esm.
/// Writes ducks.json.
/// </summary>
internal static class Ducks
{
    private static readonly ModKey DuckyEsp = ModKey.FromNameAndExtension("World of Ducky.esp");
    private static readonly ModKey SkyrimEsm = ModKey.FromNameAndExtension("Skyrim.esm");
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public static int Export(string data, string ducky, string output)
    {
        using var skyrim = SkyrimMod.CreateFromBinaryOverlay(new ModPath(SkyrimEsm, Path.Combine(data, SkyrimEsm.FileName)), SkyrimRelease.SkyrimSE);
        using var mod = SkyrimMod.CreateFromBinaryOverlay(new ModPath(DuckyEsp, Path.Combine(ducky, DuckyEsp.FileName)), SkyrimRelease.SkyrimSE);

        var items = mod.MiscItems.ToDictionary(m => m.FormKey);
        var doors = Places(skyrim).Where(p => p.Ref.TeleportDestination is not null).ToList();
        var ducks = Places(mod)
            .Where(p => p.Ref.FormKey.ModKey == DuckyEsp && items.ContainsKey(p.Ref.Base.FormKey))
            .OrderBy(p => p.Ref.FormKey.ID)
            .Select(p => Describe(p, items[p.Ref.Base.FormKey], doors))
            .ToList();

        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "ducks.json"), JsonSerializer.Serialize(ducks, Indented) + "\n");
        Console.WriteLine($"{DuckyEsp}: {ducks.Count} ducks, {ducks.Count(d => d.Door is not null)} behind a door -> {output}");
        return 0;
    }

    private static Duck Describe(Place place, IMiscItemGetter item, List<Place> doors)
    {
        var model = item.Model ?? throw new InvalidOperationException($"{item.EditorID}: no model");
        if (model.AlternateTextures is { Count: > 0 })
        {
            throw new InvalidOperationException($"{item.EditorID}: alternate textures are not read");
        }
        var door = place.Worldspace is null ? ExteriorDoor(place.Cell, doors) : null;
        var at = (door ?? place).Ref.Placement!.Position;
        return new Duck(
            place.Ref.FormKey.ID.ToString("X6", null),
            item.Name?.String ?? "",
            "meshes/" + model.File.GivenPath.Replace('\\', '/'),
            place.Worldspace ?? place.CellName,
            door?.Ref.FormKey.ToString(),
            (door ?? place).Worldspace!,
            Math.Round(at.X, 1),
            Math.Round(at.Y, 1));
    }

    // Breadth first from the cell of the duck; among the nearest exterior doors, the lowest FormID.
    private static Place ExteriorDoor(FormKey start, List<Place> doors)
    {
        var byRef = doors.ToDictionary(d => d.Ref.FormKey);
        var byCell = doors.Where(d => d.Worldspace is null).ToLookup(d => d.Cell);
        var seen = new HashSet<FormKey> { start };
        var frontier = new List<FormKey> { start };
        while (frontier.Count > 0)
        {
            var targets = frontier.SelectMany(cell => byCell[cell])
                .Select(d => byRef.GetValueOrDefault(d.Ref.TeleportDestination!.Door.FormKey))
                .OfType<Place>().OrderBy(d => d.Ref.FormKey.ID).ToList();
            if (targets.Find(d => d.Worldspace is not null) is { } exit)
            {
                return exit;
            }
            frontier = targets.Select(d => d.Cell).Where(seen.Add).ToList();
        }
        throw new InvalidOperationException($"no exterior door leads to cell {start}");
    }

    private static IEnumerable<Place> Places(ISkyrimModGetter mod)
    {
        var interiors = mod.Cells.Records.SelectMany(b => b.SubBlocks).SelectMany(s => s.Cells).SelectMany(c => InCell(c, null));
        var exteriors = mod.Worldspaces.SelectMany(w => w.SubCells.SelectMany(b => b.Items).SelectMany(s => s.Items)
            .Concat(w.TopCell is { } top ? [top] : [])
            .SelectMany(c => InCell(c, w.EditorID ?? w.FormKey.ToString())));
        return interiors.Concat(exteriors);
    }

    private static IEnumerable<Place> InCell(ICellGetter cell, string? worldspace) =>
        cell.Persistent.Concat(cell.Temporary).OfType<IPlacedObjectGetter>()
            .Where(r => r.Placement is not null)
            .Select(r => new Place(r, cell.FormKey, cell.EditorID ?? cell.FormKey.ToString(), worldspace));

    private sealed record Place(IPlacedObjectGetter Ref, FormKey Cell, string CellName, string? Worldspace);

    private sealed record Duck(string Ref, string Name, string Model, string Space, string? Door, string Worldspace, double X, double Y);
}
