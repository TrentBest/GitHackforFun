using TheSingularityWorkshop.FSM_UserIO;

namespace GitHackforFun.UserIO;

/// <summary>Application-owned semantic names carried through the FSM_UserIO contract.</summary>
public static class MinesweeperIntentNames
{
    public const string RevealCell = "githackforfun.minesweeper.reveal-cell";
    public const string ToggleFlag = "githackforfun.minesweeper.toggle-flag";
    public const string ChordCell = "githackforfun.minesweeper.chord-cell";
}

/// <summary>Input actions understood by the Minesweeper application, independent of a physical device.</summary>
public enum MinesweeperInputAction
{
    RevealCell,
    ToggleFlag,
    ChordCell
}

/// <summary>A validated, row/column address in the authoritative Minesweeper board.</summary>
public readonly record struct CellAddress
{
    public CellAddress(int row, int column)
    {
        if (row < 0)
            throw new ArgumentOutOfRangeException(nameof(row), "Row cannot be negative.");
        if (column < 0)
            throw new ArgumentOutOfRangeException(nameof(column), "Column cannot be negative.");

        Row = row;
        Column = column;
    }

    public int Row { get; }
    public int Column { get; }
}

/// <summary>
/// An application request pairing FSM_UserIO semantic intent with its typed domain target.
/// The request is data only; it is not authorization and does not mutate the game.
/// </summary>
public sealed class MinesweeperIntentRequest
{
    public MinesweeperIntentRequest(SemanticIntent intent, CellAddress cell)
    {
        Intent = intent ?? throw new ArgumentNullException(nameof(intent));
        Cell = cell;
    }

    public SemanticIntent Intent { get; }
    public CellAddress Cell { get; }
}

/// <summary>
/// Translates GUI command identities or device-neutral application actions into FSM_UserIO semantic intent.
/// Physical keyboard, pointer, touch, voice, and controller adapters remain host-owned.
/// </summary>
public static class MinesweeperIntentAdapter
{
    public static MinesweeperIntentRequest Translate(
        MinesweeperInputAction action,
        int row,
        int column)
    {
        var cell = new CellAddress(row, column);
        var intent = action switch
        {
            MinesweeperInputAction.RevealCell => new SemanticIntent(MinesweeperIntentNames.RevealCell),
            MinesweeperInputAction.ToggleFlag => new SemanticIntent(MinesweeperIntentNames.ToggleFlag),
            MinesweeperInputAction.ChordCell => new SemanticIntent(MinesweeperIntentNames.ChordCell),
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "Unsupported Minesweeper input action.")
        };

        return new MinesweeperIntentRequest(intent, cell);
    }

    /// <summary>Translates the command ID declared by GUI.Core into the matching FSM_UserIO request.</summary>
    public static MinesweeperIntentRequest TranslateCommand(string commandId, int row, int column)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(commandId);
        var action = commandId switch
        {
            MinesweeperIntentNames.RevealCell => MinesweeperInputAction.RevealCell,
            MinesweeperIntentNames.ToggleFlag => MinesweeperInputAction.ToggleFlag,
            MinesweeperIntentNames.ChordCell => MinesweeperInputAction.ChordCell,
            _ => throw new ArgumentException($"Unsupported Minesweeper GUI command '{commandId}'.", nameof(commandId))
        };

        return Translate(action, row, column);
    }
}
