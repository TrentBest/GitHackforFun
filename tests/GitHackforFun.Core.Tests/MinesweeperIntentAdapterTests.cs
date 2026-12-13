using GitHackforFun.UserIO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Core.Tests;

[TestClass]
public sealed class MinesweeperIntentAdapterTests
{
    [TestMethod]
    public void RevealActionProducesUserIoSemanticIntentAndCellAddress()
    {
        var request = MinesweeperIntentAdapter.Translate(MinesweeperInputAction.RevealCell, 3, 7);

        Assert.AreEqual(MinesweeperIntentNames.RevealCell, request.Intent.Name);
        Assert.IsNull(request.Intent.ProtocolId);
        Assert.AreEqual(3, request.Cell.Row);
        Assert.AreEqual(7, request.Cell.Column);
    }

    [TestMethod]
    public void ToggleFlagActionProducesUserIoSemanticIntentAndCellAddress()
    {
        var request = MinesweeperIntentAdapter.Translate(MinesweeperInputAction.ToggleFlag, 2, 5);

        Assert.AreEqual(MinesweeperIntentNames.ToggleFlag, request.Intent.Name);
        Assert.AreEqual(2, request.Cell.Row);
        Assert.AreEqual(5, request.Cell.Column);
    }

    [TestMethod]
    public void ChordActionProducesUserIoSemanticIntentAndCellAddress()
    {
        var request = MinesweeperIntentAdapter.Translate(MinesweeperInputAction.ChordCell, 4, 6);

        Assert.AreEqual(MinesweeperIntentNames.ChordCell, request.Intent.Name);
        Assert.AreEqual(4, request.Cell.Row);
        Assert.AreEqual(6, request.Cell.Column);
    }

    [TestMethod]
    public void GuiCommandIdTranslatesToTheMatchingUserIoIntent()
    {
        var request = MinesweeperIntentAdapter.TranslateCommand(MinesweeperIntentNames.ToggleFlag, 1, 4);

        Assert.AreEqual(MinesweeperIntentNames.ToggleFlag, request.Intent.Name);
        Assert.AreEqual(1, request.Cell.Row);
        Assert.AreEqual(4, request.Cell.Column);
    }

    [TestMethod]
    public void UnknownGuiCommandIsRejected()
    {
        Assert.ThrowsException<ArgumentException>(
            () => MinesweeperIntentAdapter.TranslateCommand("unknown.command", 0, 0));
    }

    [TestMethod]
    public void IntentRemainsIndependentOfCellCoordinates()
    {
        var first = MinesweeperIntentAdapter.Translate(MinesweeperInputAction.RevealCell, 0, 0);
        var second = MinesweeperIntentAdapter.Translate(MinesweeperInputAction.RevealCell, 9, 11);

        Assert.AreEqual(first.Intent, second.Intent);
        Assert.AreNotEqual(first.Cell, second.Cell);
    }

    [TestMethod]
    public void NegativeCoordinatesAreRejected()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => MinesweeperIntentAdapter.Translate(MinesweeperInputAction.RevealCell, -1, 0));
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => MinesweeperIntentAdapter.Translate(MinesweeperInputAction.ToggleFlag, 0, -1));
    }

    [TestMethod]
    public void UndefinedInputActionIsRejected()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => MinesweeperIntentAdapter.Translate((MinesweeperInputAction)999, 0, 0));
    }
}
