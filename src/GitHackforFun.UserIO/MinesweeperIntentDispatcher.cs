using GitHackforFun.Core.Minesweeper;

namespace GitHackforFun.UserIO;

/// <summary>Host-supplied authorization boundary for a Minesweeper intent.</summary>
/// <remarks>
/// Implementations decide whether the current host/user/session may perform the requested action.
/// The dispatcher does not authenticate identities or provide a permissive default authorizer.
/// </remarks>
public interface IMinesweeperIntentAuthorizer
{
    bool IsAuthorized(MinesweeperSession session, MinesweeperIntentRequest request);
}

public enum MinesweeperDispatchStatus
{
    Applied,
    Denied,
    Unsupported,
    Rejected
}

/// <summary>Immutable outcome of dispatching one semantic intent into a live session.</summary>
public sealed class MinesweeperDispatchResult
{
    internal MinesweeperDispatchResult(
        MinesweeperDispatchStatus status,
        long gameRevision,
        IReadOnlyList<CellSnapshot> changedCells)
    {
        Status = status;
        GameRevision = gameRevision;
        ChangedCells = Array.AsReadOnly(changedCells.ToArray());
    }

    public MinesweeperDispatchStatus Status { get; }
    public long GameRevision { get; }
    public IReadOnlyList<CellSnapshot> ChangedCells { get; }
    public bool WasApplied => Status == MinesweeperDispatchStatus.Applied;
}

/// <summary>
/// Applies recognized, authorized FSM_UserIO intents to the authoritative Minesweeper session.
/// This is an application dispatcher, not a physical input adapter or identity provider.
/// </summary>
public static class MinesweeperIntentDispatcher
{
    public static MinesweeperDispatchResult Dispatch(
        MinesweeperSession session,
        MinesweeperIntentRequest request,
        IMinesweeperIntentAuthorizer authorizer)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(authorizer);

        return session.ExecuteAtomically(() => DispatchCore(session, request, authorizer));
    }

    private static MinesweeperDispatchResult DispatchCore(
        MinesweeperSession session,
        MinesweeperIntentRequest request,
        IMinesweeperIntentAuthorizer authorizer)
    {
        var action = request.Intent.Name switch
        {
            MinesweeperIntentNames.RevealCell => MinesweeperInputAction.RevealCell,
            MinesweeperIntentNames.ToggleFlag => MinesweeperInputAction.ToggleFlag,
            MinesweeperIntentNames.ChordCell => MinesweeperInputAction.ChordCell,
            _ => (MinesweeperInputAction?)null
        };

        if (action is null)
            return Result(session, MinesweeperDispatchStatus.Unsupported);

        var cell = request.Cell;
        if (cell.Row >= session.Game.Configuration.Height ||
            cell.Column >= session.Game.Configuration.Width)
            return Result(session, MinesweeperDispatchStatus.Rejected);

        if (!authorizer.IsAuthorized(session, request))
            return Result(session, MinesweeperDispatchStatus.Denied);

        if (action == MinesweeperInputAction.ChordCell)
        {
            var changed = session.Game.Chord(cell.Row, cell.Column);
            return changed.Count == 0
                ? Result(session, MinesweeperDispatchStatus.Rejected)
                : Result(session, MinesweeperDispatchStatus.Applied, changed);
        }

        if (action == MinesweeperInputAction.RevealCell)
        {
            var changed = session.Game.Reveal(cell.Row, cell.Column);
            return changed.Count == 0
                ? Result(session, MinesweeperDispatchStatus.Rejected)
                : Result(session, MinesweeperDispatchStatus.Applied, changed);
        }

        if (!session.Game.ToggleFlag(cell.Row, cell.Column))
            return Result(session, MinesweeperDispatchStatus.Rejected);

        return Result(
            session,
            MinesweeperDispatchStatus.Applied,
            new[] { session.Game.GetCell(cell.Row, cell.Column) });
    }

    private static MinesweeperDispatchResult Result(
        MinesweeperSession session,
        MinesweeperDispatchStatus status,
        IReadOnlyList<CellSnapshot>? changedCells = null) =>
        new(status, session.Game.Revision, changedCells ?? Array.Empty<CellSnapshot>());
}
