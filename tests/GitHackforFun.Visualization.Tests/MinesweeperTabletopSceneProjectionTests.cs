using GitHackforFun.Core.Minesweeper;
using GitHackforFun.Visualization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Visualization.Tests;

[TestClass]
public sealed class MinesweeperTabletopSceneProjectionTests
{
    [TestMethod]
    public void ProjectionContainsBoardTableBinsCraneAndSuspendedOperator()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);

        var projection = MinesweeperTabletopSceneProjection.Build(session);

        Assert.AreEqual($"GitHackforFun.Minesweeper.{session.SessionId:D}", projection.Snapshot.SourceId);
        Assert.AreEqual(session.Game.Revision, projection.Snapshot.SourceRevision);
        Assert.AreEqual($"{session.SessionId:D}:{session.Game.Revision}", projection.Snapshot.SourceRevisionId);
        Assert.AreEqual(MinesweeperTabletopSceneProjection.CoordinateFrame, projection.Snapshot.CoordinateFrame);
        Assert.AreEqual("metres", projection.Snapshot.SpatialUnit);

        var roles = projection.Snapshot.Entities.Select(entity => entity.SemanticRole).ToArray();
        Assert.AreEqual(12, roles.Count(role => role.StartsWith("board.cell[", StringComparison.Ordinal)));
        CollectionAssert.Contains(roles, "table.surface");
        CollectionAssert.Contains(roles, "inventory.flag-bin");
        CollectionAssert.Contains(roles, "inventory.retrieved-marker-bin");
        CollectionAssert.Contains(roles, "inventory.scanner-bin");
        CollectionAssert.Contains(roles, "inventory.spare-bin");
        CollectionAssert.Contains(roles, "crane.mast");
        CollectionAssert.Contains(roles, "crane.boom");
        CollectionAssert.Contains(roles, "crane.winch");
        CollectionAssert.Contains(roles, "operator.harness");
        CollectionAssert.Contains(roles, "operator.avatar.body");
        CollectionAssert.Contains(roles, "operator.avatar.head");
        Assert.AreEqual(roles.Length, projection.Snapshot.Entities
            .Select(entity => entity.Entity.Value).Distinct().Count());
    }

    [TestMethod]
    public void CellEntityIdentityResolvesToStableCoreCoordinatesAcrossRevisions()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);
        var first = MinesweeperTabletopSceneProjection.Build(session);
        var cell = first.Snapshot.Entities.Single(entity => entity.SemanticRole == "board.cell[1,2]");

        Assert.IsTrue(MinesweeperTabletopSceneProjection.TryResolveCell(
            session, cell.Entity, out var firstRow, out var firstColumn));
        Assert.AreEqual(1, firstRow);
        Assert.AreEqual(2, firstColumn);

        Assert.IsTrue(session.Game.ToggleFlag(1, 2));
        var second = MinesweeperTabletopSceneProjection.Build(session);
        var sameCell = second.Snapshot.Entities.Single(entity => entity.SemanticRole == "board.cell[1,2]");

        Assert.AreEqual(cell.Entity, sameCell.Entity);
        Assert.AreEqual(first.Snapshot.SourceId, second.Snapshot.SourceId);
        Assert.AreEqual(first.Snapshot.SourceRevision + 1, second.Snapshot.SourceRevision);
        Assert.IsTrue(MinesweeperTabletopSceneProjection.TryResolveCell(
            session, sameCell.Entity, out var secondRow, out var secondColumn));
        Assert.AreEqual(1, secondRow);
        Assert.AreEqual(2, secondColumn);
    }

    [TestMethod]
    public void CellIdentityIsSessionScopedAndNonCellScenePartsDoNotResolveAsCells()
    {
        var firstSession = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);
        var secondSession = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);
        var firstProjection = MinesweeperTabletopSceneProjection.Build(firstSession);
        var secondProjection = MinesweeperTabletopSceneProjection.Build(secondSession);
        var firstCell = firstProjection.Snapshot.Entities.Single(entity => entity.SemanticRole == "board.cell[0,0]");
        var secondCell = secondProjection.Snapshot.Entities.Single(entity => entity.SemanticRole == "board.cell[0,0]");
        var table = firstProjection.Snapshot.Entities.Single(entity => entity.SemanticRole == "table.surface");

        Assert.AreNotEqual(firstCell.Entity, secondCell.Entity);
        Assert.IsFalse(MinesweeperTabletopSceneProjection.TryResolveCell(
            firstSession, table.Entity, out var row, out var column));
        Assert.AreEqual(-1, row);
        Assert.AreEqual(-1, column);
    }
}
