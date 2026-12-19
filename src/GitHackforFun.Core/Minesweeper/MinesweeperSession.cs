using System;

namespace GitHackforFun.Core.Minesweeper;

/// <summary>
/// A live Minesweeper session whose game state is independent of its active presentation.
/// Presentation changes never recreate the board; host-specific adapters animate and render the transition.
/// </summary>
public sealed class MinesweeperSession
{
    private readonly object _sync = new();

    private MinesweeperSession(MinesweeperGame game)
    {
        Game = game ?? throw new ArgumentNullException(nameof(game));
        SessionId = Guid.NewGuid();
    }

    public Guid SessionId { get; }
    public MinesweeperGame Game { get; }
    public PresentationMode Presentation { get; private set; } = PresentationMode.Flat2D;

    public static MinesweeperSession Create(BoardConfiguration configuration, int seed, bool ensureFirstRevealSafe = true) =>
        new(MinesweeperGame.Create(configuration, seed, ensureFirstRevealSafe));

    /// <summary>Runs a synchronous session operation under the session's mutation gate.</summary>
    internal TResult ExecuteAtomically<TResult>(Func<TResult> operation)
    {
        if (operation is null) throw new ArgumentNullException(nameof(operation));
        lock (_sync)
            return operation();
    }

    /// <summary>
    /// Selects the presentation of the existing game. Animation, interpolation, camera motion,
    /// and input gating belong to the presentation/host layer, not this domain session.
    /// </summary>
    public void SetPresentation(PresentationMode presentation)
    {
        if (!Enum.IsDefined(typeof(PresentationMode), presentation))
            throw new ArgumentOutOfRangeException(nameof(presentation));

        Presentation = presentation;
    }
}

/// <summary>
/// Presentation choices for one live board. These are not separate game modes or board instances.
/// </summary>
public enum PresentationMode
{
    Flat2D,
    Spatial3D,
    FirstPerson
}
