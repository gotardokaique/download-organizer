namespace DownloadOrganizer.Utils;

public static class FileUtils
{
    public static bool ShouldIgnore(string path)
    {
        var name = Path.GetFileName(path);

        if (name.StartsWith('.')) return true;

        var ext = Path.GetExtension(path);
        if (ext.Equals(".part", StringComparison.OrdinalIgnoreCase)) return true;
        if (ext.Equals(".crdownload", StringComparison.OrdinalIgnoreCase)) return true;
        if (ext.Equals(".tmp", StringComparison.OrdinalIgnoreCase)) return true;

        return false;
    }

    public static bool WaitUntilFileReady(string path, int maxWaitMs, int pollDelayMs)
    {
        var start = Environment.TickCount;
        while (Environment.TickCount - start < maxWaitMs)
        {
            try
            {
                using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None);
                _ = stream.Length;
                return true;
            }
            catch
            {
                Thread.Sleep(pollDelayMs);
            }
        }
        return false;
    }

    public static string EnsureUnique(string targetPath)
    {
        if (!File.Exists(targetPath)) return targetPath;

        var dir = Path.GetDirectoryName(targetPath) ?? "";
        var name = Path.GetFileNameWithoutExtension(targetPath);
        var ext = Path.GetExtension(targetPath);

        int i = 2;
        while (true)
        {
            var candidate = Path.Combine(dir, $"{name} ({i}){ext}");
            if (!File.Exists(candidate)) return candidate;
            i++;
        }
    }

    public static bool IsInsideTarget(string sourcePath, string targetBase)
    {
        var srcDir = Path.GetDirectoryName(sourcePath) ?? "";
        srcDir = Path.GetFullPath(srcDir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

        var baseDir = Path.GetFullPath(targetBase).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

        return srcDir.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase);
    }
}
