using DownloadOrganizer.Config;
using DownloadOrganizer.Models;
using DownloadOrganizer.Utils;

namespace DownloadOrganizer.Services;

public sealed class PreviewService
{
    public PreviewResult Build(OrganizerConfig cfg)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var k in cfg.Rules.Keys) counts[k] = 0;
        counts["OTHERS"] = 0;

        int ignored = 0;

        foreach (var file in Directory.EnumerateFiles(cfg.WatchPath, "*.*", SearchOption.TopDirectoryOnly))
        {
            if (FileUtils.ShouldIgnore(file))
            {
                ignored++;
                continue;
            }

            var ext = Path.GetExtension(file);
            var folder = ResolveFolder(cfg, ext) ?? "OTHERS";

            counts[folder] = counts.TryGetValue(folder, out var v) ? v + 1 : 1;
        }

        return new PreviewResult(counts, ignored);
    }

    private static string? ResolveFolder(OrganizerConfig cfg, string ext)
    {
        if (string.IsNullOrWhiteSpace(ext)) ext = "";
        foreach (var (folder, exts) in cfg.Rules)
            if (exts.Contains(ext))
                return folder;
        return null;
    }
}
