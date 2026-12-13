using System.Globalization;
using GitHackforFun.Core.Minesweeper;
using GitHackforFun.UserIO;
using TheSingularityWorkshop.Workshop.Gui;

namespace GitHackforFun.GUI;

/// <summary>
/// Projects the authoritative Minesweeper session into the Workshop's neutral GUI tree.
/// The result declares commands; a host still owns dispatch, policy, and presentation.
/// </summary>
public static class MinesweeperGuiProjection
{
    public static GuiNode Build(MinesweeperSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        var game = session.Game;
        var root = GuiBuilder.Create("Screen", "minesweeper-screen")
            .Text("The Hollow Signal — Map Room")
            .Property("sessionId", session.SessionId.ToString("D", CultureInfo.InvariantCulture))
            .Property("presentation", session.Presentation.ToString())
            .Property("gameRevision", game.Revision.ToString(CultureInfo.InvariantCulture));

        root.Child("Status", "game-status", status => status.Text(game.Status.ToString()));
        root.Child("Status", "remaining-safe-cells", status =>
            status.Text(game.RemainingSafeCells.ToString(CultureInfo.InvariantCulture)));
        root.Child("Status", "flag-count", status =>
            status.Text(game.FlagCount.ToString(CultureInfo.InvariantCulture)));

        root.Child("Board", "minesweeper-board", board =>
        {
            foreach (var cell in game.GetCells())
            {
                var cellId = $"cell-{cell.Row}-{cell.Column}";
                board.Child("Cell", cellId, cellNode =>
                {
                    cellNode.Text(GetCellLabel(cell))
                        .Property("row", cell.Row.ToString(CultureInfo.InvariantCulture))
                        .Property("column", cell.Column.ToString(CultureInfo.InvariantCulture))
                        .Property("state", cell.State.ToString());

                    if (cell.State == CellState.Revealed && !cell.IsMine)
                        cellNode.Property("adjacentMines", cell.AdjacentMines.ToString(CultureInfo.InvariantCulture));

                    if (cell.State == CellState.Revealed)
                        cellNode.Property("isMine", cell.IsMine.ToString(CultureInfo.InvariantCulture));

                    cellNode.Child("Button", $"{cellId}-reveal", button =>
                        button.Text("Reveal").WithOnClick(MinesweeperIntentNames.RevealCell));
                    cellNode.Child("Button", $"{cellId}-flag", button =>
                        button.Text("Flag").WithOnClick(MinesweeperIntentNames.ToggleFlag));

                    if (cell.State == CellState.Revealed && !cell.IsMine && cell.AdjacentMines > 0)
                        cellNode.Child("Button", $"{cellId}-chord", button =>
                            button.Text("Chord").WithOnClick(MinesweeperIntentNames.ChordCell));
                });
            }
        });

        return root.Build();
    }

    private static string GetCellLabel(CellSnapshot cell) =>
        cell.State switch
        {
            CellState.Flagged => "⚑",
            CellState.Hidden => "·",
            CellState.Revealed when cell.IsMine => "✹",
            CellState.Revealed when cell.AdjacentMines == 0 => string.Empty,
            CellState.Revealed => cell.AdjacentMines.ToString(CultureInfo.InvariantCulture),
            _ => throw new ArgumentOutOfRangeException(nameof(cell))
        };
}
