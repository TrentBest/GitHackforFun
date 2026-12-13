using GitHackforFun.Core.Minesweeper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Core.Tests;

[TestClass]
public class MinesweeperGameTests
{
    [TestMethod]
    public void SameSeedProducesSameMineLayout()
    {
        var configuration = new BoardConfiguration(12, 9, 17);
        var first = MinesweeperGame.Create(configuration, 2026);
        var second = MinesweeperGame.Create(configuration, 2026);

        CollectionAssert.AreEqual(
            first.GetCells().Select(cell => cell.IsMine).ToArray(),
            second.GetCells().Select(cell => cell.IsMine).ToArray());
    }

    [TestMethod]
    public void BoardContainsExactlyConfiguredMineCount()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(8, 8, 11), 42);

        Assert.AreEqual(11, game.GetCells().Count(cell => cell.IsMine));
    }

    [TestMethod]
    public void AdjacentCountsMatchNeighboringMines()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(7, 5, 8), 73);
        var cells = game.GetCells();

        foreach (var cell in cells.Where(cell => !cell.IsMine))
        {
            var expected = cells.Count(other =>
                other.IsMine &&
                Math.Abs(other.Row - cell.Row) <= 1 &&
                Math.Abs(other.Column - cell.Column) <= 1);
            Assert.AreEqual(expected, cell.AdjacentMines, $"Incorrect count at ({cell.Row}, {cell.Column}).");
        }
    }

    [TestMethod]
    public void FlagCanBeAddedAndRemovedAndPreventsReveal()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(5, 5, 4), 9);

        Assert.IsTrue(game.ToggleFlag(0, 0));
        Assert.AreEqual(CellState.Flagged, game.GetCell(0, 0).State);
        Assert.AreEqual(1, game.FlagCount);
        Assert.AreEqual(0, game.Reveal(0, 0).Count);

        Assert.IsTrue(game.ToggleFlag(0, 0));
        Assert.AreEqual(CellState.Hidden, game.GetCell(0, 0).State);
        Assert.AreEqual(0, game.FlagCount);
    }

    [TestMethod]
    public void RevealingMineLosesAndExposesMines()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(6, 6, 7), 123, ensureFirstRevealSafe: false);
        var mine = game.GetCells().First(cell => cell.IsMine);

        game.Reveal(mine.Row, mine.Column);

        Assert.AreEqual(GameStatus.Lost, game.Status);
        Assert.IsTrue(game.GetCells().Where(cell => cell.IsMine).All(cell => cell.State == CellState.Revealed));
        Assert.AreEqual(0, game.Reveal(0, 0).Count);
    }

    [TestMethod]
    public void LossClearsFlagsOnMinesThatBecomeRevealed()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(7, 7, 9), 987, ensureFirstRevealSafe: false);
        var mines = game.GetCells().Where(cell => cell.IsMine).ToArray();
        var flaggedMine = mines[0];
        var detonatedMine = mines[1];

        Assert.IsTrue(game.ToggleFlag(flaggedMine.Row, flaggedMine.Column));
        Assert.AreEqual(1, game.FlagCount);

        game.Reveal(detonatedMine.Row, detonatedMine.Column);

        Assert.AreEqual(CellState.Revealed, game.GetCell(flaggedMine.Row, flaggedMine.Column).State);
        Assert.AreEqual(0, game.FlagCount);
    }

    [TestMethod]
    public void FirstRevealRelocatesMineAndPreservesMineCount()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(8, 8, 10), 20261208);
        var originalMineCount = game.GetCells().Count(cell => cell.IsMine);
        var firstCell = game.GetCells().First(cell => cell.IsMine);

        var changed = game.Reveal(firstCell.Row, firstCell.Column);

        Assert.IsTrue(changed.Any(cell => cell.Row == firstCell.Row && cell.Column == firstCell.Column));
        Assert.IsFalse(game.GetCell(firstCell.Row, firstCell.Column).IsMine);
        Assert.AreEqual(CellState.Revealed, game.GetCell(firstCell.Row, firstCell.Column).State);
        var cells = game.GetCells();
        Assert.AreEqual(originalMineCount, cells.Count(cell => cell.IsMine));
        Assert.IsTrue(cells.Where(cell => cell.IsMine).All(cell => cell.AdjacentMines == 0));

        foreach (var cell in cells.Where(cell => !cell.IsMine))
        {
            var expectedAdjacentMines = cells.Count(other =>
                other.IsMine &&
                Math.Abs(other.Row - cell.Row) <= 1 &&
                Math.Abs(other.Column - cell.Column) <= 1);
            Assert.AreEqual(expectedAdjacentMines, cell.AdjacentMines,
                $"Incorrect count after first-reveal relocation at ({cell.Row}, {cell.Column}).");
        }

        Assert.AreNotEqual(GameStatus.Lost, game.Status);
    }

    [TestMethod]
    public void RevealingSafeCellNeverRevealsMine()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(6, 6, 7), 321);
        var safe = game.GetCells().First(cell => !cell.IsMine);

        game.Reveal(safe.Row, safe.Column);

        Assert.AreEqual(GameStatus.InProgress, game.Status);
        Assert.IsTrue(game.GetCell(safe.Row, safe.Column).State == CellState.Revealed);
        Assert.IsTrue(game.GetCells().Where(cell => cell.IsMine).All(cell => cell.State == CellState.Hidden));
    }

    [TestMethod]
    public void RevealingZeroCellExpandsIntoSafeNeighbors()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(8, 8, 1), 2026);
        var zero = game.GetCells().First(cell => !cell.IsMine && cell.AdjacentMines == 0);

        var revealed = game.Reveal(zero.Row, zero.Column);

        Assert.IsTrue(revealed.Count > 1, "A zero cell should reveal its connected safe region.");
        Assert.IsTrue(revealed.All(cell => !cell.IsMine));
        Assert.IsTrue(revealed.All(cell => cell.State == CellState.Revealed));
    }

    [TestMethod]
    public void CorrectChordRevealsHiddenNeighborsAsOneRevision()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(8, 8, 10), 20261212, ensureFirstRevealSafe: false);
        var anchor = game.GetCells().First(cell => !cell.IsMine && cell.AdjacentMines > 0);
        var neighbors = game.GetCells().Where(cell =>
            Math.Abs(cell.Row - anchor.Row) <= 1 &&
            Math.Abs(cell.Column - anchor.Column) <= 1 &&
            (cell.Row != anchor.Row || cell.Column != anchor.Column)).ToArray();

        foreach (var mine in neighbors.Where(cell => cell.IsMine))
            Assert.IsTrue(game.ToggleFlag(mine.Row, mine.Column));

        game.Reveal(anchor.Row, anchor.Column);
        var revisionBeforeChord = game.Revision;
        var changed = game.Chord(anchor.Row, anchor.Column);

        Assert.IsTrue(changed.Count > 0);
        Assert.AreEqual(revisionBeforeChord + 1, game.Revision);
        Assert.AreNotEqual(GameStatus.Lost, game.Status);
        Assert.IsTrue(neighbors.Where(cell => !cell.IsMine)
            .All(cell => game.GetCell(cell.Row, cell.Column).State == CellState.Revealed));
    }

    [TestMethod]
    public void ChordWithMisplacedFlagCanExposeMineAndLose()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(8, 8, 10), 20261212, ensureFirstRevealSafe: false);
        var cells = game.GetCells();
        var anchor = cells.First(cell => !cell.IsMine && cell.AdjacentMines == 1 &&
            cells.Any(other => !other.IsMine &&
                Math.Abs(other.Row - cell.Row) <= 1 &&
                Math.Abs(other.Column - cell.Column) <= 1 &&
                (other.Row != cell.Row || other.Column != cell.Column)));
        var wrongFlag = cells.First(cell => !cell.IsMine &&
            Math.Abs(cell.Row - anchor.Row) <= 1 &&
            Math.Abs(cell.Column - anchor.Column) <= 1 &&
            (cell.Row != anchor.Row || cell.Column != anchor.Column));

        Assert.IsTrue(game.ToggleFlag(wrongFlag.Row, wrongFlag.Column));
        game.Reveal(anchor.Row, anchor.Column);

        var changed = game.Chord(anchor.Row, anchor.Column);

        Assert.AreEqual(GameStatus.Lost, game.Status);
        Assert.IsTrue(changed.Any(cell => cell.IsMine));
        Assert.AreEqual(1, game.FlagCount);
    }

    [TestMethod]
    public void ChordRequiresExactAdjacentFlagCountAndDoesNotMutateWhenMismatched()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(8, 8, 10), 20261212, ensureFirstRevealSafe: false);
        var anchor = game.GetCells().First(cell => !cell.IsMine && cell.AdjacentMines > 0);
        game.Reveal(anchor.Row, anchor.Column);
        var revisionBeforeChord = game.Revision;

        var changed = game.Chord(anchor.Row, anchor.Column);

        Assert.AreEqual(0, changed.Count);
        Assert.AreEqual(revisionBeforeChord, game.Revision);
        Assert.AreEqual(GameStatus.InProgress, game.Status);
    }

    [TestMethod]
    public void RevealingAllSafeCellsWins()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(6, 6, 5), 777);

        foreach (var cell in game.GetCells().Where(cell => !cell.IsMine).ToArray())
            game.Reveal(cell.Row, cell.Column);

        Assert.AreEqual(GameStatus.Won, game.Status);
        Assert.AreEqual(0, game.RemainingSafeCells);
        Assert.IsFalse(game.ToggleFlag(0, 0));
    }

    [TestMethod]
    public void ResetRestoresOriginalSeededLayoutAndClearsProgress()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(8, 8, 10), 20261209);
        var initialLayout = game.GetCells().Select(cell => cell.IsMine).ToArray();
        var cellsBeforePlay = game.GetCells();
        var safe = cellsBeforePlay.First(cell => !cell.IsMine);
        var mine = cellsBeforePlay.First(cell => cell.IsMine);

        Assert.IsTrue(game.ToggleFlag(mine.Row, mine.Column));
        game.Reveal(safe.Row, safe.Column);
        var revisionBeforeReset = game.Revision;

        game.Reset();

        var resetCells = game.GetCells();
        Assert.AreEqual(revisionBeforeReset + 1, game.Revision);
        Assert.AreEqual(GameStatus.InProgress, game.Status);
        Assert.AreEqual(0, game.FlagCount);
        Assert.AreEqual(54, game.RemainingSafeCells);
        CollectionAssert.AreEqual(initialLayout, resetCells.Select(cell => cell.IsMine).ToArray());
        Assert.IsTrue(resetCells.All(cell => cell.State == CellState.Hidden));

        var originalFirstMine = resetCells.First(cell => cell.IsMine);
        game.Reveal(originalFirstMine.Row, originalFirstMine.Column);
        Assert.IsFalse(game.GetCell(originalFirstMine.Row, originalFirstMine.Column).IsMine);
        Assert.AreEqual(10, game.GetCells().Count(cell => cell.IsMine));
    }

    [TestMethod]
    public void InvalidBoardConfigurationIsRejected()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new BoardConfiguration(0, 4, 1));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new BoardConfiguration(4, 4, 16));
    }

    [TestMethod]
    public void CoordinatesOutsideBoardAreRejected()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(3, 3, 1), 1);

        Assert.ThrowsException<ArgumentOutOfRangeException>(() => game.GetCell(-1, 0));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => game.Reveal(3, 0));
    }
}
