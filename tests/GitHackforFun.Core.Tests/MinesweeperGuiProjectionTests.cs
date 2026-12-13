using GitHackforFun.Core.Minesweeper;
using GitHackforFun.GUI;
using GitHackforFun.UserIO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Core.Tests;

[TestClass]
public sealed class MinesweeperGuiProjectionTests
{
    [TestMethod]
    public void ProjectionUsesWorkshopGuiTreeAndDeclaresUserIoCommands()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);

        var screen = MinesweeperGuiProjection.Build(session);
        var board = screen.Find("minesweeper-board");
        var cell = board.Find("cell-0-0");

        Assert.AreEqual("Screen", screen.Kind);
        Assert.AreEqual(session.SessionId.ToString("D"), screen.Properties["sessionId"]);
        Assert.AreEqual("Flat2D", screen.Properties["presentation"]);
        Assert.AreEqual(session.Game.Revision.ToString(), screen.Properties["gameRevision"]);
        Assert.AreEqual(12, board.Children.Count);
        Assert.AreEqual(MinesweeperIntentNames.RevealCell, cell.Find("cell-0-0-reveal").Properties["onClickCommand"]);
        Assert.AreEqual(MinesweeperIntentNames.ToggleFlag, cell.Find("cell-0-0-flag").Properties["onClickCommand"]);
    }

    [TestMethod]
    public void ProjectionReflectsCurrentDomainStateWithoutMutatingIt()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);
        session.Game.Reveal(0, 0);
        var expectedState = session.Game.GetCell(0, 0).State;
        var expectedRemaining = session.Game.RemainingSafeCells;

        var screen = MinesweeperGuiProjection.Build(session);

        Assert.AreEqual(expectedState.ToString(), screen.Find("cell-0-0").Properties["state"]);
        Assert.AreEqual(expectedRemaining.ToString(), screen.Find("remaining-safe-cells").Text);
        Assert.AreEqual(expectedState, session.Game.GetCell(0, 0).State);
    }

    [TestMethod]
    public void ProjectionDeclaresChordOnlyForRevealedNumberedCells()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(8, 8, 10), seed: 20261212);
        var numberedCell = session.Game.GetCells().First(cell => !cell.IsMine && cell.AdjacentMines > 0);
        session.Game.Reveal(numberedCell.Row, numberedCell.Column);

        var screen = MinesweeperGuiProjection.Build(session);
        var projectedCell = screen.Find($"cell-{numberedCell.Row}-{numberedCell.Column}");

        Assert.AreEqual(
            MinesweeperIntentNames.ChordCell,
            projectedCell.Find($"cell-{numberedCell.Row}-{numberedCell.Column}-chord").Properties["onClickCommand"]);
        var hiddenCell = session.Game.GetCells().First(cell => cell.State == CellState.Hidden);
        Assert.IsFalse(screen.Find($"cell-{hiddenCell.Row}-{hiddenCell.Column}")
            .Children.Any(child => child.Id.EndsWith("-chord", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void PresentationChangesUpdateGuiMetadataWithoutChangingCellIdentity()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);
        var first = MinesweeperGuiProjection.Build(session);
        var firstCellIds = first.Find("minesweeper-board").Children.Select(cell => cell.Id).ToArray();

        session.SetPresentation(PresentationMode.Spatial3D);
        var second = MinesweeperGuiProjection.Build(session);
        var secondCellIds = second.Find("minesweeper-board").Children.Select(cell => cell.Id).ToArray();

        CollectionAssert.AreEqual(firstCellIds, secondCellIds);
        Assert.AreEqual("Spatial3D", second.Properties["presentation"]);
        Assert.AreEqual(session.SessionId.ToString("D"), second.Properties["sessionId"]);
    }
}
