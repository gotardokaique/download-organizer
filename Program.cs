using DownloadOrganizer.Config;
using DownloadOrganizer.Services;

Console.CancelKeyPress += (_, e) =>
{
    Console.WriteLine("\n[INFO] Saindo...");
    e.Cancel = false;
};

var baseConfig = ConfigLoader.Load("appsettings.json");

var menu = new MenuService();
var previewService = new PreviewService();
var organizer = new OrganizerService();

while (true)
{
    var selectedPath = menu.AskDirectory();

    if (selectedPath is null)
        break;

    if (string.IsNullOrWhiteSpace(selectedPath))
    {
        Console.WriteLine("[ERRO] Opção inválida.");
        continue;
    }

    if (!Directory.Exists(selectedPath))
    {
        Console.WriteLine($"[ERRO] Diretório não existe: {selectedPath}");
        continue;
    }

    var cfg = baseConfig with { WatchPath = selectedPath };

    Console.WriteLine();
    Console.WriteLine("Diretório selecionado:");
    Console.WriteLine($"  {cfg.WatchPath}");
    Console.WriteLine();

    var preview = previewService.Build(cfg);

    menu.PrintExampleStructure(cfg.Rules.Keys, cfg.OrganizeByMonth);
    menu.PrintPreview(preview.Counts, preview.IgnoredCount);

    if (!menu.AskConfirmation())
    {
        Console.WriteLine("[INFO] Cancelado.");
        continue;
    }

    Console.WriteLine();
    Console.WriteLine("[INFO] Criando pastas base...");
    organizer.EnsureFoldersForPreview(cfg, preview.Counts);

    Console.WriteLine("[INFO] Movendo arquivos...");
    var result = organizer.OrganizeExisting(cfg);

    menu.PrintResult(result.MovedCount, result.IgnoredCount, result.FailedCount, result.Failures);

    Console.WriteLine();
    Console.WriteLine("[INFO] Finalizado. Voltando ao menu...");
}

Console.WriteLine("Bye!");
