namespace DownloadOrganizer.Services;

public sealed class MenuService
{
    public string? AskDirectory()
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine(" Download Organizer (.NET 8)");
        Console.WriteLine("========================================");
        Console.WriteLine("1) Organizar Downloads");
        Console.WriteLine("2) Organizar Documents");
        Console.WriteLine("3) Organizar um diretório customizado");
        Console.WriteLine("0) Sair");
        Console.Write("Selecione: ");

        var choice = (Console.ReadLine() ?? "").Trim();

        return choice switch
        {
            "0" => null,
            "1" => Path.Combine(GetHome(), "Downloads"),
            "2" => Path.Combine(GetHome(), "Documents"),
            "3" => AskCustomPath(),
            _ => ""
        };
    }

    public bool AskConfirmation()
    {
        Console.Write("Confirmar organização? (s/N): ");
        var confirm = (Console.ReadLine() ?? "").Trim();

        return confirm.Equals("s", StringComparison.OrdinalIgnoreCase) ||
               confirm.Equals("sim", StringComparison.OrdinalIgnoreCase);
    }

    public void PrintExampleStructure(IEnumerable<string> folders, bool organizeByMonth)
    {
        Console.WriteLine("Exemplo de estrutura:");
        foreach (var folder in folders.OrderBy(x => x))
        {
            Console.WriteLine($"  - {folder}/");
            if (organizeByMonth)
                Console.WriteLine($"    - {DateTime.Now:yyyy-MM}/");
        }
        Console.WriteLine("  - OTHERS/");
        if (organizeByMonth)
            Console.WriteLine($"    - {DateTime.Now:yyyy-MM}/");
        Console.WriteLine();
    }

    public void PrintPreview(Dictionary<string, int> counts, int ignored)
    {
        Console.WriteLine("Prévia (arquivos que seriam movidos):");
        foreach (var (folder, count) in counts.OrderByDescending(kv => kv.Value))
        {
            if (count == 0) continue;
            Console.WriteLine($"  {folder,-12} : {count}");
        }

        if (ignored > 0)
            Console.WriteLine($"  Ignorados    : {ignored} (temporários/ocultos)");

        if (counts.Values.All(v => v == 0))
            Console.WriteLine("  (nada para mover)");

        Console.WriteLine();
    }

    public void PrintResult(int moved, int ignored, int failed, List<string> failures)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine(" Resultado");
        Console.WriteLine("========================================");
        Console.WriteLine($"Movidos:     {moved}");
        Console.WriteLine($"Ignorados:   {ignored} (temporários/ocultos)");
        Console.WriteLine($"Falhas:      {failed}");

        if (failed > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Falhas (primeiras 10):");
            foreach (var f in failures.Take(10))
                Console.WriteLine($"- {f}");
        }
    }

    private static string GetHome()
        => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    private static string AskCustomPath()
    {
        Console.Write("Digite o caminho completo do diretório: ");
        return (Console.ReadLine() ?? "").Trim();
    }
}
