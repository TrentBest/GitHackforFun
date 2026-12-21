using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using GitHackforFun.Core.Minesweeper;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GPU;

namespace GitHackforFun.Visualization;

/// <summary>
/// Immutable, domain-owned spatial projection of one Mine Keeper session.
/// The projection carries no game rules and never owns or mutates the session.
/// </summary>
public sealed record MinesweeperTabletopSceneProjection(
    RenderSceneSnapshot Snapshot,
    VisualizerResourceCatalog Resources)
{
    /// <summary>Stable coordinate identity used by the tabletop scene.</summary>
    public const string CoordinateFrame = "minekeeper.table.world";

    /// <summary>Builds a tabletop scene from the exact current Core session revision.</summary>
    public static MinesweeperTabletopSceneProjection Build(MinesweeperSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        var game = session.Game;
        const float boardWidth = 3.6f;
        const float boardDepth = 3.6f;
        var cellWidth = boardWidth / game.Configuration.Width;
        var cellDepth = boardDepth / game.Configuration.Height;
        var entities = new List<RenderSceneEntity>(game.Configuration.Width * game.Configuration.Height + 12);

        entities.Add(Cube(session, "table", "table.surface",
            new Vector3(0, -0.16f, 0), new Vector3(2.25f, 0.32f, 2.25f),
            TableMaterial, RendererRepresentation.Interactive));

        foreach (var cell in game.GetCells())
        {
            var x = -boardWidth / 2f + (cell.Column + 0.5f) * cellWidth;
            var z = -boardDepth / 2f + (cell.Row + 0.5f) * cellDepth;
            var transform =
                Matrix4x4.CreateScale(cellWidth * 0.92f, 1f, cellDepth * 0.92f) *
                Matrix4x4.CreateTranslation(x, 0.012f, z);

            entities.Add(new RenderSceneEntity(
                new RenderEntityId(GetStableEntityId(session.SessionId, $"cell:{cell.Row}:{cell.Column}")),
                $"board.cell[{cell.Row},{cell.Column}]",
                transform,
                new RenderResourceId(QuadGeometry),
                new RenderResourceId(GetCellMaterial(cell)),
                indexCount: 6,
                firstIndex: 0,
                baseVertex: 0,
                RendererRepresentation.Interactive));
        }

        entities.Add(Cube(session, "bin:flags", "inventory.flag-bin",
            new Vector3(-2.55f, 0.12f, 0), new Vector3(0.48f, 0.28f, 0.48f),
            BinMaterial, RendererRepresentation.Interactive));
        entities.Add(Cube(session, "bin:retrieved", "inventory.retrieved-marker-bin",
            new Vector3(2.55f, 0.12f, 0), new Vector3(0.48f, 0.28f, 0.48f),
            BinMaterial, RendererRepresentation.Interactive));
        entities.Add(Cube(session, "bin:tools", "inventory.scanner-bin",
            new Vector3(0, 0.12f, -2.55f), new Vector3(0.48f, 0.28f, 0.48f),
            BinMaterial, RendererRepresentation.Interactive));
        entities.Add(Cube(session, "bin:spares", "inventory.spare-bin",
            new Vector3(0, 0.12f, 2.55f), new Vector3(0.48f, 0.28f, 0.48f),
            BinMaterial, RendererRepresentation.Interactive));

        // A deliberately simple spatial blockout: the owning host supplies the observer;
        // Physics will own collision and movement, not this render projection.
        entities.Add(Cube(session, "crane:mast", "crane.mast",
            new Vector3(2.9f, 1.65f, 0), new Vector3(0.16f, 3.3f, 0.16f),
            CraneMaterial, RendererRepresentation.Interactive));
        entities.Add(Cube(session, "crane:boom", "crane.boom",
            new Vector3(0.95f, 3.22f, 0), new Vector3(3.9f, 0.16f, 0.16f),
            CraneMaterial, RendererRepresentation.Interactive));
        entities.Add(Cube(session, "crane:winch", "crane.winch",
            new Vector3(0.25f, 3.02f, 0), new Vector3(0.3f, 0.24f, 0.3f),
            CraneMaterial, RendererRepresentation.Interactive));
        entities.Add(Cube(session, "crane:harness", "operator.harness",
            new Vector3(0.25f, 1.55f, 0), new Vector3(0.28f, 1.2f, 0.28f),
            HarnessMaterial, RendererRepresentation.Interactive));
        entities.Add(Cube(session, "operator:body", "operator.avatar.body",
            new Vector3(0.25f, 0.9f, 0), new Vector3(0.36f, 0.52f, 0.24f),
            OperatorMaterial, RendererRepresentation.Interactive));
        entities.Add(Cube(session, "operator:head", "operator.avatar.head",
            new Vector3(0.25f, 1.28f, 0), new Vector3(0.24f, 0.24f, 0.24f),
            OperatorMaterial, RendererRepresentation.Interactive));

        var snapshot = new RenderSceneSnapshot(
            $"GitHackforFun.Minesweeper.{session.SessionId:D}",
            game.Revision,
            CoordinateFrame,
            "metres",
            entities,
            BuildResourceManifest(game.Revision),
            $"{session.SessionId:D}:{game.Revision}");

        return new MinesweeperTabletopSceneProjection(snapshot, BuildResources());
    }

    /// <summary>Resolves a renderer hit identity to the current session's stable row/column cell.</summary>
    public static bool TryResolveCell(
        MinesweeperSession session,
        RenderEntityId entity,
        out int row,
        out int column)
    {
        ArgumentNullException.ThrowIfNull(session);
        foreach (var cell in session.Game.GetCells())
        {
            if (GetStableEntityId(session.SessionId, $"cell:{cell.Row}:{cell.Column}") != entity.Value)
                continue;

            row = cell.Row;
            column = cell.Column;
            return true;
        }

        row = -1;
        column = -1;
        return false;
    }

    private static RenderSceneEntity Cube(
        MinesweeperSession session,
        string identity,
        string role,
        Vector3 position,
        Vector3 scale,
        ulong material,
        RendererRepresentation representation) =>
        new(
            new RenderEntityId(GetStableEntityId(session.SessionId, identity)),
            role,
            Matrix4x4.CreateScale(scale) * Matrix4x4.CreateTranslation(position),
            new RenderResourceId(CubeGeometry),
            new RenderResourceId(material),
            indexCount: 36,
            firstIndex: 0,
            baseVertex: 0,
            representation);

    private static ulong GetStableEntityId(Guid sessionId, string identity)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"{sessionId:N}:{identity}"));
        var value = BitConverter.ToUInt64(bytes, 0) & 0x001F_FFFF_FFFF_FFFFUL;
        return value == 0 ? 1UL : value;
    }

    private static ulong GetCellMaterial(CellSnapshot cell) => cell.State switch
    {
        CellState.Hidden => HiddenMaterial,
        CellState.Flagged => FlaggedMaterial,
        CellState.Revealed when cell.IsMine => MineMaterial,
        CellState.Revealed => RevealedMaterial,
        _ => throw new ArgumentOutOfRangeException(nameof(cell))
    };

    private static IReadOnlyList<RenderSceneResource> BuildResourceManifest(long sourceRevision) =>
    [
        new(new RenderResourceId(QuadGeometry), RenderSceneResourceKind.Geometry, 0),
        new(new RenderResourceId(CubeGeometry), RenderSceneResourceKind.Geometry, 0),
        new(new RenderResourceId(HiddenMaterial), RenderSceneResourceKind.Material, 0),
        new(new RenderResourceId(FlaggedMaterial), RenderSceneResourceKind.Material, 0),
        new(new RenderResourceId(RevealedMaterial), RenderSceneResourceKind.Material, 0),
        new(new RenderResourceId(MineMaterial), RenderSceneResourceKind.Material, 0),
        new(new RenderResourceId(TableMaterial), RenderSceneResourceKind.Material, 0),
        new(new RenderResourceId(BinMaterial), RenderSceneResourceKind.Material, 0),
        new(new RenderResourceId(CraneMaterial), RenderSceneResourceKind.Material, 0),
        new(new RenderResourceId(HarnessMaterial), RenderSceneResourceKind.Material, 0),
        new(new RenderResourceId(OperatorMaterial), RenderSceneResourceKind.Material, 0)
    ];

    private static VisualizerResourceCatalog BuildResources()
    {
        var resources = new VisualizerResourceCatalog();
        resources.SetGeometry(new VisualizerResourceId(QuadGeometry),
            new VisualizerGeometry(1,
            [
                new VisualizerVertex(new Vector3(-0.5f, 0, -0.5f), Vector3.UnitY, new Vector2(0, 0), Vector4.One),
                new VisualizerVertex(new Vector3(0.5f, 0, -0.5f), Vector3.UnitY, new Vector2(1, 0), Vector4.One),
                new VisualizerVertex(new Vector3(0.5f, 0, 0.5f), Vector3.UnitY, new Vector2(1, 1), Vector4.One),
                new VisualizerVertex(new Vector3(-0.5f, 0, 0.5f), Vector3.UnitY, new Vector2(0, 1), Vector4.One)
            ],
            [0, 2, 1, 0, 3, 2]));

        resources.SetGeometry(new VisualizerResourceId(CubeGeometry),
            new VisualizerGeometry(1,
            [
                new VisualizerVertex(new Vector3(-0.5f, -0.5f, -0.5f), Vector3.UnitY, new Vector2(0, 0), Vector4.One),
                new VisualizerVertex(new Vector3(0.5f, -0.5f, -0.5f), Vector3.UnitY, new Vector2(1, 0), Vector4.One),
                new VisualizerVertex(new Vector3(0.5f, 0.5f, -0.5f), Vector3.UnitY, new Vector2(1, 1), Vector4.One),
                new VisualizerVertex(new Vector3(-0.5f, 0.5f, -0.5f), Vector3.UnitY, new Vector2(0, 1), Vector4.One),
                new VisualizerVertex(new Vector3(-0.5f, -0.5f, 0.5f), Vector3.UnitY, new Vector2(0, 0), Vector4.One),
                new VisualizerVertex(new Vector3(0.5f, -0.5f, 0.5f), Vector3.UnitY, new Vector2(1, 0), Vector4.One),
                new VisualizerVertex(new Vector3(0.5f, 0.5f, 0.5f), Vector3.UnitY, new Vector2(1, 1), Vector4.One),
                new VisualizerVertex(new Vector3(-0.5f, 0.5f, 0.5f), Vector3.UnitY, new Vector2(0, 1), Vector4.One)
            ],
            [0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6, 0, 4, 5, 0, 5, 1, 3, 2, 6, 3, 6, 7, 0, 3, 7, 0, 7, 4, 1, 5, 6, 1, 6, 2]));

        SetMaterial(resources, HiddenMaterial, new Vector4(0.10f, 0.20f, 0.30f, 1f));
        SetMaterial(resources, FlaggedMaterial, new Vector4(0.88f, 0.48f, 0.12f, 1f));
        SetMaterial(resources, RevealedMaterial, new Vector4(0.30f, 0.48f, 0.58f, 1f));
        SetMaterial(resources, MineMaterial, new Vector4(0.86f, 0.16f, 0.20f, 1f));
        SetMaterial(resources, TableMaterial, new Vector4(0.22f, 0.16f, 0.11f, 1f));
        SetMaterial(resources, BinMaterial, new Vector4(0.78f, 0.58f, 0.22f, 1f));
        SetMaterial(resources, CraneMaterial, new Vector4(0.30f, 0.46f, 0.54f, 1f));
        SetMaterial(resources, HarnessMaterial, new Vector4(0.88f, 0.62f, 0.18f, 1f));
        SetMaterial(resources, OperatorMaterial, new Vector4(0.72f, 0.28f, 0.18f, 1f));
        return resources;
    }

    private static void SetMaterial(VisualizerResourceCatalog resources, ulong id, Vector4 color) =>
        resources.SetMaterial(new VisualizerResourceId(id), new VisualizerMaterial(1, color));

    private const ulong QuadGeometry = 1;
    private const ulong CubeGeometry = 2;
    private const ulong HiddenMaterial = 101;
    private const ulong FlaggedMaterial = 102;
    private const ulong RevealedMaterial = 103;
    private const ulong MineMaterial = 104;
    private const ulong TableMaterial = 105;
    private const ulong BinMaterial = 106;
    private const ulong CraneMaterial = 107;
    private const ulong HarnessMaterial = 108;
    private const ulong OperatorMaterial = 109;
}
