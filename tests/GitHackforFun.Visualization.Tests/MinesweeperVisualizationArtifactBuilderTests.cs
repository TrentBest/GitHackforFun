using System.Text.Json;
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

    [TestMethod]
    public void BrowserSubmissionUsesVisualizeEnvelopeAndStableSessionCellIdentity()
    {
        var session = MinesweeperSession.Create(new BoardConfiguration(4, 3, 2), seed: 42);

        using var firstDocument = JsonDocument.Parse(
            MinesweeperVisualizationArtifactBuilder.BuildBrowserSubmissionJson(session));
        var firstRoot = firstDocument.RootElement;
        Assert.AreEqual(
            "visualize.browser-submission.v1",
            firstRoot.GetProperty("schema").GetString());

        var firstSource = firstRoot.GetProperty("source");
        Assert.AreEqual(session.SessionId.ToString("D"), firstSource.GetProperty("sourceId").GetString());
        Assert.AreEqual(session.Game.Revision, firstSource.GetProperty("sourceRevision").GetInt64());

        var firstCommands = firstRoot.GetProperty("commands").EnumerateArray().ToArray();
        Assert.AreEqual(12, firstCommands.Length);
        var firstEntityIds = firstCommands
            .Select(command => command.GetProperty("entityId").GetUInt64())
            .ToArray();
        Assert.AreEqual(firstEntityIds.Length, firstEntityIds.Distinct().Count());
        Assert.IsTrue(firstEntityIds.All(id => id > 0 && id <= 9_007_199_254_740_991UL));

        Assert.IsTrue(session.Game.ToggleFlag(0, 0));
        using var secondDocument = JsonDocument.Parse(
            MinesweeperVisualizationArtifactBuilder.BuildBrowserSubmissionJson(session));
        var secondRoot = secondDocument.RootElement;
        Assert.AreEqual(
            firstSource.GetProperty("sourceId").GetString(),
            secondRoot.GetProperty("source").GetProperty("sourceId").GetString());
        Assert.AreEqual(
            firstSource.GetProperty("sourceRevision").GetInt64() + 1,
            secondRoot.GetProperty("source").GetProperty("sourceRevision").GetInt64());

        var secondEntityIds = secondRoot.GetProperty("commands")
            .EnumerateArray()
            .Select(command => command.GetProperty("entityId").GetUInt64())
            .ToArray();
        CollectionAssert.AreEqual(firstEntityIds, secondEntityIds);
    }
}
