using GameAssets;

// Reads the installed Skyrim Special Edition and World of Ducky, read-only, for the visuals of tools/visuals/.
//   world   --game DIR --out DIR               Tamriel heightmap, water levels and map markers of Skyrim.esm
//   ducks   --game DIR --out DIR --ducky DIR   ducks placed by World of Ducky: model, and position on the world map
//   extract --game DIR --out DIR REGEX...      copies the matching archive files under DIR, keeping their archive paths

const string Usage = "usage: GameAssets world|ducks|extract --game DIR --out DIR [--ducky DIR] [REGEX...]";

try
{
    if (args.Length == 0)
    {
        throw new UsageException("missing command");
    }
    var options = Options.Parse(args.Skip(1));
    return args[0] switch
    {
        "world" => World.Export(options.Data, options.Out),
        "ducks" => Ducks.Export(options.Data, options.Ducky ?? throw new UsageException("ducks needs --ducky DIR"), options.Out),
        "extract" => Archives.Extract(options.Data, options.Out, options.Patterns),
        _ => throw new UsageException($"unknown command: {args[0]}"),
    };
}
catch (UsageException e)
{
    Console.Error.WriteLine(e.Message);
    Console.Error.WriteLine(Usage);
    return 2;
}
