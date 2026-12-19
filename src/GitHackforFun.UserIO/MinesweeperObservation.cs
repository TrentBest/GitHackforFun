using GitHackforFun.Core.Minesweeper;

namespace GitHackforFun.UserIO;

/// <summary>
/// A deliberately redacted, read-only view of one Minesweeper cell.
/// Hidden and flagged cells never disclose whether they contain a mine or any adjacency count.
/// </summary>
public sealed class MinesweeperCellObservation
{
    internal MinesweeperCellObservation(CellSnapshot cell)
    {
        Row = cell.Row;
        Column = cell.Column;
        State = cell.State;

        if (cell.State == CellState.Revealed)
        {
            IsMine = cell.IsMine;
            AdjacentMines = cell.IsMine ? null : cell.AdjacentMines;
        }
    }

    public int Row { get; }
    public int Column { get; }
    public CellState State { get; }
    public bool? IsMine { get; }
    public int? AdjacentMines { get; }
}

/// <summary>
/// Safe observation contract for external participants such as Hermit.
/// It exposes the same live session/revision and player-visible board, never hidden mine truth.
/// </summary>
public sealed class MinesweeperObservation
{
    internal MinesweeperObservation(MinesweeperSession session)
    {
        SessionId = session.SessionId;
        Revision = session.Game.Revision;
        Width = session.Game.Configuration.Width;
        Height = session.Game.Configuration.Height;
        MineCount = session.Game.Configuration.MineCount;
        FlagCount = session.Game.FlagCount;
        RemainingSafeCells = session.Game.RemainingSafeCells;
        Status = session.Game.Status;
        Cells = Array.AsReadOnly(session.Game.GetCells()
            .Select(cell => new MinesweeperCellObservation(cell))
            .ToArray());
    }

    public Guid SessionId { get; }
    public long Revision { get; }
    public int Width { get; }
    public int Height { get; }
    public int MineCount { get; }
    public int FlagCount { get; }
    public int RemainingSafeCells { get; }
    public GameStatus Status { get; }
    public IReadOnlyList<MinesweeperCellObservation> Cells { get; }
}

/// <summary>
/// Projects the authoritative Core session into the information a participant is allowed to observe.
/// This is a read-only projection; authorization and action dispatch remain separate host responsibilities.
/// </summary>
public static class MinesweeperObservationProjector
{
    public static MinesweeperObservation Observe(MinesweeperSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new MinesweeperObservation(session);
    }
}
