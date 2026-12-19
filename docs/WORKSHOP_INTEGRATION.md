# Workshop Integration Contract

> Current source-backed snapshot for `development`, updated 2026-12-12. A repository dependency or architecture diagram is not proof of a completed host integration.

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

- Validated board configuration, seeded mine placement, adjacent counts, immutable cell snapshots, flag/unflag, safe first accepted reveal, flood reveal, numbered-cell chord, win/loss, and mine exposure after loss.
- First-reveal relocation preserves configured mine count and recalculates all adjacency values; mine cells report zero adjacent count.
- `MinesweeperGame.Reset()` restores the original seeded layout, clears cell states/counters, resets the first-reveal random stream, returns the game to `InProgress`, and increments the monotonic revision once. It retains the same game object.
- `MinesweeperSession` owns one game and stable session ID. `Flat2D`, `Spatial3D`, and `FirstPerson` are presentation selections over the same live session; they do not create new boards.
- Revision increments once for accepted reveal/flag/chord actions and explicit reset. Rejected/no-op reveal/flag/chord actions do not advance it. A chord is one mutation even when it reveals several cells.

## Implemented consumer boundary: FSM_UserIO

GitHackforFun.UserIO consumes the published `TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1` `SemanticIntent` contract.

- `MinesweeperIntentAdapter` translates GUI Reveal/Flag/Chord command IDs into application-owned semantic intent names and a typed `CellAddress`.
- `MinesweeperIntentDispatcher` validates intent and board target, invokes a host-supplied `IMinesweeperIntentAuthorizer`, and only then applies Reveal/ToggleFlag/Chord to the same live session.
- The immutable dispatch result reports status, changed cells, and resulting game revision. There is no permissive default authorizer.

This does not provide physical keyboard, pointer, touch, voice, or controller capture; identity authentication; or a concrete host authorization policy. Those remain host responsibilities.

## Implemented consumer boundary: GUI.Core

GitHackforFun.GUI consumes the actual GUI.Core source project, pinned in CI to development commit `00dd7ab242056d9837fc7a9658b11b3624091977`.

`MinesweeperGuiProjection` builds an immutable `GuiNode` tree from the live session:
- session ID, presentation, and game revision;
- game status, remaining safe cells, and flag count;
- stable row/column cell identity and visible state;
- declarative Reveal/Flag command IDs and a conditional Chord command for revealed numbered cells, matching the FSM_UserIO adapter.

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

## Browser-local Pages client

`GitHackforFun.MineKeeper.Web` is a .NET 10 Blazor WebAssembly client that references Core and UserIO. The Pages workflow publishes it, copies the publish `wwwroot` into `site/minekeeper/`, validates the relative base URL and local Blazor bootstrap, and then passes the exact validated site artifact to the pinned CiAi deployment adapter.

The client runs one local MinesweeperSession in the browser. Reveal/flag/chord gestures become the existing semantic intent request and pass through MinesweeperIntentDispatcher. Its `LocalSessionAuthorizer` is deliberately bound to the single in-memory session and supports RevealCell, ToggleFlag, and ChordCell. It is suitable only for local single-player gameplay; it does not authenticate a remote user, protect a server-side session, or authorize network actions.

The client supports Recruit, Surveyor, and Commander board presets, reveal, context-menu flagging, double-click chord on revealed numbered cells, touch flag mode, counters, win/loss feedback, reset of the original seeded layout, and new local surveys. It is not an ASP.NET Core server, not a WebApp adapter, and not a canonical FSM_COS RuntimeAssembly-backed Experience. Native browser keyboard operation is available through focusable buttons (Tab navigation and Enter/Space activation), alongside pointer and touch interaction. This is not a host-level FSM_UserIO physical-device adapter; arrow-key board navigation, voice/controller capture, dimensional unfolding, FPS traversal, multiplayer, and GPU/presented rendering remain unimplemented. Automated real-browser interaction tests are still a verification gap.

The root Pages experience remains the cinematic Hollow Signal introduction and source-linked Observatory. Its board illustration is not the playable surface; the actual client is `/minekeeper/`. StoryBuilder owns the visitor journey and visual composition; GitHackforFun owns the domain and browser-client implementation. Coordination is tracked in [StoryBuilder issue #36](https://github.com/TrentBest/StoryBuilder/issues/36). The initial static-only deployment [run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755) is historical only. The browser-local client is now live following successful validation, artifact upload, and CiAi deployment in [run 48484216493](https://github.com/TrentBest/GitHackforFun/actions/runs/48484216493).

## Verification evidence

- Core / GUI.Core / FSM_UserIO suite: 33/33 passed on the Mine Keeper candidate in [Core Tests run 48456948256](https://github.com/TrentBest/GitHackforFun/actions/runs/48456948256).
- Renderer / Visualize integration: 2/2 passed on the same candidate in [run 48456948117](https://github.com/TrentBest/GitHackforFun/actions/runs/48456948117).
- An earlier Pages attempt [run 48456948493](https://github.com/TrentBest/GitHackforFun/actions/runs/48456948493) successfully compiled/staged the WebAssembly artifact but failed the content validator because an obsolete disclosure phrase was missing. The corrected candidate passed validation, artifact upload, and CiAi deployment in [run 48484216493](https://github.com/TrentBest/GitHackforFun/actions/runs/48484216493).

- [Core Tests run 48253156479](https://github.com/TrentBest/GitHackforFun/actions/runs/48253156479): **33/33 passed** on candidate `40036f79205c6fa00da433853e54d14dbb4c9cce`. Includes domain/reset, session continuity, revision, FSM_UserIO translation/dispatch, and GUI.Core projection tests.
- [Renderer / Visualize run 48253156537](https://github.com/TrentBest/GitHackforFun/actions/runs/48253156537): **2/2 passed** on the same candidate.
- [Pages run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755): validation, artifact upload, and CiAi deployment succeeded.
- [Sith Policy run 48252302812](https://github.com/TrentBest/GitHackforFun/actions/runs/48252302812): failed because the repository has three branches instead of exactly `development` and `master`. `FSM_AbstractionBuildout` is 143 commits behind and 0 ahead; no branch was deleted.

## SimpleDemos domain comparison

The SimpleDemos Minesweeper domain and draft WPF proposal were reviewed. It has useful ideas such as stable value-type cell identity and reset to the original layout, but it is a separate game engine and does not carry GitHackforFun's session/revision, FSM_UserIO dispatch, GUI.Core, and Renderer/Visualize integration. The reset capability was implemented directly in GitHackforFun.Core to preserve one authoritative game domain. No source was moved, no PR was merged, and no files were deleted. See [GitHackforFun issue #5](https://github.com/TrentBest/GitHackforFun/issues/5) for the assessment.

## Next integration gates

1. Pass the corrected Pages validation and verify the deployed local client in a browser.
2. Agree and verify the canonical WebApp execution-owner / RuntimeAssembly boundary before adding a WebApp adapter. Do not create a parallel heartbeat or duplicate game rules in JavaScript.
3. Add automated browser interaction coverage and evaluate a roving-focus/arrow-key board model with assistive-technology testing; retain native Tab/Enter/Space, pointer, and touch interaction.
3. Extend Renderer/Visualize toward a real host presentation surface through the owning host/rendering domains.
4. Implement the 2D-to-3D transition as a presentation transform over the same session and cell identities, with reduced-motion and input-gating behavior.
5. Add first-person traversal and single-player objectives before any multiplayer work.
6. Add Beacon Run only after transport, team membership, authority, synchronization, reconnect, and recovery are implemented and tested.

## Evidence rules

A green domain test does not prove a host integration. A `GuiNode` tree is not a rendered interface. A CPU SVG artifact is not a presented frame. A static Pages deployment is not a live WebApp game. Planned capabilities remain planned until their behavior and host-specific tests exist.


## Numbered-cell chord — 2026-12-12

The core now supports the classic chord action: when a revealed numbered cell has exactly the displayed number of adjacent flags, one action reveals its remaining hidden neighbors. If a flag is misplaced, the chord can expose a mine and end the game. A successful chord advances the monotonic game revision once for the action, not once per revealed cell; a mismatched or otherwise inapplicable chord is a no-op. The browser maps a double-click to the application-owned `ChordCell` semantic intent, which is translated by `MinesweeperIntentAdapter` and authorized by the same session-bound authorizer before `MinesweeperIntentDispatcher` calls the Core domain method. This does not add physical-device capture or a new host adapter.


## Hermit participant boundary — 2026-12-19

GitHackforFun now exposes a versioned, read-only participant observation through `GitHackforFun.UserIO.MinesweeperObservationProjector` (contract `1.0.0`). It projects the existing Core session; it does not create another game, copy rules, or mutate state.

- The observation carries game type, stable session ID, monotonic revision, dimensions, configured mine count, flag count, remaining safe cells, status, and row/column cell identities.
- Cell state is serialized by stable name. A hidden or flagged cell has `IsMine=null` and `AdjacentMines=null`; only revealed cells expose mine truth, and only revealed safe cells expose their adjacent count. A loss exposes mines because Core has already revealed them.
- The projection is intentionally separate from `MinesweeperIntentDispatcher`. It does not authenticate a participant, authorize an action, accept remote proposals, deduplicate action IDs, compare expected revisions, persist sessions, or provide transport.
- Four regression tests cover hidden, flagged, revealed-safe, and loss observations. Their CI run is pending at this documentation update.
- Hermit's existing provider-neutral proposal envelope is the intended proposal shape. The agreed game-specific actions map to the existing FSM_UserIO semantic names: `reveal-cell` → `githackforfun.minesweeper.reveal-cell`, `toggle-flag` → `githackforfun.minesweeper.toggle-flag`, and `chord-cell` → `githackforfun.minesweeper.chord-cell`. The host must bind the participant to the session, authorize every action, compare `expectedRevision` before dispatch, deduplicate `actionId`, invoke the existing dispatcher, and return a fresh observation. Hermit must not mark an action verified until that authoritative observation confirms the resulting revision and state.
- Integration work is tracked in [GitHackforFun #8](https://github.com/TrentBest/GitHackforFun/issues/8) and [Hermit #19](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/19). This is the observation seam only; Hermit cannot yet play the live browser-local session.


## Hermit proposal-to-dispatch bridge — 2026-12-19

GitHackforFun now also supplies `MinesweeperParticipantActionDispatcher` in UserIO. It accepts the versioned Hermit proposal DTO (`contractVersion`, `actionId`, `sessionId`, `expectedRevision`, `participantId`, `actionType`, and nested `payload.row/column`), verifies contract/session/revision, asks a required participant authorizer, translates the three supported action types into the existing FSM_UserIO semantic intents, and then calls the existing intent dispatcher with its separate required policy authorizer. The result includes a fresh redacted observation.

The compare-and-dispatch sequence, semantic dispatcher, and observation projection share the session's internal synchronous mutation gate. This prevents two calls through these dispatchers from interleaving their revision check and mutation. All host mutations must use the same dispatcher boundary; direct mutation through the public Core game object bypasses that gate and is not a supported remote-host path.

This is still an in-process adapter, not a network/session host. The host must authenticate the principal, bind the participant to the correct session, durably deduplicate `actionId` before dispatch, own session lifecycle/persistence, and reconcile the returned observation before reporting `verified`. No remote gameplay or Hermit turn is claimed.
