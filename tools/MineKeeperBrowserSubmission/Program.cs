using System.Text.Json;
using GitHackforFun.Core.Minesweeper;
using GitHackforFun.Visualization;

var outputPath = args.Length > 0
    ? args[0]
    : Path.Combine("artifacts", "visualizer-frame-submission.json");
var outputDirectory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
if (!string.IsNullOrEmpty(outputDirectory))
    Directory.CreateDirectory(outputDirectory);

// This is an actual authoritative Mine Keeper session, not a hand-authored
// Visualizer fixture. Reveal and flag operations mutate this same Core session.
var session = MinesweeperSession.Create(new BoardConfiguration(9, 9, 10), seed: 42017);
var revealTarget = session.Game.GetCells().FirstOrDefault(cell => !cell.IsMine && cell.AdjacentMines > 0)
    ?? throw new InvalidOperationException("The seeded Mine Keeper board has no safe numbered cell for a deterministic reveal.");
var revealed = session.Game.Reveal(revealTarget.Row, revealTarget.Column);
if (revealed.Count == 0)
    throw new InvalidOperationException("The seeded Mine Keeper session did not accept its initial reveal.");

var hiddenCell = session.Game.GetCells().FirstOrDefault(cell => cell.State == CellState.Hidden)
    ?? throw new InvalidOperationException("The Mine Keeper session has no hidden cell available for a marker.");
if (!session.Game.ToggleFlag(hiddenCell.Row, hiddenCell.Column))
    throw new InvalidOperationException("The Mine Keeper session rejected the marker mutation.");

var json = MinesweeperVisualizationArtifactBuilder.BuildBrowserSubmissionJson(session);
using var document = JsonDocument.Parse(json);
var root = document.RootElement;
if (root.GetProperty("schema").GetString() != "visualize.browser-submission.v1")
    throw new InvalidOperationException("The exporter returned an unexpected browser submission schema.");
if (root.GetProperty("source").GetProperty("sourceId").GetString() != session.SessionId.ToString("D"))
    throw new InvalidOperationException("The browser submission lost its authoritative Mine Keeper session identity.");
if (root.GetProperty("source").GetProperty("sourceRevision").GetInt64() != session.Game.Revision)
    throw new InvalidOperationException("The browser submission lost its authoritative Mine Keeper revision.");

await File.WriteAllTextAsync(outputPath, json);
Console.WriteLine($"MINEKEEPER_SESSION={session.SessionId:D}");
Console.WriteLine($"MINEKEEPER_REVISION={session.Game.Revision}");
Console.WriteLine($"MINEKEEPER_CELLS={session.Game.Configuration.Width * session.Game.Configuration.Height}");
Console.WriteLine($"MINEKEEPER_REVEALED={revealed.Count}");
Console.WriteLine($"MINEKEEPER_FLAGGED={hiddenCell.Row},{hiddenCell.Column}");
Console.WriteLine($"VISUALIZER_COMMANDS={root.GetProperty("commands").GetArrayLength()}");
Console.WriteLine($"VISUALIZER_SUBMISSION={Path.GetFullPath(outputPath)}");
