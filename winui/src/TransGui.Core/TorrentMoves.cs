namespace TransGui.Core;

/// <summary>
/// Follows data moves until the daemon reports the new folder. The daemon only confirms that it accepted
/// the request; it reports neither progress nor the end of a move.
/// </summary>
public sealed class TorrentMoves
{
    private sealed record Move(string Target, string PriorError);

    public sealed record Result(IReadOnlyList<Torrent> Completed, IReadOnlyList<Torrent> Failed);

    /// <summary>Time with answers from the daemon after which a missing confirmation is suspicious.</summary>
    public static readonly TimeSpan OverdueAfter = TimeSpan.FromMinutes(2);

    private static readonly TimeSpan MaxStep = TimeSpan.FromSeconds(5);
    private readonly Dictionary<int, Move> _moves = [];
    private TimeSpan _waited;
    private DateTime _last;

    public int Count => _moves.Count;
    public bool Overdue => Count > 0 && _waited >= OverdueAfter;
    public IReadOnlyList<string> Targets => _moves.Values.Select(m => m.Target).Distinct().ToList();
    public IReadOnlyCollection<int> Ids => _moves.Keys;

    public void Start(IEnumerable<Torrent> torrents, string target, DateTime? now = null)
    {
        foreach (var t in torrents)
        {
            if (Same(t.Path, target)) continue;
            _moves[t.Id] = new Move(target, t.LocalError);
            t.IsMoving = true;
        }
        _waited = TimeSpan.Zero;
        _last = now ?? DateTime.UtcNow;
    }

    /// <summary>Forgets moves, for example because the request was rejected.</summary>
    public void Cancel(TorrentStore store, IEnumerable<int> ids)
    {
        foreach (var id in ids.ToList())
            if (_moves.Remove(id) && store.Find(id) is { } t) t.IsMoving = false;
    }

    /// <summary>Checks the pending moves after the store was refreshed.</summary>
    public Result Update(TorrentStore store, DateTime? now = null)
    {
        var time = now ?? DateTime.UtcNow;
        // The daemon may not answer at all while it copies files; that time says nothing about a failure.
        var step = time - _last;
        _waited += step < MaxStep ? step : MaxStep;
        _last = time;
        List<Torrent> completed = [], failed = [];
        foreach (var (id, move) in _moves.ToList())
        {
            var t = store.Find(id);
            if (t is null) { _moves.Remove(id); continue; }
            if (Same(t.Path, move.Target)) completed.Add(t);
            else if (t.LocalError.Length > 0 && t.LocalError != move.PriorError) failed.Add(t);
            else continue;
            _moves.Remove(id);
            t.IsMoving = false;
        }
        // Several torrents are moved one after the other.
        if (completed.Count > 0) _waited = TimeSpan.Zero;
        return new Result(completed, failed);
    }

    private static bool Same(string? a, string b) => a is not null && Normalize(a).Equals(Normalize(b), StringComparison.Ordinal);

    private static string Normalize(string path) => PathMapper.TrimTrailing(path.Replace('\\', '/'));
}
