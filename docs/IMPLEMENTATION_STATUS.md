# GitHackforFun — Current Implementation Status

> Authoritative snapshot for `development`, updated 2026-12-19. Use the linked source and workflow runs as the verification record.

## Repository and governance

- Repository: [TrentBest/GitHackforFun](https://github.com/TrentBest/GitHackforFun)
- Default/reference branch: `master` (unchanged)
- Active implementation branch: `development`
- Latest feature implementation candidate verified by Core, Renderer/Visualize, and Pages build/validation: `1f31508c0351d8ede4cbdabd5923912ba00e617e`. The Playwright browser-test project and dedicated Chromium workflow were introduced in `26451c309518bb5f8e58123894bf32c04b024a02`. Subsequent commits refresh evidence and StoryBuilder handoff documentation; the latest game/client behavior change remains feature candidate `1f31508c0351d8ede4cbdabd5923912ba00e617e`.
- Branch inventory: `development`, `master`, `FSM_AbstractionBuildout`.
- `FSM_AbstractionBuildout` is an ancestor of `development` and contains no commits unique to it; `development` is 184 commits ahead. Sith Policy run [48946229453](https://github.com/TrentBest/GitHackforFun/actions/runs/48946229453) fails because the repository has three branches instead of the required two. The extra branch has not been deleted; cleanup remains an owner action.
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

## Browser-local Mine Keeper client

- `src/GitHackforFun.MineKeeper.Web` is a .NET 10 Blazor WebAssembly application referencing the existing `GitHackforFun.Core` and `GitHackforFun.UserIO` projects. It does not implement Minesweeper rules in JavaScript.
- The browser client exposes Recruit (9×9 / 10 mines), Surveyor (16×16 / 40 mines), and Commander (30×16 / 99 mines) boards; reveal, context-menu flagging, double-click chord on revealed numbered cells, explicit Flag mode for touch, and a separate Place flag / Remove flag action selector. Place flag is the default flag action; Remove flag only clears an already flagged cell, while right-click remains a direct toggle shortcut. Counters, terminal status, reset, and a new-survey action are also present.
- Browser actions are translated through `MinesweeperIntentAdapter` and applied by `MinesweeperIntentDispatcher` to the same `MinesweeperSession`. The local authorizer accepts only the in-memory session instance it owns and the three supported semantic intent names (RevealCell, ToggleFlag, and ChordCell). It is intentionally a local single-player policy, not an authentication or remote-host authorization mechanism.
- Reset calls `MinesweeperGame.Reset()` and preserves the game object and session ID; choosing a new difficulty creates a new local session.
- Pages builds the app and stages the published `wwwroot` into `site/minekeeper/`. The relative base URL allows hosting under the repository subpath. The app is static WebAssembly; it does not run an ASP.NET Core server and is not the canonical WebApp/FSM_COS RuntimeAssembly execution path.
- Browser input supports native keyboard operation through focusable HTML buttons (Tab to move between available cells; Enter/Space to activate), pointer click, right-click flagging, and explicit Flag Mode for touch. This is browser-native control, not an FSM_UserIO physical-device adapter; arrow-key board navigation, voice, and controller capture are not connected. Automated real-browser interaction tests are not yet present. Dimensional unfolding, FPS traversal, and Beacon Run remain planned.

## Verification evidence

- Core / GUI / FSM_UserIO on the previous docs head `ba6411d858f0462ed6c1444a6ceb37b1fe27eeb1`: [run 49208305880](https://github.com/TrentBest/GitHackforFun/actions/runs/49208305880) passed.
- Renderer / Visualize on the same head: [run 49208305888](https://github.com/TrentBest/GitHackforFun/actions/runs/49208305888) passed.
- The latest candidate checks on `26451c309518bb5f8e58123894bf32c04b024a02` were queued/pending at this refresh: Core [49695057501](https://github.com/TrentBest/GitHackforFun/actions/runs/49695057501), Renderer / Visualize [49695057253](https://github.com/TrentBest/GitHackforFun/actions/runs/49695057253), and browser automation [49695056919](https://github.com/TrentBest/GitHackforFun/actions/runs/49695056919). Do not treat pending checks as passes.
- The earlier Pages artifact build/validation succeeded on feature candidate `1f31508c0351d8ede4cbdabd5923912ba00e617e`; no Pages deployment has been performed for the latest source changes.

## Not implemented or not verified

- Canonical WebApp host integration and FSM_COS RuntimeAssembly execution handoff.
- 2D-to-3D transform animation and camera/pivot choreography.
- First-person movement, collision, spatial interaction, and an accessible non-FPS alternative.
- Multiplayer transport, team membership, authoritative replicated state, conflict handling, reconnect, and recovery for Beacon Run.
- AnyApp, WebApp, and MyVR host adapters for this game. WebApp currently has a .NET 10 ASP.NET Core Razor Components host and HTTP integration tests, but its canonical FSM_COS RuntimeAssembly execution handoff is not established; GitHackforFun has no WebApp adapter.
- GPU or presented Renderer output. The current Visualize path is a CPU SVG artifact.
- Complete replacement of the legacy WPF/Helix prototype. Its old FSM callbacks still contain unfinished behavior; it is not the verified host-neutral implementation path.

## Pages and StoryBuilder

- The deployed Pages site contains a cinematic static introduction and source-linked Observatory plus a browser-local playable Mine Keeper client at `/minekeeper/`. It is not a WebApp server host or canonical FSM_COS RuntimeAssembly-backed Experience.
- The site uses a visual trace to explain the verified command/visualization pipeline; it is not live telemetry.
- StoryBuilder issue [#36](https://github.com/TrentBest/StoryBuilder/issues/36) remains the coordination point for narrative, visitor journey, and Pages composition. GitHackforFun owns domain and integration code. No StoryBuilder approval is implied by deployment.
- CiAi deployment is pinned to reusable workflow commit `bad4febf3eb45233f8d824842b339c5c6ed1a7b2`; the Pages run above is the deployment evidence.

## Next engineering gates

1. Add automated real-browser smoke tests for reveal, flag/unflag, correctly matched and mismatched chord gestures, reset, win/loss, keyboard activation, responsive layout, and repository-subpath navigation; then verify the deployed `/minekeeper/` client in a real browser.
2. Coordinate with WebApp on the canonical browser host boundary; do not represent the static local client as a WebApp/FSM_COS Experience.
3. Add the dimensional transition as a projection of the same session and cell identities.
4. Add first-person traversal and single-player objectives before multiplayer.
5. Add CTF only after transport, authority, synchronization, and recovery tests pass.
6. Continue StoryBuilder review of the actual visitor journey and keep every showcase claim tied to source/test evidence.



## Domain capability refresh — 2026-12-12

- Added classic numbered-cell chord behavior to `GitHackforFun.Core`: a revealed numbered cell may reveal its hidden neighbors only when adjacent flag count equals its displayed hazard count. Incorrectly placed flags can still expose a mine and end the game.
- A chord is one accepted domain mutation and advances the game revision once, regardless of how many safe cells it reveals. A rejected/mismatched chord does not advance the revision.
- Added the `ChordCell` semantic intent, authorization-gated dispatcher path, and double-click gesture in Mine Keeper. This keeps browser gesture handling outside the game rules and preserves the existing session-authorizer boundary.
- Added core rule, revision, intent translation, and authorized dispatch tests. Core/UserIO/GUI CI passed **39/39** on candidate `1d8ffce7e4fc496e573da8f7152d6aeaf16736f9` in [run 49072884672](https://github.com/TrentBest/GitHackforFun/actions/runs/49072884672); Renderer/Visualize integration passed **2/2** on the same candidate in [run 49072884643](https://github.com/TrentBest/GitHackforFun/actions/runs/49072884643). Coverage includes the correctly matched chord, no-op mismatch, and misflag-loss path.


## Pages deployment guard — 2026-12-12

Pushes to `development` build and validate the Pages artifact but do not publish it. The deploy job now runs only for an explicitly dispatched workflow, retaining the existing development-branch restriction and pinned CiAi adapter. The already-started pre-gate push run [49072502275](https://github.com/TrentBest/GitHackforFun/actions/runs/49072502275) completed a CiAi deployment of the chord-enabled client before this guard took effect. The follow-on gated build [49072505953](https://github.com/TrentBest/GitHackforFun/actions/runs/49072505953) passed validation and skipped deployment. Future publication requires explicit dispatch.

- The Blazor WebAssembly package references are pinned to patched .NET 10.0.16 after the Pages build identified the affected 10.0.0 dependency in [GHSA-rqwp-67g9-2w53](https://github.com/advisories/GHSA-rqwp-67g9-2w53); the 10.0.16 Pages build and validation passed.


## Browser chord authorization correction — 2026-12-13

A source review found that the browser-local authorizer still allowed only `RevealCell` and `ToggleFlag`, even though the UI and dispatcher exposed `ChordCell`. This caused the real Mine Keeper double-click chord gesture to be denied at the final browser authorization boundary despite passing the domain/adapter/dispatcher tests. The authorizer now permits `ChordCell` while retaining its `ReferenceEquals(session, ownedSession)` restriction; it does not broaden authority to other sessions or intents.

The Pages validation script now checks that the browser-local authorizer explicitly permits `RevealCell`, `ToggleFlag`, and `ChordCell`, and remains bound to its owned session. This is a source-contract regression check, not real-browser automation. Real-browser interaction tests remain a separate outstanding quality gate. The correction is being validated by the Core, Renderer/Visualize, and Pages workflows on the current `development` candidate; do not claim a new Pages deployment from this source change.


## Explicit flag-action controls — 2026-12-13

Mine Keeper now separates the input mode from the flag operation. Reveal mode remains the normal board-tap behavior. In Flag mode, the dedicated flag-action control defaults to **Place flag** and toggles to **Remove flag** when selected. Place refuses to overwrite an already flagged tile; Remove refuses to act on an unflagged tile. Right-click remains a fast context-menu toggle for desktop. Starting a new survey or resetting the current field restores Place flag as the selected flag action. The Pages source validator now guards the action selector and both state preconditions. This is a source-contract check; browser-level automation remains outstanding, and this change has not been deployed.


## Verification refresh — 2026-12-14

The current feature candidate `1f31508c0351d8ede4cbdabd5923912ba00e617e` passed:
- Core / GUI.Core / FSM_UserIO adapter and dispatcher: **39/39** in [run 49181913649](https://github.com/TrentBest/GitHackforFun/actions/runs/49181913649).
- Renderer / Visualize integration: **2/2** in [run 49181913655](https://github.com/TrentBest/GitHackforFun/actions/runs/49181913655).
- Pages WebAssembly publish, staging, structural/source validation, and artifact upload: **success** in [run 49181913917](https://github.com/TrentBest/GitHackforFun/actions/runs/49181913917). The deployment job was skipped because this was a push, not an explicitly authorized workflow dispatch.

The current `development` head `4554b3b2796f77149aa09e470b0cdd2337d5adf0` is the Sith Policy workflow's evidence-only commit. Sith Policy [run 49181913740](https://github.com/TrentBest/GitHackforFun/actions/runs/49181913740) correctly reports NON-COMPLIANT because GitHub still lists `FSM_AbstractionBuildout` alongside `development` and `master`. The workflow refreshed the evidence badge/JSON and pushed that evidence commit to `development`; it did not modify game code or publish Pages.

The current explicit Place flag / Remove flag UI is covered by the Pages source-contract validator, not by browser automation. A real-browser suite remains the next verification gate. No new Pages deployment, release, package publication, `master` mutation, secret change, or branch deletion was performed.


## Real-browser verification gate — 2026-12-16

- Added `tests/GitHackforFun.MineKeeper.BrowserTests`, a separate .NET 10 MSTest project using Microsoft.Playwright 1.56.0, and `.github/workflows/minekeeper-browser-tests.yml`.
- The first browser suite covers explicit Place/Remove flag behavior, rejection when the requested operation does not match the tile state, reset/new-survey restoration of Place flag, and native keyboard activation at a mobile viewport.
- The first Chromium workflow run is [49695056919](https://github.com/TrentBest/GitHackforFun/actions/runs/49695056919); it was pending at this documentation refresh. This is an authored browser gate, not yet verified browser behavior.
- Chord success/mismatch, win/loss, deployed Pages subpath navigation, and broader accessibility/responsive coverage remain future browser-test additions. The existing source validator is not a substitute for these tests.
- No new Pages deployment was performed. The current public client remains the older authorized deployment; the new source and tests are not live.

## 3D experience reference alignment — 2026-12-18

- Reviewed the SingularityBunnies `development` Pages exhibit as the owner's preferred concept-level 3D reference: [field station](https://github.com/TrentBest/SingularityBunnies/tree/development/site). Its full-viewport spatial world, first-person framing, contextual prompts, restrained telemetry, and deliberate entry sequence are useful experience lessons.
- Added the reference and its implementation constraints to [Experience Architecture](EXPERIENCE_ARCHITECTURE.md). This is a design/documentation alignment only; no Bunnies code or Three.js dependency was copied.
- Mine Keeper's dimensional transition, 3D board, orbit/pan/zoom camera, and camera-facing number labels remain planned. The authoritative game session and stable cell identity remain the source-of-truth requirement.
- No game source, package, `master`, branch inventory, or Pages deployment was changed by this reference-alignment step. Existing browser-test and CI evidence above remains as recorded; this documentation commit does not establish feature verification.


## Terminal-state presentation implementation — 2026-12-18

- The browser client now presents an explicit victory banner when Core reports GameStatus.Won, with a staggered safe-cell illumination flourish. The board remains fully revealed by Core; the animation changes presentation only.
- When Core reports GameStatus.Lost, the client presents a containment-breach banner, highlights the directly triggered mine (or an exposed mine after a chord), and applies a brief board-impact / mine-flash treatment.
- The presentation respects prefers-reduced-motion, retains an accessible live announcement, and does not depend on audio. Reset and new-survey actions clear the remembered detonation coordinate.
- Source changes: src/GitHackforFun.MineKeeper.Web/App.razor and wwwroot/app.css. The two commits are [6b76656](https://github.com/TrentBest/GitHackforFun/commit/6b76656d564265eff8d071f6ba379bb05e91f02f) and [dfbdc13](https://github.com/TrentBest/GitHackforFun/commit/dfbdc13ae01f89d35f0e258b8813452a2693e882).
- This is a first presentation pass, not the full cinematic detonation / debris / shockwave effect and not the 3D board. Automated win/loss browser coverage has not yet been added or run. No new Pages deployment has been performed.


## Mine Keeper cinematic premise — 2026-12-18

- Defined the narrative premise **The Last Safe Route** for the Mine Keeper cold open: the player is a survey specialist opening an evacuation corridor from a sealed settlement; the surviving network reports adjacent hazard counts because the original mine map was lost.
- The story teaches Minesweeper through its actual mechanics: unknown sectors, confirmed-clear zero readings, adjacent hazard counts, uncertain flag markers, and evidence-based chord actions.
- The 75–90 second cinematic, in-world dialogue, win/loss story beats, accessibility rules, and StoryBuilder ownership handoff are documented in [Product Vision](PRODUCT_VISION.md) and [StoryBuilder Experience Brief](STORYBUILDER_EXPERIENCE_BRIEF.md), and coordinated in [StoryBuilder issue #36](https://github.com/TrentBest/StoryBuilder/issues/36).
- This is a narrative/design specification, not a claim that the full cinematic has been implemented. The browser client remains local single-player. The first-pass Core-driven victory/loss presentation is present in source but has not yet been browser-verified or newly deployed. The richer cinematic scene, 3D unfolding, FPS traversal, and team Beacon Run remain planned.
- StoryBuilder owns script, pacing, and Pages composition; GitHackforFun owns game rules, authoritative state, and client integration. No deployment, package publication, release, branch deletion, or master change was performed.


## Mine Keeper incident briefing — 2026-12-19

The browser-local Map Room now opens with a four-beat, skippable/replayable in-world incident briefing in `src/GitHackforFun.MineKeeper.Web/App.razor`. It establishes the sealed settlement and fading beacon, explains the damaged survey network and eight-neighbor readings, distinguishes suspected hazard markers from disarmed charges, and gives the player the evacuation-corridor stakes before entering the live board.

- **Continue transmission** advances through the four authored beats; **Enter Map Room** closes the briefing on the final beat.
- **Skip briefing · enter survey** jumps directly to the live Map Room; the briefing can be replayed afterward.
- The playable board remains the existing Core-owned Minesweeper session. The briefing does not create a fake board, mutate game state, fabricate an outcome, or change authorization.
- The presentation uses semantic headings, ordinary buttons/links, responsive layout, and reduced-motion-aware animation. It has no audio dependency.
- This is an implemented client-side narrative cold-open, not a cinematic video, 3D scene, voice performance, or root Pages redesign. The static root Observatory remains a separate site experience.
- Source commits: [App.razor briefing](https://github.com/TrentBest/GitHackforFun/commit/724e4c063ebb7381bb8c7b0dd84d17ca604b8253) and [briefing styles](https://github.com/TrentBest/GitHackforFun/commit/d3efc47130b1d644c23a06621b63edfd9e28c868). CI and browser verification for these commits are not yet established.



## Hermit observation seam — 2026-12-19

- Added `GitHackforFun.UserIO.MinesweeperObservationProjector`, a versioned (`1.0.0`) read-only projection over the existing authoritative Core session.
- Hidden and flagged cells never disclose mine truth or adjacent counts. Revealed safe cells disclose their visible number; mines are disclosed only after Core has exposed them on loss. The DTO uses stable string names for game status and cell state, and carries session ID/revision so a future host can bind proposals to the observed state.
- Added four MSTest cases for hidden, flagged, revealed-safe, and terminal-loss information boundaries. Core/Renderer/Sith workflow runs were queued or pending at this update; no test pass is claimed yet.
- The next host integration must provide session ownership, participant authentication/authorization, expected-revision checks, action-ID deduplication, cancellation/reconciliation, and post-action observation. The browser-local Pages client remains local single-player; no remote API or Hermit gameplay is claimed.
- Coordination: [GitHackforFun #8](https://github.com/TrentBest/GitHackforFun/issues/8), [Hermit #19](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/19), and StoryBuilder's existing visitor-journey work in [#36](https://github.com/TrentBest/StoryBuilder/issues/36).


## Hermit proposal-to-dispatch bridge — 2026-12-19

- Added `MinesweeperParticipantActionProposal` and `MinesweeperParticipantActionDispatcher` in UserIO. The wire DTO matches Hermit's proposal envelope and nested `payload: { row, column }`.
- The adapter rejects unsupported contract versions, wrong session IDs, stale revisions, unsupported actions, and out-of-board coordinates. It requires both a host-supplied participant authorizer and the existing FSM_UserIO intent authorizer.
- Supported proposals map to the existing reveal, flag-toggle, and chord semantic intents. The action is applied only by the existing C# Core game through `MinesweeperIntentDispatcher`; the result carries a fresh redacted observation.
- The session mutation gate serializes the revision check, authorizer checks, semantic dispatch, and observation for callers using these dispatchers. Hosts must route all mutations through this boundary and durably deduplicate `actionId` before dispatch; the in-process adapter does not provide durable idempotency, transport, identity, persistence, or cancellation.
- Added deterministic tests for JSON round-trip, applied actions, stale revisions, wrong sessions, participant denial, intent-policy denial, unsupported actions, and terminal sessions. CI and Pages runs are pending; no pass/deployment claim is made until they complete.
- This is a usable in-process action bridge, not yet a connected Hermit runtime or visitor-facing “Hermit takes a turn” experience.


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
