using GitHackforFun.Core.Minesweeper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Core.Tests;

[TestClass]
public class MinesweeperSessionTests
{
    [TestMethod]
    public void NewSessionStartsInFlatTwoDimensionalPresentation()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(8, 8, 10), 17);

        Assert.AreNotEqual(Guid.Empty, session.SessionId);
        Assert.AreEqual(PresentationMode.Flat2D, session.Presentation);
    }

    [TestMethod]
    public void ChangingPresentationPreservesTheSameGameAndBoardState()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(8, 8, 10), 17);
        var game = session.Game;
        var sessionId = session.SessionId;
        var initialCells = game.GetCells().ToArray();
        var safeCell = initialCells.First(cell => !cell.IsMine);
        game.Reveal(safeCell.Row, safeCell.Column);

        session.SetPresentation(PresentationMode.Spatial3D);
        session.SetPresentation(PresentationMode.FirstPerson);
        session.SetPresentation(PresentationMode.Flat2D);

        Assert.AreSame(game, session.Game);
        Assert.AreEqual(sessionId, session.SessionId);
        Assert.AreEqual(PresentationMode.Flat2D, session.Presentation);
        CollectionAssert.AreEqual(
            game.GetCells().Select(cell => cell.State).ToArray(),
            initialCells.Select(cell =>
                cell.Row == safeCell.Row && cell.Column == safeCell.Column
                    ? CellState.Revealed
                    : CellState.Hidden).ToArray());
    }

    [TestMethod]
    public void UndefinedPresentationIsRejected()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 4, 2), 9);

        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => session.SetPresentation((PresentationMode)999));
    }
}
