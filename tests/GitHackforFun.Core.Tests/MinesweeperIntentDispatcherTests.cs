using GitHackforFun.Core.Minesweeper;
using GitHackforFun.UserIO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TheSingularityWorkshop.FSM_UserIO;

namespace GitHackforFun.Core.Tests;

[TestClass]
public sealed class MinesweeperIntentDispatcherTests
{
    [TestMethod]
    public void AuthorizedRevealCommandMutatesTheLiveSession()
    {
        var session = CreateSession();
        var request = MinesweeperIntentAdapter.TranslateCommand(MinesweeperIntentNames.RevealCell, 0, 0);
        var authorizer = new TestAuthorizer(allowed: true);

        var result = MinesweeperIntentDispatcher.Dispatch(session, request, authorizer);

        Assert.AreEqual(MinesweeperDispatchStatus.Applied, result.Status);
        Assert.IsTrue(result.WasApplied);
        Assert.AreEqual(1L, result.GameRevision);
        Assert.IsTrue(result.ChangedCells.Count > 0);
        Assert.AreEqual(CellState.Revealed, session.Game.GetCell(0, 0).State);
        Assert.AreEqual(1, authorizer.CallCount);
    }

    [TestMethod]
    public void AuthorizedFlagCommandMutatesTheLiveSession()
    {
        var session = CreateSession();
        var request = MinesweeperIntentAdapter.TranslateCommand(MinesweeperIntentNames.ToggleFlag, 1, 2);

        var result = MinesweeperIntentDispatcher.Dispatch(
            session, request, new TestAuthorizer(allowed: true));

        Assert.AreEqual(MinesweeperDispatchStatus.Applied, result.Status);
        Assert.AreEqual(1L, result.GameRevision);
        Assert.AreEqual(CellState.Flagged, session.Game.GetCell(1, 2).State);
        Assert.AreEqual(1, result.ChangedCells.Count);
    }

    [TestMethod]
    public void AuthorizedChordCommandMutatesTheLiveSession()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(8, 8, 10), seed: 20261212);
        var anchor = session.Game.GetCells().First(cell => !cell.IsMine && cell.AdjacentMines > 0);
        foreach (var mine in session.Game.GetCells().Where(cell =>
            cell.IsMine &&
            Math.Abs(cell.Row - anchor.Row) <= 1 &&
            Math.Abs(cell.Column - anchor.Column) <= 1))
            session.Game.ToggleFlag(mine.Row, mine.Column);
        session.Game.Reveal(anchor.Row, anchor.Column);

        var request = MinesweeperIntentAdapter.TranslateCommand(MinesweeperIntentNames.ChordCell, anchor.Row, anchor.Column);
        var result = MinesweeperIntentDispatcher.Dispatch(
            session, request, new TestAuthorizer(allowed: true));

        Assert.AreEqual(MinesweeperDispatchStatus.Applied, result.Status);
        Assert.IsTrue(result.ChangedCells.Count > 0);
        Assert.AreEqual(session.Game.Revision, result.GameRevision);
    }

    [TestMethod]
    public void DeniedCommandDoesNotMutateTheSession()
    {
        var session = CreateSession();
        var request = MinesweeperIntentAdapter.TranslateCommand(MinesweeperIntentNames.RevealCell, 0, 0);
        var authorizer = new TestAuthorizer(allowed: false);

        var result = MinesweeperIntentDispatcher.Dispatch(session, request, authorizer);

        Assert.AreEqual(MinesweeperDispatchStatus.Denied, result.Status);
        Assert.AreEqual(0L, result.GameRevision);
        Assert.AreEqual(CellState.Hidden, session.Game.GetCell(0, 0).State);
        Assert.AreEqual(1, authorizer.CallCount);
    }

    [TestMethod]
    public void UnsupportedIntentIsRejectedBeforeAuthorization()
    {
        var session = CreateSession();
        var request = new MinesweeperIntentRequest(
            new SemanticIntent("unknown.minesweeper.action"),
            new CellAddress(0, 0));
        var authorizer = new TestAuthorizer(allowed: true);

        var result = MinesweeperIntentDispatcher.Dispatch(session, request, authorizer);

        Assert.AreEqual(MinesweeperDispatchStatus.Unsupported, result.Status);
        Assert.AreEqual(0, authorizer.CallCount);
        Assert.AreEqual(0L, result.GameRevision);
    }

    [TestMethod]
    public void OutOfBoundsCellIsRejectedBeforeAuthorization()
    {
        var session = CreateSession();
        var request = new MinesweeperIntentRequest(
            new SemanticIntent(MinesweeperIntentNames.RevealCell),
            new CellAddress(99, 99));
        var authorizer = new TestAuthorizer(allowed: true);

        var result = MinesweeperIntentDispatcher.Dispatch(session, request, authorizer);

        Assert.AreEqual(MinesweeperDispatchStatus.Rejected, result.Status);
        Assert.AreEqual(0, authorizer.CallCount);
        Assert.AreEqual(0L, result.GameRevision);
    }

    [TestMethod]
    public void IllegalRevealDoesNotAdvanceRevision()
    {
        var session = CreateSession();
        Assert.IsTrue(session.Game.ToggleFlag(0, 0));
        var request = MinesweeperIntentAdapter.TranslateCommand(MinesweeperIntentNames.RevealCell, 0, 0);

        var result = MinesweeperIntentDispatcher.Dispatch(
            session, request, new TestAuthorizer(allowed: true));

        Assert.AreEqual(MinesweeperDispatchStatus.Rejected, result.Status);
        Assert.AreEqual(1L, result.GameRevision);
        Assert.AreEqual(CellState.Flagged, session.Game.GetCell(0, 0).State);
    }

    private static MinesweeperSession CreateSession() =>
        MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);

    private sealed class TestAuthorizer : IMinesweeperIntentAuthorizer
    {
        public TestAuthorizer(bool allowed) => Allowed = allowed;

        public bool Allowed { get; }
        public int CallCount { get; private set; }

        public bool IsAuthorized(MinesweeperSession session, MinesweeperIntentRequest request)
        {
            CallCount++;
            return Allowed;
        }
    }
}
