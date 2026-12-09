using GitHackforFun.Core.Minesweeper;
using GitHackforFun.Visualization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Visualization.Tests;

[TestClass]
public sealed class MinesweeperVisualizationArtifactBuilderTests
{
    [TestMethod]
    public async Task ArtifactUsesRendererFrameAndVisualizeCpuBackend()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);

        var artifact = await MinesweeperVisualizationArtifactBuilder.BuildSvgAsync(session);

        Assert.IsTrue(artifact.Svg.Contains("<svg", StringComparison.Ordinal));
        Assert.IsTrue(artifact.Svg.Contains("data-entity-id", StringComparison.Ordinal));
        Assert.AreEqual(session.SessionId.ToString("D"), artifact.SourceId);
        Assert.AreEqual(session.Game.Revision, artifact.SourceRevision);
        Assert.AreEqual(12, artifact.SubmittedDrawCount);
        Assert.AreEqual("Interactive", artifact.Representation);
        Assert.IsFalse(artifact.WasPresented);
        Assert.IsNull(artifact.GpuExecutionTime);
    }

    [TestMethod]
    public async Task ArtifactProvenanceTracksAcceptedGameMutations()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);
        var first = await MinesweeperVisualizationArtifactBuilder.BuildSvgAsync(session);

        Assert.IsTrue(session.Game.ToggleFlag(0, 0));
        var second = await MinesweeperVisualizationArtifactBuilder.BuildSvgAsync(session);

        Assert.AreEqual(first.SourceId, second.SourceId);
        Assert.AreEqual(first.SourceRevision + 1, second.SourceRevision);
        Assert.AreNotEqual(first.Svg, second.Svg);
    }
}
