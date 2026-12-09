# Workshop Integration Contract

> Current source-backed snapshot for `development`, updated 2026-12-09. A repository dependency or architecture diagram is not proof of a completed host integration.

## Purpose and ownership

GitHackforFun owns Minesweeper rules, board/session state, and game-specific composition. It consumes Workshop capabilities at their published or pinned source contracts; it does not replace their responsibilities.

| Capability | Owner | GitHackforFun responsibility |
|---|---|---|
| Game rules and session | GitHackforFun.Core | Authoritative board, state, revision, and continuity |
| Semantic intent | FSM_UserIO | Translate GUI/game actions into source-neutral intent |
| Authorization and dispatch | GitHackforFun host/application layer | Require host policy before mutating the session |
| Neutral GUI model | GUI.Core | Project game state into a declarative `GuiNode` tree |
| FSM abstractions | FSM_API | Reusable state-machine behavior; not a duplicate board engine |
| Runtime composition | FSM_COS / FSM_Execution | Canonical composition and execution boundaries |
| Representation and render computation | Renderer | Select representation and produce renderer-neutral frame data |
| Visualization backends | Visualize | Consume adapted frames and produce supported artifacts |
| Desktop host | AnyApp | Local host lifecycle, input, and presentation |
| Browser host | WebApp | Browser/server lifecycle, HTTP boundaries, input, and web presentation |
| Immersive host | MyVR | Headset lifecycle, spatial input, and immersive presentation |
| Narrative and visitor journey | StoryBuilder | Story, continuity, Pages composition, and reuse explanations |
| Governed automation | CiAi | Approved CI/deployment workflows |

## Implemented domain contract

Sources: [MinesweeperGame.cs](../src/GitHackforFun.Core/Minesweeper/MinesweeperGame.cs), [MinesweeperSession.cs](../src/GitHackforFun.Core/Minesweeper/MinesweeperSession.cs).

- Validated board configuration, seeded mine placement, adjacent counts, immutable cell snapshots, flag/unflag, safe first accepted reveal, flood reveal, win/loss, and mine exposure after loss.
- First-reveal relocation preserves configured mine count and recalculates all adjacency values; mine cells report zero adjacent count.
- `MinesweeperGame.Reset()` restores the original seeded layout, clears cell states/counters, resets the first-reveal random stream, returns the game to `InProgress`, and increments the monotonic revision once. It retains the same game object.
- `MinesweeperSession` owns one game and stable session ID. `Flat2D`, `Spatial3D`, and `FirstPerson` are presentation selections over the same live session; they do not create new boards.
- Revision increments once for accepted reveal/flag mutations and explicit reset. Rejected/no-op reveal/flag actions do not advance it.

## Implemented consumer boundary: FSM_UserIO

GitHackforFun.UserIO consumes the published `TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1` `SemanticIntent` contract.

- `MinesweeperIntentAdapter` translates GUI Reveal/Flag command IDs into application-owned semantic intent names and a typed `CellAddress`.
- `MinesweeperIntentDispatcher` validates intent and board target, invokes a host-supplied `IMinesweeperIntentAuthorizer`, and only then applies Reveal/ToggleFlag to the same live session.
- The immutable dispatch result reports status, changed cells, and resulting game revision. There is no permissive default authorizer.

This does not provide physical keyboard, pointer, touch, voice, or controller capture; identity authentication; or a concrete host authorization policy. Those remain host responsibilities.

## Implemented consumer boundary: GUI.Core

GitHackforFun.GUI consumes the actual GUI.Core source project, pinned in CI to development commit `00dd7ab242056d9837fc7a9658b11b3624091977`.

`MinesweeperGuiProjection` builds an immutable `GuiNode` tree from the live session:
- session ID, presentation, and game revision;
- game status, remaining safe cells, and flag count;
- stable row/column cell identity and visible state;
- declarative Reveal/Flag command IDs matching the FSM_UserIO adapter.

The projection does not render widgets, capture physical input, dispatch commands, authorize actions, or mutate the game. It is a neutral UI model, not a playable UI.

## Implemented consumer boundary: Renderer → Visualize

GitHackforFun.Visualization uses `RendererComputationMachine` with an FSM_API-backed context to select Interactive representation. It builds a `RenderFrame` with stable cell entity IDs, session ID, and exact game revision, then passes it through the existing Renderer `RendererFrameAdapter.AdaptWithProvenance` into Visualize's resource catalog and `SvgVisualizerBackend`.

This is a verified frame-contract and provenance path. The result is a deterministic CPU-side SVG artifact and reports `WasPresented=false` with no GPU execution time. It is not a GPU render or a presented window/browser/headset frame. Observer-distance/adaptive representation policy and live presentation remain unintegrated.

## Runtime and host maturity

- **FSM_API:** used through RendererComputationMachine for the verified Interactive representation transition. Direct FSM orchestration of the GitHackforFun game/session lifecycle is not yet connected.
- **FSM_COS / FSM_Execution:** remain composition/execution targets. GitHackforFun does not yet produce and advance a canonical RuntimeAssembly.
- **AnyApp:** intended local-first desktop host; no GitHackforFun adapter or smoke test is verified.
- **WebApp:** the current development repository contains a .NET 10 ASP.NET Core Razor Components host and real-host HTTP integration tests (health, Development/Testing-only echo/cookie probes, Production route isolation, and FSM_REST transport). Its local Moniker/landing simulation remains transitional, using page/actor FSMs and a private heartbeat. The typed FSM_COS `RuntimeAssembly` handoff to a canonical execution owner is not yet established. GitHackforFun has no WebApp adapter. Do not embed another private heartbeat or claim the static GitHub Pages site is the WebApp host.
- **MyVR:** intended immersive host; no GitHackforFun adapter or headset smoke test is verified.
- **StoryBuilder:** owns narrative, continuity, visitor journey, and Pages composition. GitHackforFun owns game and integration implementation. Coordination remains in [StoryBuilder issue #36](https://github.com/TrentBest/StoryBuilder/issues/36); no approval is implied.
- **CiAi:** GitHackforFun's Pages workflow delegates to CiAi's reusable deployment workflow pinned at `bad4febf3eb45233f8d824842b339c5c6ed1a7b2`. The deployment uses `actions/deploy-pages` pinned at `d6db90164ac5ed86f2b6aed7e0febac5b3c0c03e`. Checkout and Pages artifact actions are pinned in the caller workflow.

## Pages deployment

The live site at [trentbest.github.io/GitHackforFun](https://trentbest.github.io/GitHackforFun/) is a static cinematic introduction and source-linked Observatory. It has a visual trace of the implemented command/visualization chain, not live telemetry. It is not a playable browser game, a running WebApp host, or proof of a GPU/presented frame.

The first deployment completed successfully in [GitHackforFun Pages run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755), for candidate SHA `88c03618fd4e8c5c2a26b4420ce635f18eaa328f`. The site build validates the source and uploads the exact Pages artifact; the deployment job alone receives Pages write/OIDC permissions. The workflow is scoped to `development`.

## Verification evidence

- [Core Tests run 48252302823](https://github.com/TrentBest/GitHackforFun/actions/runs/48252302823): **33/33 passed** on candidate `40036f79205c6fa00da433853e54d14dbb4c9cce`. Includes domain/reset, session continuity, revision, FSM_UserIO translation/dispatch, and GUI.Core projection tests.
- [Renderer / Visualize run 48252302797](https://github.com/TrentBest/GitHackforFun/actions/runs/48252302797): **2/2 passed** on the same candidate.
- [Pages run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755): validation, artifact upload, and CiAi deployment succeeded.
- [Sith Policy run 48252302812](https://github.com/TrentBest/GitHackforFun/actions/runs/48252302812): failed because the repository has three branches instead of exactly `development` and `master`. `FSM_AbstractionBuildout` is 143 commits behind and 0 ahead; no branch was deleted.

## SimpleDemos domain comparison

The SimpleDemos Minesweeper domain and draft WPF proposal were reviewed. It has useful ideas such as stable value-type cell identity and reset to the original layout, but it is a separate game engine and does not carry GitHackforFun's session/revision, FSM_UserIO dispatch, GUI.Core, and Renderer/Visualize integration. The reset capability was implemented directly in GitHackforFun.Core to preserve one authoritative game domain. No source was moved, no PR was merged, and no files were deleted. See [GitHackforFun issue #5](https://github.com/TrentBest/GitHackforFun/issues/5) for the assessment.

## Next integration gates

1. Agree and verify the canonical WebApp execution-owner / RuntimeAssembly boundary before adding a GitHackforFun browser adapter. Do not create a parallel heartbeat or duplicate game rules in JavaScript.
2. Build a real accessible 2D presentation against the existing session, GUI tree, semantic command, authorization, and dispatch contracts.
3. Extend Renderer/Visualize toward a real host presentation surface through the owning host/rendering domains.
4. Implement the 2D-to-3D transition as a presentation transform over the same session and cell identities, with reduced-motion and input-gating behavior.
5. Add first-person traversal and single-player objectives before any multiplayer work.
6. Add Beacon Run only after transport, team membership, authority, synchronization, reconnect, and recovery are implemented and tested.

## Evidence rules

A green domain test does not prove a host integration. A `GuiNode` tree is not a rendered interface. A CPU SVG artifact is not a presented frame. A static Pages deployment is not a live WebApp game. Planned capabilities remain planned until their behavior and host-specific tests exist.
