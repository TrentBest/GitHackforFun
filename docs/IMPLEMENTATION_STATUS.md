# GitHackforFun — Current Implementation Status

> Authoritative snapshot for `development`, updated 2026-12-09. Historical design notes and superseded evidence have been removed from this status page; use the linked source and workflow runs as the verification record.

## Repository and governance

- Repository: [TrentBest/GitHackforFun](https://github.com/TrentBest/GitHackforFun)
- Default/reference branch: `master` (unchanged)
- Active implementation branch: `development`
- Current implementation commit at this review: `25660b7506d8b0f0276054b52910e72eacdf9996`
- Branch inventory: `development`, `master`, `FSM_AbstractionBuildout`.
- The extra branch is **143 commits behind and 0 ahead** of `development`; it contains no unique commits. Sith Policy run [48251248960](https://github.com/TrentBest/GitHackforFun/actions/runs/48251248960) fails because the repository has three branches instead of the required two. The extra branch has not been deleted; cleanup remains an owner action.
- No release, package publication, `master` change, secret change, or branch deletion was performed.

## Implemented domain

Source: [MinesweeperGame.cs](../src/GitHackforFun.Core/Minesweeper/MinesweeperGame.cs), [MinesweeperSession.cs](../src/GitHackforFun.Core/Minesweeper/MinesweeperSession.cs).

- Validated board dimensions and mine count.
- Seeded mine placement, adjacent counts, immutable cell snapshots, flag/unflag, safe first accepted reveal, zero-cell flood reveal, win/loss, and mine exposure after loss.
- First-reveal relocation preserves mine count and recalculates every adjacent count; mine cells report zero adjacent count.
- `MinesweeperGame.Reset()` restores the original seeded mine layout, clears reveals/flags/counters, resets the safe-opening random stream, returns to `InProgress`, and increments the monotonic revision once. It does not replace the game object.
- `MinesweeperSession` owns one game object and stable session ID. `Flat2D`, `Spatial3D`, and `FirstPerson` are presentation selections over that same session, not separate game modes or boards.
- The game revision advances for accepted reveal/flag mutations and explicit reset; rejected/no-op reveal/flag actions do not advance it.

## Implemented Workshop consumer boundaries

- **FSM_UserIO:** `MinesweeperIntentAdapter` translates GUI Reveal/Flag command IDs into the published `SemanticIntent` contract plus typed `CellAddress`.
- **Authorization and dispatch:** `MinesweeperIntentDispatcher` validates intent and board target, requires a host-supplied `IMinesweeperIntentAuthorizer`, and applies approved actions to the same live session. It has no permissive default policy.
- **GUI.Core:** `MinesweeperGuiProjection` projects session metadata, counters, cell identities/state, and declarative commands into the Workshop's neutral `GuiNode` tree. It does not render widgets or execute commands.
- **Renderer / Visualize:** `MinesweeperVisualizationArtifactBuilder` uses the pinned Renderer computation and Visualize adapter/backend contracts to produce a provenance-bearing CPU SVG artifact. The artifact reports `WasPresented=false`; it is not a GPU/window/browser/headset presentation.
- Exact source pins and responsibility boundaries are recorded in [Workshop Integration](WORKSHOP_INTEGRATION.md).

## Verification evidence

- Core, GUI.Core, FSM_UserIO adapter, and dispatcher suite: **33/33 passed** in [Core Tests run 48251250761](https://github.com/TrentBest/GitHackforFun/actions/runs/48251250761), on commit `25660b7506d8b0f0276054b52910e72eacdf9996`.
- Renderer / Visualize integration: **2/2 passed** in [run 48251248810](https://github.com/TrentBest/GitHackforFun/actions/runs/48251248810), on the same commit.
- Pages validation, artifact upload, and CiAi deployment: successful in [Pages run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755), deploying the static introduction at [trentbest.github.io/GitHackforFun](https://trentbest.github.io/GitHackforFun/). This deployment was for candidate `88c03618fd4e8c5c2a26b4420ce635f18eaa328f`; later commits in this slice changed Core and documentation, not the deployed site.
- Sith Policy: failed in [run 48251248960](https://github.com/TrentBest/GitHackforFun/actions/runs/48251248960) solely because the third branch remains.

## Not implemented or not verified

- A playable 2D board UI and real browser input/presentation.
- 2D-to-3D transform animation and camera/pivot choreography.
- First-person movement, collision, spatial interaction, and an accessible non-FPS alternative.
- Multiplayer transport, team membership, authoritative replicated state, conflict handling, reconnect, and recovery for Beacon Run.
- AnyApp, WebApp, and MyVR host adapters for this game. WebApp currently has a .NET 10 ASP.NET Core Razor Components host and HTTP integration tests, but its canonical FSM_COS RuntimeAssembly execution handoff is not established; GitHackforFun has no WebApp adapter.
- GPU or presented Renderer output. The current Visualize path is a CPU SVG artifact.
- Complete replacement of the legacy WPF/Helix prototype. Its old FSM callbacks still contain unfinished behavior; it is not the verified host-neutral implementation path.

## Pages and StoryBuilder

- The live Pages deployment is a cinematic static introduction and source-linked Observatory, not a playable game or WebApp host.
- The site uses a visual trace to explain the verified command/visualization pipeline; it is not live telemetry.
- StoryBuilder issue [#36](https://github.com/TrentBest/StoryBuilder/issues/36) remains the coordination point for narrative, visitor journey, and Pages composition. GitHackforFun owns domain and integration code. No StoryBuilder approval is implied by deployment.
- CiAi deployment is pinned to reusable workflow commit `bad4febf3eb45233f8d824842b339c5c6ed1a7b2`; the Pages run above is the deployment evidence.

## Next engineering gates

1. Build a real, accessible 2D presentation using the existing Core session, GUI tree, semantic command, authorization, and dispatch contracts—without duplicating Minesweeper rules in JavaScript.
2. Choose and verify the correct browser host boundary with WebApp before treating GitHub Pages as the game host.
3. Add the dimensional transition as a projection of the same session and cell identities.
4. Add first-person traversal and single-player objectives before multiplayer.
5. Add CTF only after transport, authority, synchronization, and recovery tests pass.
6. Continue StoryBuilder review of the actual visitor journey and keep every showcase claim tied to source/test evidence.

