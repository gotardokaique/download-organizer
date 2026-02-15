using DownloadOrganizer.Config;
using DownloadOrganizer.Models;
using DownloadOrganizer.Utils;

namespace DownloadOrganizer.Services;

public sealed class OrganizerService
{
    public void EnsureFoldersForPreview(OrganizerConfig cfg, Dictionary<string, int> counts)
        {
        foreach (var (folder, count) in counts)
            {
                if (count <= 0) continue;

                var baseDir = Path.Combine(cfg.WatchPath, folder);

                if (cfg.OrganizeByMonth)
                    baseDir = Path.Combine(baseDir, DateTime.Now.ToString("yyyy-MM"));

                Directory.CreateDirectory(baseDir);
            }
        }

    public OrganizeResult OrganizeExisting(OrganizerConfig cfg)
    {
        int moved = 0;
        int ignored = 0;
        int failed = 0;
        var failures = new List<string>();

        foreach (var file in Directory.EnumerateFiles(cfg.WatchPath, "*.*", SearchOption.TopDirectoryOnly))
        {
            if (FileUtils.ShouldIgnore(file))
            {
                ignored++;
                continue;
            }

            try
            {
                if (!FileUtils.WaitUntilFileReady(file, cfg.MaxWaitMs, cfg.PollDelayMs))
                {
                    failed++;
                    failures.Add($"Arquivo em uso/timeout: {file}");
                    continue;
                }

                var ext = Path.GetExtension(file);
                var folder = ResolveFolder(cfg, ext) ?? "OTHERS";

                var targetBase = Path.Combine(cfg.WatchPath, folder);
                if (cfg.OrganizeByMonth)
                    targetBase = Path.Combine(targetBase, DateTime.Now.ToString("yyyy-MM"));

                Directory.CreateDirectory(targetBase);

                if (FileUtils.IsInsideTarget(file, targetBase))
                    continue;

                var name = Path.GetFileName(file);
                var target = FileUtils.EnsureUnique(Path.Combine(targetBase, name));

                File.Move(file, target);
                moved++;
            }
            catch (Exception ex)
            {
                failed++;
                failures.Add($"{file} -> {ex.GetType().Name}: {ex.Message}");
            }
        }

        return new OrganizeResult(moved, ignored, failed, failures);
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
