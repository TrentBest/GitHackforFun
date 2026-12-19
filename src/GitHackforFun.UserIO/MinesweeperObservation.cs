using System.Text.Json.Serialization;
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
        State = cell.State.ToString();

        if (cell.State == CellState.Revealed)
        {
            IsMine = cell.IsMine;
            AdjacentMines = cell.IsMine ? null : cell.AdjacentMines;
        }
    }

    [JsonPropertyName("row")]
    public int Row { get; }
    [JsonPropertyName("column")]
    public int Column { get; }
    [JsonPropertyName("state")]
    public string State { get; }
    [JsonPropertyName("isMine")]
    public bool? IsMine { get; }
    [JsonPropertyName("adjacentMines")]
    public int? AdjacentMines { get; }
}

/// <summary>
/// Versioned, safe observation contract for external participants such as Hermit.
/// It exposes the same live session/revision and player-visible board, never hidden mine truth.
/// </summary>
public sealed class MinesweeperObservation
{
    public const string CurrentContractVersion = "1.0.0";

    internal MinesweeperObservation(MinesweeperSession session)
    {
        SessionId = session.SessionId;
        Revision = session.Game.Revision;
        Width = session.Game.Configuration.Width;
        Height = session.Game.Configuration.Height;
        MineCount = session.Game.Configuration.MineCount;
        FlagCount = session.Game.FlagCount;
        RemainingSafeCells = session.Game.RemainingSafeCells;
        Status = session.Game.Status.ToString();
        Cells = Array.AsReadOnly(session.Game.GetCells()
            .Select(cell => new MinesweeperCellObservation(cell))
            .ToArray());
    }

    [JsonPropertyName("contractVersion")]
    public string ContractVersion => CurrentContractVersion;
    [JsonPropertyName("gameType")]
    public string GameType => "minesweeper";
    [JsonPropertyName("sessionId")]
    public Guid SessionId { get; }
    [JsonPropertyName("revision")]
    public long Revision { get; }
    [JsonPropertyName("width")]
    public int Width { get; }
    [JsonPropertyName("height")]
    public int Height { get; }
    [JsonPropertyName("mineCount")]
    public int MineCount { get; }
    [JsonPropertyName("flagCount")]
    public int FlagCount { get; }
    [JsonPropertyName("remainingSafeCells")]
    public int RemainingSafeCells { get; }
    [JsonPropertyName("status")]
    public string Status { get; }
    [JsonPropertyName("cells")]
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
        return session.ExecuteAtomically(() => new MinesweeperObservation(session));
    }
}
