using System.Text.Json;

namespace DownloadOrganizer.Config;

public static class ConfigLoader
{
    public static OrganizerConfig Load(string path)
    {
        if (!File.Exists(path))
            throw new Exception($"Arquivo não encontrado: {path}");

        var json = File.ReadAllText(path);
        using var doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("Organizer", out var org))
            throw new Exception("Seção Organizer não encontrada no appsettings.json");

        var rules = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        if (org.TryGetProperty("Rules", out var rulesEl))
        {
            foreach (var rule in rulesEl.EnumerateObject())
            {
                var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var ext in rule.Value.EnumerateArray())
                {
                    var s = ext.GetString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(s))
                        set.Add(s.StartsWith(".") ? s : "." + s);
                }
                rules[rule.Name] = set;
            }
        }

        return new OrganizerConfig(
            WatchPath: org.TryGetProperty("WatchPath", out var wp) ? (wp.GetString() ?? "") : "",
            OrganizeByMonth: org.TryGetProperty("OrganizeByMonth", out var obm) && obm.GetBoolean(),
            IncludeSubfolders: org.TryGetProperty("IncludeSubfolders", out var isf) && isf.GetBoolean(),
            PollDelayMs: org.TryGetProperty("PollDelayMs", out var pd) ? pd.GetInt32() : 300,
            MaxWaitMs: org.TryGetProperty("MaxWaitMs", out var mw) ? mw.GetInt32() : 15000,
            Rules: rules
        );
    }
}
