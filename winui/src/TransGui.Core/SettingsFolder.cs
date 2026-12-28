namespace TransGui.Core;

/// <summary>The default settings folder, and the takeover of settings from earlier installations.</summary>
public static class SettingsFolder
{
    public const string FileName = "transgui.ini";
    public const string Name = "Torrhelm";
    /// <summary>Name of the folder up to version 1.1.0.</summary>
    public const string OldName = "TransGuiWinUI";
    private const string OriginalName = "transgui";

    /// <summary>Returns the settings folder. If it has no settings yet, it receives those of an earlier installation.</summary>
    /// <param name="localData">The local application data folder of the user.</param>
    /// <param name="packageData">The data folder of the package, or null if the application is not packaged.</param>
    /// <param name="oldInUse">True while an earlier version is running and still needs its folder.</param>
    public static string Prepare(string localData, string? packageData, bool oldInUse)
    {
        var current = Path.Combine(localData, Name);
        var old = Path.Combine(localData, OldName);
        var home = packageData ?? current;
        var file = Path.Combine(home, FileName);
        if (File.Exists(file)) return home;

        // A packaged application cannot change the folders of other installations, so it only copies.
        if (packageData is null && !oldInUse && File.Exists(Path.Combine(old, FileName)) && !Directory.Exists(current))
        {
            try
            {
                Directory.Move(old, current);
                return home;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }

        foreach (var source in new[] { current, old, Path.Combine(localData, OriginalName) })
        {
            var settings = Path.Combine(source, FileName);
            if (!File.Exists(settings)) continue;
            Directory.CreateDirectory(home);
            File.Copy(settings, file);
            break;
        }
        return home;
    }
}
