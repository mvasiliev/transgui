using System.Globalization;
using System.Runtime.InteropServices;
using TransGui.Core;

namespace TransGui.Services;

/// <summary>Home directory, settings file and language, resolved once at startup.</summary>
internal static partial class AppEnvironment
{
    public const string AppName = "Torrhelm";

    /// <summary>True when the application runs from an MSIX package, as installed by Microsoft Store.</summary>
    public static bool IsPackaged { get; } = DetectPackage();

    public static string HomeDir { get; private set; } = "";
    public static IniFile Ini { get; private set; } = null!;
    public static bool StartHidden { get; private set; }
    public static string LangDir { get; } = Path.Combine(AppContext.BaseDirectory, "lang");
    public static string AssetsDir { get; } = Path.Combine(AppContext.BaseDirectory, "Assets");
    public static string GeoIpFile => Path.Combine(HomeDir, "GeoIP.dat");
    public static bool RightToLeft { get; private set; }

    public static string Version { get; } =
        typeof(AppEnvironment).Assembly.GetName().Version is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : "";

    [LibraryImport("kernel32.dll")]
    private static unsafe partial int GetCurrentPackageFullName(ref uint length, char* name);

    private static unsafe bool DetectPackage()
    {
        const int appModelErrorNoPackage = 15700;
        uint length = 0;
        return GetCurrentPackageFullName(ref length, null) != appModelErrorNoPackage;
    }

    /// <summary>Consumes the options and returns the remaining arguments: files and links.</summary>
    public static string[] Initialize(string[] args)
    {
        var rest = new List<string>();
        string? home = null;
        foreach (var a in args)
        {
            if (a.StartsWith("--home=", StringComparison.OrdinalIgnoreCase)) home = a[7..].Trim('"');
            else if (a.Equals("--hidden", StringComparison.OrdinalIgnoreCase)) StartHidden = true;
            // Relative paths must be resolved before they reach the first instance.
            else rest.Add(File.Exists(a) ? Path.GetFullPath(a) : a);
        }

        var portable = Path.ChangeExtension(Environment.ProcessPath!, ".ini");
        var localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string iniFile;
        if (!string.IsNullOrEmpty(home))
        {
            HomeDir = Path.GetFullPath(home);
            iniFile = Path.Combine(HomeDir, "transgui.ini");
        }
        else if (File.Exists(portable))
        {
            HomeDir = Path.GetDirectoryName(portable)!;
            iniFile = portable;
        }
        else
        {
            var unpackaged = Path.Combine(localData, "TransGuiWinUI");
            // Windows redirects what a packaged application writes to AppData, so it uses its own data folder.
            HomeDir = IsPackaged ? Windows.Storage.ApplicationData.Current.LocalFolder.Path : unpackaged;
            iniFile = Path.Combine(HomeDir, "transgui.ini");
            // Take over the connections and preferences of an earlier installation once.
            var original = Path.Combine(localData, "transgui", "transgui.ini");
            if (IsPackaged && File.Exists(Path.Combine(unpackaged, "transgui.ini")))
                original = Path.Combine(unpackaged, "transgui.ini");
            if (!File.Exists(iniFile) && File.Exists(original))
            {
                Directory.CreateDirectory(HomeDir);
                File.Copy(original, iniFile);
            }
        }
        Directory.CreateDirectory(HomeDir);
        Ini = new IniFile(iniFile);
        LoadLanguage();
        return [.. rest];
    }

    private static void LoadLanguage()
    {
        var file = Ini.ReadString("Interface", "TranslationFile");
        if (file == "-") return;
        if (file.Length == 0 || !Loc.Load(Path.Combine(LangDir, Path.GetFileName(file))))
            Loc.LoadForCulture(LangDir, UserCulture());
        RightToLeft = Ini.ReadInt("Interface", "IgnoreRightLeft") is 2 or 3 or 4;
    }

    private static CultureInfo UserCulture()
    {
        // The package declares only English, which can hide the display language of the user from .NET.
        if (IsPackaged && Windows.System.UserProfile.GlobalizationPreferences.Languages is { Count: > 0 } languages)
        {
            try { return CultureInfo.GetCultureInfo(languages[0]); }
            catch (CultureNotFoundException) { }
        }
        return CultureInfo.CurrentUICulture;
    }

    public static void LogError(Exception? e)
    {
        try { File.AppendAllText(Path.Combine(HomeDir, "error.log"), $"{DateTime.Now:s} {e}{Environment.NewLine}"); }
        catch (Exception x) when (x is IOException or UnauthorizedAccessException) { }
    }
}
