namespace DownloadOrganizer.Models;

public sealed record PreviewResult(
    Dictionary<string, int> Counts,
    int IgnoredCount
);
