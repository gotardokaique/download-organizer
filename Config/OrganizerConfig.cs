namespace DownloadOrganizer.Config;

public sealed record OrganizerConfig(
    string WatchPath,
    bool OrganizeByMonth,
    bool IncludeSubfolders,
    int PollDelayMs,
    int MaxWaitMs,
    Dictionary<string, HashSet<string>> Rules
);
