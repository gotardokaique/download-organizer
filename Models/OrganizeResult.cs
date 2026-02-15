namespace DownloadOrganizer.Models;

public sealed record OrganizeResult(
    int MovedCount,
    int IgnoredCount,
    int FailedCount,
    List<string> Failures
);
