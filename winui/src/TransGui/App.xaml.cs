using Microsoft.UI.Xaml;
using TransGui.Services;
using TransGui.Themes;

namespace TransGui;

public partial class App : Application
{
    private readonly string[] _args;

    public App(string[] args)
    {
        _args = args;
        AppTheme.Choose(this);
        InitializeComponent();
        UnhandledException += (_, e) => AppEnvironment.LogError(e.Exception);
    }

    public static MainWindow Window { get; private set; } = null!;

    protected override void OnLaunched(LaunchActivatedEventArgs e)
    {
        try
        {
            AppTheme.LoadResources(this);
            Window = new MainWindow();
            Window.Start(_args);
        }
        catch (Exception x)
        {
            // Without a window the process would stay behind invisibly.
            AppEnvironment.LogError(x);
            Environment.Exit(1);
        }
    }
}
