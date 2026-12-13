using System;
using System.Collections.Generic;
using System.Linq;

namespace GitHackforFun.Core.Minesweeper;

/// <summary>Validated dimensions and mine count for a Minesweeper board.</summary>
public sealed class BoardConfiguration
{
    public BoardConfiguration(int width, int height, int mineCount)
    {
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width), "Width must be positive.");
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height), "Height must be positive.");
        var cellCount = (long)width * height;
        if (cellCount > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(width), "Board area must fit within the supported cell index range.");
        if (mineCount <= 0 || mineCount >= cellCount)
            throw new ArgumentOutOfRangeException(nameof(mineCount), "Mine count must be positive and smaller than the board.");

        Width = width;
        Height = height;
        MineCount = mineCount;
    }

    public int Width { get; }
    public int Height { get; }
    public int MineCount { get; }
}

public enum CellState
{
    Hidden,
    Flagged,
    Revealed
}

public enum GameStatus
{
    InProgress,
    Won,
    Lost
}

/// <summary>An immutable view of one board cell.</summary>
public sealed class CellSnapshot
{
    internal CellSnapshot(int row, int column, bool isMine, int adjacentMines, CellState state)
    {
        Row = row;
        Column = column;
        IsMine = isMine;
        AdjacentMines = adjacentMines;
        State = state;
    }

    public int Row { get; }
    public int Column { get; }
    public bool IsMine { get; }
    public int AdjacentMines { get; }
    public CellState State { get; }
}

/// <summary>
/// Deterministic, UI-independent Minesweeper rules. The supplied seed makes a board reproducible
/// within the runtime's Random implementation. Presentation and FSM orchestration belong outside this type.
/// </summary>
public sealed class MinesweeperGame
{
    private readonly bool[,] _mines;
    private readonly int[,] _adjacentMines;
    private readonly CellState[,] _states;
    private int _revealedSafeCells;
    private Random _random;
    private readonly int _seed;
    private readonly bool[,] _initialMines;
    private readonly bool _ensureFirstRevealSafe;
    private bool _hasRevealed;
    private long _revision;

    private MinesweeperGame(BoardConfiguration configuration, int seed, bool ensureFirstRevealSafe)
    {
        Configuration = configuration;
        _seed = seed;
        _random = new Random(seed);
        _ensureFirstRevealSafe = ensureFirstRevealSafe;
        _mines = new bool[configuration.Height, configuration.Width];
        _adjacentMines = new int[configuration.Height, configuration.Width];
        _states = new CellState[configuration.Height, configuration.Width];
        PlaceMines(seed);
        CalculateAdjacentCounts();
        _initialMines = (bool[,])_mines.Clone();
    }

    public BoardConfiguration Configuration { get; }
    public GameStatus Status { get; private set; } = GameStatus.InProgress;
    public int FlagCount { get; private set; }
    public long Revision => _revision;
    public int RemainingSafeCells => Configuration.Width * Configuration.Height - Configuration.MineCount - _revealedSafeCells;

    public static MinesweeperGame Create(BoardConfiguration configuration, int seed, bool ensureFirstRevealSafe = true)
    {
        if (configuration is null) throw new ArgumentNullException(nameof(configuration));
        return new MinesweeperGame(configuration, seed, ensureFirstRevealSafe);
    }

    public CellSnapshot GetCell(int row, int column)
    {
        ValidateCoordinates(row, column);
        return Snapshot(row, column);
    }

    public IReadOnlyList<CellSnapshot> GetCells()
    {
        var cells = new List<CellSnapshot>(Configuration.Width * Configuration.Height);
        for (var row = 0; row < Configuration.Height; row++)
            for (var column = 0; column < Configuration.Width; column++)
                cells.Add(Snapshot(row, column));
        return cells.AsReadOnly();
    }

    /// <summary>Flags a hidden cell or removes its flag. Returns false when the action is not legal.</summary>
    public bool ToggleFlag(int row, int column)
    {
        ValidateCoordinates(row, column);
        if (Status != GameStatus.InProgress || _states[row, column] == CellState.Revealed)
            return false;

        if (_states[row, column] == CellState.Flagged)
        {
            _states[row, column] = CellState.Hidden;
            FlagCount--;
        }
        else
        {
            _states[row, column] = CellState.Flagged;
            FlagCount++;
        }

        _revision++;
        return true;
    }

    /// <summary>
    /// Restores the original seeded mine layout and clears all player progress.
    /// The game instance and its monotonic revision remain continuous.
    /// </summary>
    public void Reset()
    {
        Array.Copy(_initialMines, _mines, _mines.Length);
        Array.Clear(_adjacentMines, 0, _adjacentMines.Length);
        Array.Clear(_states, 0, _states.Length);
        _random = new Random(_seed);
        _revealedSafeCells = 0;
        FlagCount = 0;
        Status = GameStatus.InProgress;
        _hasRevealed = false;
        CalculateAdjacentCounts();
        _revision++;
    }

    /// <summary>
    /// Reveals a cell. Revealing a zero-adjacent-mine cell recursively reveals its safe neighbors.
    /// A mine ends the game and exposes all mine locations.
    /// </summary>
    public IReadOnlyList<CellSnapshot> Reveal(int row, int column)
    {
        ValidateCoordinates(row, column);
        if (Status != GameStatus.InProgress || _states[row, column] != CellState.Hidden)
            return Array.Empty<CellSnapshot>();

        _revision++;
        return RevealCore(row, column);
    }

    /// <summary>
    /// Reveals the hidden neighbors of an already revealed numbered cell when the adjacent
    /// flag count matches its displayed hazard count. One chord is one accepted game mutation.
    /// Incorrectly placed flags can expose a mine and end the game, as in classic Minesweeper.
    /// </summary>
    public IReadOnlyList<CellSnapshot> Chord(int row, int column)
    {
        ValidateCoordinates(row, column);
        if (Status != GameStatus.InProgress ||
            _states[row, column] != CellState.Revealed ||
            _adjacentMines[row, column] == 0)
            return Array.Empty<CellSnapshot>();

        var adjacentFlags = 0;
        var targets = new List<(int Row, int Column)>();
        for (var dr = -1; dr <= 1; dr++)
        for (var dc = -1; dc <= 1; dc++)
        {
            if (dr == 0 && dc == 0) continue;
            var neighborRow = row + dr;
            var neighborColumn = column + dc;
            if (!InBounds(neighborRow, neighborColumn)) continue;

            if (_states[neighborRow, neighborColumn] == CellState.Flagged)
                adjacentFlags++;
            else if (_states[neighborRow, neighborColumn] == CellState.Hidden)
                targets.Add((neighborRow, neighborColumn));
        }

        if (adjacentFlags != _adjacentMines[row, column] || targets.Count == 0)
            return Array.Empty<CellSnapshot>();

        _revision++;
        var changed = new List<CellSnapshot>();
        foreach (var target in targets)
        {
            if (Status != GameStatus.InProgress) break;
            if (_states[target.Row, target.Column] != CellState.Hidden) continue;
            changed.AddRange(RevealCore(target.Row, target.Column));
        }

        return changed.AsReadOnly();
    }

    private IReadOnlyList<CellSnapshot> RevealCore(int row, int column)
    {
        if (!_hasRevealed)
        {
            _hasRevealed = true;
            if (_ensureFirstRevealSafe && _mines[row, column])
                RelocateFirstRevealMine(row, column);
        }

        var changed = new List<CellSnapshot>();
        if (_mines[row, column])
        {
            Status = GameStatus.Lost;
            for (var r = 0; r < Configuration.Height; r++)
            for (var c = 0; c < Configuration.Width; c++)
            {
                if (_mines[r, c] && _states[r, c] != CellState.Revealed)
                {
                    if (_states[r, c] == CellState.Flagged)
                        FlagCount--;
                    _states[r, c] = CellState.Revealed;
                    changed.Add(Snapshot(r, c));
                }
            }
            return changed.AsReadOnly();
        }

        var pending = new Queue<(int Row, int Column)>();
        pending.Enqueue((row, column));

        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            if (!InBounds(current.Row, current.Column) ||
                _states[current.Row, current.Column] != CellState.Hidden ||
                _mines[current.Row, current.Column])
                continue;

            _states[current.Row, current.Column] = CellState.Revealed;
            _revealedSafeCells++;
            changed.Add(Snapshot(current.Row, current.Column));

            if (_adjacentMines[current.Row, current.Column] == 0)
            {
                for (var dr = -1; dr <= 1; dr++)
                for (var dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    var nextRow = current.Row + dr;
                    var nextColumn = current.Column + dc;
                    if (InBounds(nextRow, nextColumn) && _states[nextRow, nextColumn] == CellState.Hidden)
                        pending.Enqueue((nextRow, nextColumn));
                }
            }
        }

        if (_revealedSafeCells == Configuration.Width * Configuration.Height - Configuration.MineCount)
            Status = GameStatus.Won;

        return changed.AsReadOnly();
    }

    private void PlaceMines(int seed)
    {
        var total = Configuration.Width * Configuration.Height;
        var positions = Enumerable.Range(0, total).ToArray();

        // Partial Fisher-Yates shuffle: select unique mine locations without retry loops.
        for (var index = 0; index < Configuration.MineCount; index++)
        {
            var selected = _random.Next(index, total);
            (positions[index], positions[selected]) = (positions[selected], positions[index]);
            var position = positions[index];
            _mines[position / Configuration.Width, position % Configuration.Width] = true;
        }
    }

    private void RelocateFirstRevealMine(int row, int column)
    {
        var safePositions = new List<int>();
        for (var r = 0; r < Configuration.Height; r++)
        for (var c = 0; c < Configuration.Width; c++)
        {
            if ((r != row || c != column) && !_mines[r, c])
                safePositions.Add(r * Configuration.Width + c);
        }

        // The board configuration guarantees at least one safe destination.
        var destination = safePositions[_random.Next(safePositions.Count)];
        _mines[row, column] = false;
        _mines[destination / Configuration.Width, destination % Configuration.Width] = true;
        CalculateAdjacentCounts();
    }

    private void CalculateAdjacentCounts()
    {
        for (var row = 0; row < Configuration.Height; row++)
        for (var column = 0; column < Configuration.Width; column++)
        {
            if (_mines[row, column])
            {
                // A cell may become a mine when the first-reveal safety rule relocates one.
                // Clear its former safe-cell count so snapshots always describe the current layout.
                _adjacentMines[row, column] = 0;
                continue;
            }

            var count = 0;
            for (var dr = -1; dr <= 1; dr++)
            for (var dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0) continue;
                var neighborRow = row + dr;
                var neighborColumn = column + dc;
                if (InBounds(neighborRow, neighborColumn) && _mines[neighborRow, neighborColumn])
                    count++;
            }
            _adjacentMines[row, column] = count;
        }
    }

    private CellSnapshot Snapshot(int row, int column) =>
        new(row, column, _mines[row, column], _adjacentMines[row, column], _states[row, column]);

    private bool InBounds(int row, int column) =>
        row >= 0 && row < Configuration.Height && column >= 0 && column < Configuration.Width;

    private void ValidateCoordinates(int row, int column)
    {
        if (!InBounds(row, column))
            throw new ArgumentOutOfRangeException(nameof(row), $"Cell ({row}, {column}) is outside the board.");
    }
}
