using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TransGui.Core;
using TransGui.Dialogs;

namespace TransGui;

/// <summary>Shows data moves, which run on the daemon and can take a long time.</summary>
public sealed partial class MainWindow
{
    // A daemon that copies between disks may not answer at all until it is done.
    private static readonly TimeSpan MoveTimeout = TimeSpan.FromHours(1);
    private static readonly TimeSpan ResultTime = TimeSpan.FromSeconds(6);

    private readonly TorrentMoves _moves = new();
    // Null when no move runs or when the user hid the dialog; the bar is used then.
    private MovingDialog? _moveDialog;
    private DispatcherQueueTimer _moveTimer = null!, _moveResultTimer = null!;

    private void InitMoves()
    {
        _moveTimer = DispatcherQueue.CreateTimer();
        _moveTimer.Interval = TimeSpan.FromSeconds(1);
        _moveTimer.Tick += (_, _) =>
        {
            if (!Connected || _session!.Client.PendingFor > TimeSpan.Zero) return;
            _session.RequestFullInfo = true;
            _session.Refresh(true, false);
        };
        _moveResultTimer = DispatcherQueue.CreateTimer();
        _moveResultTimer.Interval = ResultTime;
        _moveResultTimer.IsRepeating = false;
        _moveResultTimer.Tick += (_, _) => MoveBar.IsOpen = false;
        // Closing the "not confirmed" warning stops waiting for the move.
        MoveBar.CloseButtonClick += (_, _) => { if (_moves.Count > 0) StopMoves(_moves.Ids); };
    }

    private void StartMoves(IReadOnlyList<Torrent> torrents, string target)
    {
        _moves.Start(torrents, target);
        if (_moves.Count == 0) return;
        _session!.Client.MinTimeout = MoveTimeout;
        _moveTimer.Start();
        if (_moveDialog is null) Run(ShowMoveDialogAsync);
        ShowMoving();
        Torrents.RefreshVisible();
    }

    private async Task ShowMoveDialogAsync()
    {
        var d = _moveDialog = new MovingDialog();
        MoveBar.IsOpen = false;
        await d.ShowAsync();
        if (_moveDialog == d) _moveDialog = null;
        // Hidden by the user: the bar takes over.
        if (!d.Finished && _moves.Count > 0) ShowMoving();
    }

    private void CancelMoves(IEnumerable<Torrent> torrents)
    {
        if (_moves.Count == 0) return;
        StopMoves(torrents.Select(t => t.Id));
        if (_moves.Count == 0) MoveBar.IsOpen = false;
        else ShowMoving();
    }

    private void StopMoves(IEnumerable<int> ids)
    {
        _moves.Cancel(_store, ids);
        EndMovesIfDone();
        Torrents.RefreshVisible();
    }

    private void ClearMoves()
    {
        if (_moves.Count == 0) return;
        _moves.Cancel(_store, _moves.Ids);
        EndMovesIfDone();
        MoveBar.IsOpen = false;
    }

    private void EndMovesIfDone()
    {
        if (_moves.Count > 0) return;
        _moveTimer.Stop();
        var dialog = _moveDialog;
        _moveDialog = null;
        dialog?.Finish();
        _session?.Client.MinTimeout = TimeSpan.Zero;
    }

    /// <summary>Called after each refresh of the torrent list.</summary>
    private void UpdateMoves()
    {
        if (_moves.Count == 0) return;
        var (completed, failed) = _moves.Update(_store);
        // The General page shows the status, too.
        if (completed.Count + failed.Count > 0) _session?.Refresh(false);
        var popup = _moveDialog is not null;
        EndMovesIfDone();
        if (failed.Count > 0)
        {
            var text = string.Join("\n", failed.Take(5).Select(t => $"{t.Name}: {t.LocalError}"));
            // Told in the same way as the move was shown.
            if (popup) Run(() => Message.ShowAsync(text, Loc.T("Error")));
            else ShowMoveBar(InfoBarSeverity.Error, text, false, true);
            if (popup && _moves.Count > 0) ShowMoving();
        }
        else if (_moves.Count > 0)
        {
            // An error stays visible until it is closed.
            if (MoveBar.Severity != InfoBarSeverity.Error || !MoveBar.IsOpen) ShowMoving();
        }
        else if (completed.Count > 0)
        {
            if (MoveBar.Severity == InfoBarSeverity.Error && MoveBar.IsOpen) return;
            ShowMoveBar(InfoBarSeverity.Success, completed.Count == 1
                ? Loc.F("'%s' was moved to %s", completed[0].Name, completed[0].Path ?? "")
                : Loc.T("The torrents were moved."), false, true);
            _moveResultTimer.Start();
        }
        else MoveBar.IsOpen = false;
    }

    private void ShowMoving()
    {
        var targets = _moves.Targets;
        var what = _moves.Count == 1 ? $"'{_store.Find(_moves.Ids.First())?.Name}'" : Loc.F("%d torrents", _moves.Count);
        var text = targets.Count == 1 ? Loc.F("Moving %s to %s", what, targets[0]) : Loc.F("Moving %s", what);
        var warning = _moves.Overdue
            ? Loc.T("The server has not confirmed the move yet. It may still be copying, or it may not be allowed to write to this folder.") : "";
        if (_moveDialog is { } d) d.Update(text, warning);
        else if (warning.Length > 0) ShowMoveBar(InfoBarSeverity.Warning, text + "\n" + warning, true, true);
        else ShowMoveBar(InfoBarSeverity.Informational, text, true, false);
    }

    private void ShowMoveBar(InfoBarSeverity severity, string text, bool busy, bool closable)
    {
        _moveResultTimer.Stop();
        MoveBar.Severity = severity;
        if (MoveBar.Message != text) MoveBar.Message = text;
        MoveBar.IsClosable = closable;
        MoveProgress.IsIndeterminate = busy;
        MoveProgress.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        MoveBar.IsOpen = true;
    }
}
