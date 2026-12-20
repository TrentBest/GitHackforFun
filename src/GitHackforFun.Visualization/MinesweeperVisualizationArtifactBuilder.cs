using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using GitHackforFun.Core.Minesweeper;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GPU;

namespace GitHackforFun.Visualization;

/// <summary>CPU-side SVG artifact produced from the shared Renderer and Visualize frame contracts.</summary>
public sealed record MinesweeperVisualizationArtifact(
    string Svg,
    string SourceId,
    long SourceRevision,
    int SubmittedDrawCount,
    string Representation,
    bool WasPresented,
    TimeSpan? CpuSubmissionTime,
    TimeSpan? GpuExecutionTime);

/// <summary>
/// Produces deterministic board artifacts and Visualize browser submissions from the same
/// Renderer frame and resource catalog. It does not implement a renderer itself.
/// </summary>
public static class MinesweeperVisualizationArtifactBuilder
{
    private const ulong GeometryId = 1;
    private const ulong HiddenMaterialId = 101;
    private const ulong FlaggedMaterialId = 102;
    private const ulong RevealedMaterialId = 103;
    private const ulong MineMaterialId = 104;
    private const ulong JavaScriptSafeIntegerMask = 0x001F_FFFF_FFFF_FFFFUL;

    public static async Task<MinesweeperVisualizationArtifact> BuildSvgAsync(
        MinesweeperSession session,
        int width = 960,
        int height = 720,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(session);

        var (adaptedFrame, resources, representation) = BuildFrame(session);
        string? svg = null;

        await using var backend = new SvgVisualizerBackend(
            artifact => svg = artifact,
            width,
            height,
            background: "#0b1524");

        var result = await backend.RenderAsync(adaptedFrame.Frame, resources, cancellationToken);
        return new MinesweeperVisualizationArtifact(
            svg ?? throw new InvalidOperationException("Visualize did not produce an SVG artifact."),
            adaptedFrame.SourceId ?? throw new InvalidOperationException("Renderer source provenance was not preserved."),
            adaptedFrame.SourceRevision,
            result.SubmittedDrawCount,
            representation.ToString(),
            result.WasPresented,
            result.CpuSubmissionTime,
            result.GpuExecutionTime);
    }

    /// <summary>
    /// Exports the exact Renderer-selected Mine Keeper frame and Visualize resource catalog
    /// through Visualize's versioned browser-submission contract.
    /// </summary>
    public static string BuildBrowserSubmissionJson(MinesweeperSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        var (adaptedFrame, resources, _) = BuildFrame(session);
        var sourceId = adaptedFrame.SourceId
            ?? throw new InvalidOperationException("Renderer source provenance was not preserved.");
        var sourceRevisionId = adaptedFrame.SourceRevisionId
            ?? $"{sourceId}:{adaptedFrame.SourceRevision}";
        var provenance = new VisualizerFrameProvenance(
            sourceId,
            adaptedFrame.SourceRevision,
            sourceRevisionId);

        return VisualizerFrameSubmissionExporter.Export(adaptedFrame.Frame, resources, provenance);
    }

    private static (RendererVisualizerFrame Frame, VisualizerResourceCatalog Resources, RepresentationTarget Representation)
        BuildFrame(MinesweeperSession session)
    {
        var game = session.Game;
        using var computation = new RendererComputationMachine(
            new RendererComputationContext(
                $"GitHackforFun.Minesweeper.{session.SessionId:D}",
                RepresentationTarget.Interactive));

        var representation = computation.Advance();
        if (representation != RepresentationTarget.Interactive)
            throw new InvalidOperationException($"Renderer selected unexpected representation '{representation}'.");

        var rendererRepresentation = MapRepresentation(representation);
        var commands = BuildCommands(session, rendererRepresentation);
        var renderView = new RenderView(
            new Vector3(0, 0, -4),
            Matrix4x4.Identity,
            Matrix4x4.Identity);
        var renderFrame = new RenderFrame(
            renderView,
            commands,
            session.SessionId.ToString("D"),
            game.Revision);

        var adaptedFrame = new RendererFrameAdapter().AdaptWithProvenance(renderFrame);
        return (adaptedFrame, BuildResources(), representation);
    }

    private static IReadOnlyList<RenderDrawCommand> BuildCommands(
        MinesweeperSession session,
        RendererRepresentation representation)
    {
        var game = session.Game;
        var width = game.Configuration.Width;
        var height = game.Configuration.Height;
        var cellWidth = 1.8f / width;
        var cellHeight = 1.8f / height;
        var commands = new List<RenderDrawCommand>(width * height);

        foreach (var cell in game.GetCells())
        {
            var centerX = -0.9f + (cell.Column + 0.5f) * cellWidth;
            var centerY = 0.9f - (cell.Row + 0.5f) * cellHeight;
            var transform =
                Matrix4x4.CreateScale(cellWidth * 0.9f, cellHeight * 0.9f, 1f) *
                Matrix4x4.CreateTranslation(centerX, centerY, 0f);

            commands.Add(new RenderDrawCommand(
                new RenderResourceId(GeometryId),
                new RenderResourceId(GetMaterialId(cell)),
                transform,
                indexCount: 6,
                firstIndex: 0,
                baseVertex: 0,
                representation,
                entity: new RenderEntityId(GetStableCellEntityId(session.SessionId, cell.Row, cell.Column))));
        }

        return commands;
    }

    private static ulong GetStableCellEntityId(Guid sessionId, int row, int column)
    {
        var identity = Encoding.UTF8.GetBytes($"{sessionId:N}:{row}:{column}");
        var digest = SHA256.HashData(identity);
        var value = BitConverter.ToUInt64(digest, 0) & JavaScriptSafeIntegerMask;
        return value == 0 ? 1UL : value;
    }

    private static VisualizerResourceCatalog BuildResources()
    {
        var resources = new VisualizerResourceCatalog();
        var vertices = new[]
        {
            new VisualizerVertex(new Vector3(-0.5f, -0.5f, 0), Vector3.UnitZ, new Vector2(0, 0), Vector4.One),
            new VisualizerVertex(new Vector3(0.5f, -0.5f, 0), Vector3.UnitZ, new Vector2(1, 0), Vector4.One),
            new VisualizerVertex(new Vector3(0.5f, 0.5f, 0), Vector3.UnitZ, new Vector2(1, 1), Vector4.One),
            new VisualizerVertex(new Vector3(-0.5f, 0.5f, 0), Vector3.UnitZ, new Vector2(0, 1), Vector4.One)
        };
        resources.SetGeometry(
            new VisualizerResourceId(GeometryId),
            new VisualizerGeometry(1, vertices, new uint[] { 0, 1, 2, 0, 2, 3 }));

        resources.SetMaterial(new VisualizerResourceId(HiddenMaterialId),
            new VisualizerMaterial(1, new Vector4(0.10f, 0.20f, 0.30f, 1f)));
        resources.SetMaterial(new VisualizerResourceId(FlaggedMaterialId),
            new VisualizerMaterial(1, new Vector4(0.88f, 0.48f, 0.12f, 1f)));
        resources.SetMaterial(new VisualizerResourceId(RevealedMaterialId),
            new VisualizerMaterial(1, new Vector4(0.30f, 0.48f, 0.58f, 1f)));
        resources.SetMaterial(new VisualizerResourceId(MineMaterialId),
            new VisualizerMaterial(1, new Vector4(0.86f, 0.16f, 0.20f, 1f)));

        return resources;
    }

    private static ulong GetMaterialId(CellSnapshot cell) =>
        cell.State switch
        {
            CellState.Hidden => HiddenMaterialId,
            CellState.Flagged => FlaggedMaterialId,
            CellState.Revealed when cell.IsMine => MineMaterialId,
            CellState.Revealed => RevealedMaterialId,
            _ => throw new ArgumentOutOfRangeException(nameof(cell))
        };

    private static RendererRepresentation MapRepresentation(RepresentationTarget representation) =>
        representation switch
        {
            RepresentationTarget.Semantic => RendererRepresentation.Semantic,
            RepresentationTarget.Aggregate => RendererRepresentation.Aggregate,
            RepresentationTarget.Distant => RendererRepresentation.Distant,
            RepresentationTarget.Near => RendererRepresentation.Near,
            RepresentationTarget.Interactive => RendererRepresentation.Interactive,
            _ => throw new ArgumentOutOfRangeException(nameof(representation))
        };
}
