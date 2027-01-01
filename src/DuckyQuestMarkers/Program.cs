using System.CommandLine;
using DuckyQuestMarkers;

var mo2Ini = new Option<string?>("--mo2-ini")
{
    Description = "ModOrganizer.ini à lire (défaut : instance globale de MO2 contenant World of Ducky).",
    Recursive = true,
};
var worldOfDucky = new Option<string?>("--world-of-ducky")
{
    Description = "World of Ducky.esp à lire à la place de ceux fournis par MO2.",
    Recursive = true,
};
var recompile = new Option<bool>("--recompile")
{
    Description = "Recompile les scripts même si dist/ contient des scripts issus des sources actuelles (le compilateur ne produit jamais deux fois les mêmes octets).",
};

var root = new RootCommand("Construit Ducky Quest Markers : quêtes et marqueurs pour les canards de World of Ducky.");
root.Options.Add(mo2Ini);
root.Options.Add(worldOfDucky);

void Verb(string name, string description, Action<ModBuilder, ParseResult> run, params Option[] options)
{
    var command = new Command(name, description);
    foreach (var option in options)
    {
        command.Options.Add(option);
    }

    command.SetAction(parse =>
    {
        try
        {
            run(new ModBuilder(Workspace.Locate(), ModEnvironment.Resolve(parse.GetValue(mo2Ini), parse.GetValue(worldOfDucky))), parse);
            return 0;
        }
        catch (ModException ex)
        {
            Log.Error(ex.Message);
            return 1;
        }
    });
    root.Subcommands.Add(command);
}

Verb("build", "Génère le mod, le vérifie puis le publie dans dist/ avec docs/verification.md.", (b, parse) => b.Build(parse.GetValue(recompile)), recompile);
Verb("verify", "Revérifie dist/ contre les fichiers installés, sans rien écrire.", (b, _) => b.VerifyPublished());
Verb("package", "Revérifie dist/ puis écrit l'archive dans work/release/.", (b, _) => b.Package());
Verb("deploy", "Revérifie dist/ puis le copie dans son dossier de mod MO2, sans l'activer.", (b, _) => b.Deploy());

return root.Parse(args).Invoke();
