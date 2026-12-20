# GitHackforFun — Experience Architecture

## Core invariant

**One live game session is presented through multiple modes and hosts.** A mode change changes how the session is seen and controlled; it does not regenerate or fork the game state.

The first proof is a complete 2D Minesweeper game. The signature reveal maps that exact board into 3D. The next evolution makes the 3D mine traversable and gives two teams an objective on opposite sides of the field.

## Experience progression

| Stage | Player experience | Domain behavior | Status |
|---|---|---|---|
| 2D survey | Familiar Minesweeper board | Seeded board, reveal, flag, adjacency, win/loss | Core/session rules and browser-local Blazor WebAssembly client implemented and deployed; Core/UserIO CI passed 33/33 |
| Dimensional shift | Board unfolds into 3D | Same cell IDs, hazards, reveals, and flags | Planned |
| Mine traversal | FPS exploration | Spatial movement, cell interaction, hazard/objective rules | Planned |
| Beacon Run | Team capture-the-flag | Team/session state, flags, scoring, synchronized commands | Planned; networking not implemented |
| Technology observatory | Inspect composition | Live state/event projection and source-linked ownership map | Partial: GUI.Core tree and Renderer → Visualize CPU SVG artifact verified; no live presentation surface |

## Domain boundaries

### Game domain

Owns board configuration and deterministic generation; cell identity, coordinates, hazard data, and adjacency; reveal/flag state and Minesweeper terminal rules; mode-independent session identity and lifecycle; and later team membership, spawn sides, flag ownership, captures, scoring, match phases, and validated player commands.

It does not own DOM, WPF, Unity, Helix, browser canvas, headset APIs, renderer-specific objects, host window lifecycle, camera transforms, input-device polling, audio playback, or network sockets.

### Experience and mode composition

Modes are bounded behavior sets over the same domain:
- Survey mode: select, reveal, and flag.
- Dimensional transition: coordinates presentation transforms.
- Exploration mode: move and interact in the spatial mine.
- Team mode: apply team objectives and capture rules.

A mode controller may use FSM_API to orchestrate lifecycle and legal transitions. Keep cell collections, coordinates, counters, and snapshots as ordinary domain data; do not create an FSM per cell without a concrete lifecycle need.

### Presentation adapters

- 2D adapter maps board coordinates to a legible grid and gestures to domain commands.
- 3D adapter maps cell IDs to spatial objects/instances and reflects the same snapshots.
- FPS adapter maps player movement and interaction to host-independent intents.
- Observatory adapter projects real state transitions and component boundaries into an explorable explanation.

Presentations must not independently calculate Minesweeper rules.

## Dimensional transition: the unfolding board

The transition is a view-space operation:
1. Capture the current board snapshot and stable cell IDs.
2. Resolve each cell's 2D source transform and 3D destination transform.
3. Interpolate position and scale with lerp plus a chosen easing curve.
4. Interpolate orientation with quaternion slerp where orientation changes.
5. Animate the board pivot and camera in a coordinated timeline.
6. Keep input deterministic during transition: queue supported intents or temporarily gate them.
7. Complete by switching the active presentation adapter; do not recreate the domain session.

A convincing visual may combine rotation, depth offsets, staggered cell motion, and camera parallax. Renderer should tune the effect. Reduced-motion preferences should offer a short crossfade or instant transformation without changing the result.

## FSM/API composition as a learning surface

A player action can be traced as:

Physical device (host-owned) -> GUI command ID -> FSM_UserIO SemanticIntent + CellAddress -> host-supplied authorizer -> MinesweeperIntentDispatcher -> game/session domain mutation -> revisioned GUI/Renderer projection -> observability explanation.

FSM_API should orchestrate meaningful lifecycle and interaction transitions at the correct boundaries. The observatory should show actual transition names, current state, and source links. Do not invent a generic event bus or assume specific APIs; integrate only after inspecting current development contracts and tests.

## Host model

- **AnyApp:** local desktop host; local-first execution and capability discovery.
- **WebApp:** browser host; public Pages and browser input.
- **MyVR:** immersive host; spatial input and headset presentation.

Each host supplies lifecycle, input, rendering integration, and platform capabilities. It must not own a separate Minesweeper rules engine. Host APIs and packaging paths must be verified in each repository before code is written.

CiAi governs authorized CI and Pages delivery through the approved reusable workflow and repository configuration. A green workflow or deployed Pages URL proves only the workflow it actually ran; it does not prove the other hosts are integrated.

## Multiplayer contract

Capture-the-flag is not a skin over a single-player game. Before calling it multiplayer, implement and test:
- Session creation, team assignment, and membership.
- Spawn-side and opposing-flag rules.
- Authoritative validation of reveal, movement, pickup, drop, and capture commands.
- Versioned state replication and deterministic conflict policy.
- Duplicate, delayed, and out-of-order message handling.
- Disconnect/reconnect and authority-loss recovery.
- Match completion and replayable diagnostics.

The minefield is the shared tactical space. The flag objective supplies direction; Minesweeper knowledge supplies strategic value. Players can scout safe corridors, communicate routes, escort a carrier, or take a risky shortcut. Define what information a player/team is allowed to know; do not silently convert puzzle reveals into omniscient FPS visibility.

## Reuse and teaching contract

Every major component should have a short responsibility explanation, a real implementation and focused test/example link where available, an input/output or state contract, a reuse path, and an explicit status: implemented, verified, in progress, or planned.

No persistence requirement is needed for the dimensional reveal. Preserve the current session in memory. Add persistence only when a concrete player-facing requirement justifies it.

## Implementation sequence

1. Retire the assumption that WPF/Helix is the required host; inventory what can be removed after replacement proof.
2. Finish and execute domain tests; expand coverage for missing edge cases.
3. Define session/mode contracts and integrate against the exact FSM_API development source.
4. Extend the browser-local 2D presentation with keyboard-first board navigation and browser accessibility verification; coordinate the canonical WebApp host separately.
5. Prototype the 2D-to-3D transition using stable cell identity and the same snapshots.
6. Add spatial traversal and single-player objectives.
7. Specify and implement multiplayer protocol and capture-the-flag rules with failure tests.
8. Implement AnyApp, WebApp, and MyVR adapters against their current contracts.
9. Coordinate Renderer/Visualize and StoryBuilder deliverables.
10. Use CiAi's approved workflow for CI and eventual Pages delivery after tests and content are ready.

## Verification gates

- Domain tests pass on a supported .NET runner.
- 2D UI can complete a full Minesweeper session.
- Mode transition preserves session ID, cell IDs, seed, hazards, reveals, flags, and terminal state.
- 3D presentation is a projection of domain snapshots, not a second rules implementation.
- FPS controls work with an accessible non-FPS alternative.
- Multiplayer claims are withheld until synchronization and recovery tests pass.
- AnyApp, WebApp, and MyVR each have independent host smoke-test evidence.
- Pages accurately distinguishes verified features from planned features.


## Host integration evidence reviewed — 2026-12-08

The host repositories are real, but their current evidence must not be overstated:

- **AnyApp** has a desktop-host architecture and a static Host Deck Pages showcase. Its documented target composes Experiences through FSM_COS and receives a RuntimeAssembly, but its README still tracks the RuntimeAssembly-to-FSM_Execution handoff as incomplete. Its current Pages workflow is a useful CiAi governance example: pinned checkout and artifact actions, a pinned CiAi repository-contract workflow, and deployment gated behind an explicit workflow_dispatch input defaulting to false. GitHackforFun must not copy AnyApp-specific page markers.
- **WebApp** is explicitly the browser-facing manifestation of AnyApp/FSM_COS, not a separate application runtime. Its README says the current development prototype still creates a page FSM and 100 actor FSM contexts and advances them through a private heartbeat; that is transitional and not the intended canonical composition path. Its Pages portal is a static architecture explanation, not proof of a fully hosted GitHackforFun Experience.
- **MyVR** has a portable core and an Android/OpenXR frame-and-stereo-view milestone. Its README explicitly says this is not yet a rendered VR Experience: no primary-stereo swapchain/projection-layer scene rendering, live controller/hand input, canonical Experience resolver, or Moniker-to-Workshop transition is implemented. The Pages preview is an authored browser orientation, not a headset session.

Consequently, the GitHackforFun integration should be staged against each host's real boundary and current maturity. AnyApp, WebApp, and MyVR are not interchangeable render targets; each has a distinct host contract. Keep the shared game domain independent and add one adapter at a time with host-specific smoke-test evidence.


## Verified frame and provenance path — 2026-12-09

Each accepted game mutation advances MinesweeperGame.Revision exactly once; rejected/no-op actions leave it unchanged. The GUI projection carries this revision with the stable session ID.

For the first visualization proof, RendererComputationMachine uses an FSM_API-backed Renderer context to select Interactive representation for the board view. GitHackforFun.Visualization then creates a RenderFrame carrying the session ID and game revision. The existing RendererFrameAdapter maps it to a VisualizerFrame while retaining source provenance, and Visualize's SvgVisualizerBackend produces a deterministic CPU SVG artifact from the registered logical geometry/material resources.

This is a contract and data-flow proof, not a finished renderer: the SVG backend reports WasPresented=false and no GPU execution time. Observer-distance policy, adaptive representations, GPU/window/browser/headset presentation, and host input remain future integration work. The pinned source revisions and test evidence are recorded in [Workshop Integration](WORKSHOP_INTEGRATION.md).


## Verified semantic command path — 2026-12-09

The GUI.Core tree declares Reveal/Flag command IDs. MinesweeperIntentAdapter.TranslateCommand converts those IDs into FSM_UserIO SemanticIntent plus a typed CellAddress. MinesweeperIntentDispatcher validates the action and board bounds, invokes a host-supplied IMinesweeperIntentAuthorizer, and only then mutates the authoritative session. The result includes the updated game revision and changed cell snapshots.

The dispatcher does not capture physical input or authenticate a caller. Those remain host responsibilities. The test suite proves authorized, denied, unsupported, out-of-bounds, and illegal actions without silently mutating the board.


## Public Pages presentation boundary — 2026-12-09

The Pages candidate now includes a static, accessible narrative/Observatory introduction and a separate browser-local Blazor WebAssembly Mine Keeper client under `/minekeeper/`. The client instantiates the existing GitHackforFun.Core rules in WebAssembly, routes pointer/touch actions through GitHackforFun.UserIO semantic intent and dispatch, and uses a session-bound local authorizer. It is a real local single-player game, but not the canonical WebApp host adapter, ASP.NET Core server, or FSM_COS RuntimeAssembly execution path. The root Pages illustration remains illustrative; launch the actual game at `/minekeeper/`. FPS traversal, dimensional transition, and multiplayer remain planned.

A future WebApp host must consume the same host-neutral session/command contracts, supply browser input and authorization policy, and present actual GUI/Renderer output. It must not reproduce Minesweeper rules in JavaScript or create a second game session. The Pages narrative can evolve with that implementation, but status labels must continue to follow executable evidence.

## Concept-level 3D experience reference — SingularityBunnies

The owner identifies the SingularityBunnies `development` Pages exhibit as the preferred current proof-of-concept for an inhabitable 3D Workshop experience: [SingularityBunnies field station](https://github.com/TrentBest/SingularityBunnies/tree/development/site).

Use it as an experience-composition reference, not as an implementation dependency. The useful qualities are a full-viewport world, a clear first-person spatial frame, restrained telemetry, contextual interaction prompts, a deliberate entry moment, and enough working interaction to sell the concept before hero-level asset fidelity. Mine Keeper should reach that concept threshold with simple but coherent geometry, clear depth and lighting, reliable cell hit targets, camera controls, and readable camera-facing number labels. Fidelity can then improve in measured stages.

Do not copy the Bunnies exhibit's Three.js implementation or add a competing renderer. Mine Keeper's 3D adapter must be built against verified Workshop Renderer / Visualize / host contracts. Its spatial board remains a projection of the existing authoritative Minesweeper session; presentation quality, camera motion, and dimensional transitions cannot fork or mutate game state.

**Status:** reference and design direction only. Mine Keeper's dimensional unfolding, spatial camera, and 3D board are still planned until source implementation and tests prove otherwise.


## Terminal-state presentation contract

The browser presentation observes the authoritative terminal state after an authorized Core mutation. A win may animate the already-revealed safe cells as a completion flourish; a loss may identify the triggering mine and animate the board response. These effects do not reveal cells, change mine truth, alter counters, or synthesize terminal state. The detonation coordinate is presentation metadata only and is cleared when the current session is reset or replaced. Reduced-motion users receive the same final state and live announcement without motion. This first pass uses CSS effects; a richer physical debris / shockwave treatment remains future work.


## Owner direction correction — player entry, primary presentation, and cross-Experience continuity (2026-12-20)

This section supersedes earlier wording in this document wherever it describes 3D as an optional/opt-in preview or treats the familiar 2D board as the required default presentation.

- The permanent public entry remains `https://trentbest.github.io/GitHackforFun/minekeeper/`. It is the established link used by an existing family player. Preserve it; do not redirect, rename, or require a new URL.
- The intended primary presentation is immersive Workshop-native 3D tabletop/world space. A GUI control lets the player switch to a clean 2D presentation and back. Both are first-class projections of the same authoritative session and semantic actions.
- The existing 2D browser client remains playable during development, but its current existence does not make the future 3D presentation optional. The one-shot Visualize browser frame preview is integration evidence only, not a live 3D scene.
- Contextual Workshop information may later appear as diegetic environmental content (for example, a distant billboard), rather than intrusive banner advertising. The proposed every-ten-plays cadence is aspirational and not a first-slice requirement.
- A link to Holiday Sudoku must explicitly identify that it leaves GitHackforFun Pages for the separate TheSingularityWorkshop.Experiences Pages Experience. Ask first. Save and confirm the Mine Keeper match before navigating; if save fails or the player declines, remain in Mine Keeper.
- Mine Keeper owns its domain snapshot schema and persistence lifecycle. FSM_Serialization supplies byte-stream/representation primitives, not a persistence framework or generic schema registry. Resume the last valid match on return only after a validated, tested round trip.
- Holiday Sudoku retains its own rules and session. Only the generic tabletop presentation vocabulary may be reused.

See [Player Continuity and Contextual Navigation](PLAYER_CONTINUITY_AND_CONTEXTUAL_NAVIGATION.md) for the detailed contract and ownership split.
