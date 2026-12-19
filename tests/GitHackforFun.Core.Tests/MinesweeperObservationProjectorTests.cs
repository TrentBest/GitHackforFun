using GitHackforFun.Core.Minesweeper;
using GitHackforFun.UserIO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Core.Tests;

[TestClass]
public sealed class MinesweeperObservationProjectorTests
{
    [TestMethod]
    public void HiddenCellsNeverExposeMineTruthOrAdjacentCounts()
    {
        var session = CreateSession();
        var observation = MinesweeperObservationProjector.Observe(session);

        Assert.AreEqual("1.0.0", observation.ContractVersion);
        Assert.AreEqual("minesweeper", observation.GameType);
        Assert.AreEqual(session.SessionId, observation.SessionId);
        Assert.AreEqual(session.Game.Revision, observation.Revision);
        Assert.AreEqual(session.Game.Configuration.Width, observation.Width);
        Assert.AreEqual(session.Game.Configuration.Height, observation.Height);
        Assert.AreEqual(session.Game.Configuration.MineCount, observation.MineCount);
        Assert.AreEqual(session.Game.Configuration.Width * session.Game.Configuration.Height, observation.Cells.Count);
        Assert.AreEqual("InProgress", observation.Status);
        var json = System.Text.Json.JsonSerializer.Serialize(observation);
        StringAssert.Contains(json, "\"contractVersion\":\"1.0.0\"");
        StringAssert.Contains(json, "\"gameType\":\"minesweeper\"");
        StringAssert.Contains(json, "\"isMine\":null");
        StringAssert.Contains(json, "\"adjacentMines\":null");
        Assert.IsTrue(observation.Cells.All(cell =>
            cell.State == "Hidden" &&
            cell.IsMine is null &&
            cell.AdjacentMines is null));
    }

    [TestMethod]
    public void FlaggedCellsRevealTheMarkerButNotWhetherItIsCorrect()
    {
        var session = CreateSession();
        var mine = session.Game.GetCells().First(cell => cell.IsMine);
        Assert.IsTrue(session.Game.ToggleFlag(mine.Row, mine.Column));

        var observation = MinesweeperObservationProjector.Observe(session);
        var flagged = observation.Cells.Single(cell =>
            cell.Row == mine.Row && cell.Column == mine.Column);

        Assert.AreEqual("Flagged", flagged.State);
        Assert.IsNull(flagged.IsMine);
        Assert.IsNull(flagged.AdjacentMines);
        Assert.AreEqual(1, observation.FlagCount);
    }

    [TestMethod]
    public void RevealedSafeCellsExposeOnlyTheirPlayerVisibleNumber()
    {
        var session = CreateSession();
        var safe = session.Game.GetCells().First(cell => !cell.IsMine);
        session.Game.Reveal(safe.Row, safe.Column);

        var observation = MinesweeperObservationProjector.Observe(session);
        var revealed = observation.Cells.Single(cell =>
            cell.Row == safe.Row && cell.Column == safe.Column);

        Assert.AreEqual("Revealed", revealed.State);
        Assert.AreEqual(false, revealed.IsMine);
        Assert.AreEqual(safe.AdjacentMines, revealed.AdjacentMines);
        Assert.IsTrue(observation.Cells
            .Where(cell => cell.State != "Revealed")
            .All(cell => cell.IsMine is null && cell.AdjacentMines is null));
    }

    [TestMethod]
    public void LossMakesExposedMinesObservableButDoesNotLeakOtherHiddenCells()
    {
        var session = MinesweeperSession.Create(
            new BoardConfiguration(8, 8, 10), seed: 123, ensureFirstRevealSafe: false);
        var mine = session.Game.GetCells().First(cell => cell.IsMine);
        session.Game.Reveal(mine.Row, mine.Column);

        var observation = MinesweeperObservationProjector.Observe(session);
        var exposedMines = observation.Cells.Where(cell => cell.IsMine == true).ToArray();

        Assert.AreEqual("Lost", observation.Status);
        Assert.AreEqual(session.Game.Configuration.MineCount, exposedMines.Length);
        Assert.IsTrue(exposedMines.All(cell => cell.State == "Revealed"));
        Assert.IsTrue(observation.Cells
            .Where(cell => cell.State != "Revealed")
            .All(cell => cell.IsMine is null && cell.AdjacentMines is null));
    }

    private static MinesweeperSession CreateSession() =>
        MinesweeperSession.Create(new BoardConfiguration(8, 8, 10), seed: 42);
}
