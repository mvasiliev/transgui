using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TransGui.Controls;
using TransGui.Core;
using TransGui.Services;

namespace TransGui.Dialogs;

/// <summary>Remote folder text with a list of recent folders, Browse (through path mappings) and Delete.</summary>
/// <remarks>
/// This is a TextBox and not an editable ComboBox: the Text of a ComboBox is only updated when the input is
/// committed, so a dialog could read the previous folder instead of the one on the screen.
/// </remarks>
internal sealed partial class RemoteFolderBox : UserControl
{
    private readonly TextBox _text;
    private readonly FolderHistory _history;

    public event Action? Changed;

    public RemoteFolderBox(FolderHistory history, PathMapper map, string initial, Action<string> error)
    {
        _history = history;
        _text = Ui.Text(initial);
        _text.IsSpellCheckEnabled = false;
        _text.TextChanged += (_, _) => Changed?.Invoke();
        _text.Loaded += (_, _) => _text.SelectAll();

        var menu = new MenuFlyout { Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.BottomEdgeAlignedRight };
        var recent = IconButton("\uE70D", "Destination folder");
        recent.Flyout = menu;
        menu.Opening += (_, _) =>
        {
            menu.Items.Clear();
            foreach (var path in Recent())
            {
                var item = new MenuFlyoutItem { Text = path };
                item.Click += (_, _) => Path = path;
                menu.Items.Add(item);
            }
        };
        recent.IsEnabled = history.Items.Count > 0;

        var browse = new Button { Content = Loc.T("Browse...") };
        browse.Click += async (_, _) =>
        {
            if (await Shell.PickFolderAsync() is not { } local) return;
            if (map.ToRemote(local) is { } remote) Path = remote;
            else error(Loc.T("Unable to find path mapping.\nUse the application's options to setup path mappings."));
        };
        var delete = IconButton("\uE74D", "Delete destination folder");
        delete.Click += (_, _) =>
        {
            if (history.Find(Path) is { } e) history.Items.Remove(e);
            Path = Recent().FirstOrDefault() ?? "";
            recent.IsEnabled = history.Items.Count > 0;
        };
        Content = Ui.Fill(_text, recent, browse, delete);
    }

    public string Path
    {
        get => PathMapper.Correct(_text.Text.Trim());
        private set => _text.Text = value;
    }

    public string FileTemplate => _history.Find(Path)?.Template ?? "";

    private IEnumerable<string> Recent() => _history.Items.Select(e => e.Path).Order(StringComparer.CurrentCultureIgnoreCase);

    private static Button IconButton(string glyph, string name)
    {
        var button = new Button { Content = new FontIcon { Glyph = glyph, FontSize = 14 } };
        ToolTipService.SetToolTip(button, Loc.T(name));
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(button, Loc.T(name));
        return button;
    }
}

internal sealed partial class MoveTorrentDialog : AppDialog
{
    private readonly RemoteFolderBox _folder;
    private readonly CheckBox _move;

    public string Folder => _folder.Path;
    public bool MoveData => _move.On();

    public MoveTorrentDialog(FolderHistory history, PathMapper map, string current) : base("Torrent data location", 560)
    {
        _folder = new RemoteFolderBox(history, map, current, m => ShowMessage(m));
        _move = Ui.Check("Move torrent data from current location to new location", true);
        SetBody(Ui.Column(Ui.Label("New location for torrent data:"), _folder, _move));
        OnPrimary("OK", () =>
        {
            if (Folder.Length > 0) return true;
            ShowMessage(Loc.T("No torrent location was specified."));
            return false;
        });
    }
}
