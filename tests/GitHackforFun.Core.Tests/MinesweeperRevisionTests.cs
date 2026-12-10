using GitHackforFun.Core.Minesweeper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Core.Tests;

[TestClass]
public sealed class MinesweeperRevisionTests
{
    [TestMethod]
    public void RevisionStartsAtZeroAndAdvancesOnlyForAcceptedMutations()
    {
        var game = MinesweeperGame.Create(new BoardConfiguration(4, 3, 2), seed: 42);

        Assert.AreEqual(0L, game.Revision);

        Assert.IsTrue(game.ToggleFlag(0, 0));
        Assert.AreEqual(1L, game.Revision);

        Assert.AreEqual(0, game.Reveal(0, 0).Count);
        Assert.AreEqual(1L, game.Revision);

        Assert.IsTrue(game.ToggleFlag(0, 0));
        Assert.AreEqual(2L, game.Revision);

        game.Reveal(0, 0);
        Assert.AreEqual(3L, game.Revision);

        game.Reveal(0, 0);
        Assert.AreEqual(3L, game.Revision);
    }
}
