using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TransGui.Controls;
using TransGui.Core;

namespace TransGui.Dialogs;

/// <summary>Shown while the daemon moves data. It can be hidden without stopping the move.</summary>
internal sealed partial class MovingDialog : AppDialog
{
    private readonly TextBlock _text = new() { TextWrapping = TextWrapping.Wrap };
    private bool _opened;

    /// <summary>True when the move has ended, false while it runs or after the user hid the dialog.</summary>
    public bool Finished { get; private set; }

    public MovingDialog() : base("Moving torrent data", 460)
    {
        CloseButtonText = Loc.T("Hide");
        DefaultButton = ContentDialogButton.Close;
        var note = Ui.Label("The server does not report the progress. If you hide this window, the move continues.");
        note.TextWrapping = TextWrapping.Wrap;
        note.Foreground = Ui.Brush("TextFillColorSecondaryBrush");
        SetBody(Ui.Column(_text, new ProgressBar { IsIndeterminate = true, Margin = new Thickness(0, 4, 0, 4) }, note));
        Opened += (_, _) =>
        {
            _opened = true;
            // The move may have ended while the dialog was still opening.
            if (Finished) Hide();
        };
    }

    public void Update(string text, string warning)
    {
        if (_text.Text != text) _text.Text = text;
        ShowMessage(warning, InfoBarSeverity.Warning);
    }

    public void Finish()
    {
        Finished = true;
        if (_opened) Hide();
    }
}
