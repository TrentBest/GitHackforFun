# StoryBuilder Handoff — GitHackforFun: The Hollow Signal

## Assignment

Compose a memorable, cinematic public experience for [GitHackforFun](https://github.com/TrentBest/GitHackforFun). This is not a generic repository landing page. It is a playable story and guided tour of how The Singularity Workshop composes reusable technology.

Source: https://github.com/TrentBest/GitHackforFun  
Working branch: development  
Product vision: [PRODUCT_VISION.md](PRODUCT_VISION.md)  
Experience architecture: [EXPERIENCE_ARCHITECTURE.md](EXPERIENCE_ARCHITECTURE.md)  
Implementation evidence: [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md)  
Workshop integration contract: [WORKSHOP_INTEGRATION.md](WORKSHOP_INTEGRATION.md)

## Narrative: The Hollow Signal

A remote mining settlement beneath a fractured moon has gone silent. A survey network still pulses from its sealed extraction field. Its safety map survives, but the terrain has shifted. Two recovery crews are sent to restore the beacons and recover the opposing team's signal core.

The visitor enters as a survey specialist:

1. **The Map Room — 2D Minesweeper.** Learn the familiar rules. Reveal safe cells, mark hazards, and watch actual domain state change. The board is the live source of truth, not a static illustration.
2. **The Unfolding — 2D to 3D.** Activate a dimensional shift. The same cell identities and game state unfold into a spatial mine. Camera and cell transforms move together. Lerp positions/scales; use quaternion slerp for orientations where appropriate; coordinate pivot, camera, easing, and reduced-motion behavior.
3. **The Mine — FPS traversal.** Walk the mine and experience how the same cells now have spatial presence.
4. **The Beacon Run — team capture-the-flag.** Two crews enter from opposite sides. The opposing beacon is across the hazardous field. Route knowledge, scouting, and teamwork now have a purpose.
5. **The Workshop Observatory — technology tour.** Inspect how FSM_API, runtime composition, input, rendering, hosting, and visualization participate. Each capability links to its owning repository and a reuse-oriented explanation.

Capture-the-flag is a planned milestone until real networking, synchronization, authority, and recovery are verified. Do not stage fake players or claim multiplayer is live before it.

## The reveal must be technically honest

The 2D-to-3D effect is a presentation transition over one persistent in-memory session:
- Cell IDs and domain state remain stable.
- Planar positions map to 3D world transforms.
- Position and scale interpolation may use lerp; orientation interpolation should use quaternion slerp where appropriate.
- A designed pivot, depth arrangement, camera move, and easing curve make the board appear to unfold/rotate into the third dimension.
- Reduced-motion and instant-switch alternatives preserve accessibility.
- No second board is generated when changing views.

## Visitor journey and information architecture

- **Cold open:** distant mining settlement, intermittent beacon, concise invitation.
- **Map Room:** interactive 2D Minesweeper and clear controls.
- **Unfolding:** deliberate player-triggered dimensional transition.
- **Mine:** spatial traversal and mode controls.
- **Beacon Run:** future team objective, clearly labeled until implemented.
- **Observatory:** interactive architecture view showing real state flow and repository ownership.
- **Exit / Learn More:** source links, implementation status, and focused reuse paths.

Visitors can leave the story at any time and enter the technology tour directly.

## Technology ownership boundaries

- GitHackforFun owns Minesweeper rules, mine/world state, game modes, and game-specific composition.
- FSM_API owns FSM abstractions and APIs; use verified development-source contracts.
- FSM_Execution / FSM_COS own their respective runtime and composition responsibilities.
- FSM_UserIO owns source-neutral semantic intent and interaction contracts. GitHackforFun now has a narrow consumer adapter using the published Alpha 1 SemanticIntent contract; physical input capture, host policy, authorization, and dispatch remain outside that package.
- GUI owns the neutral semantic GUI model and its adapters; GitHackforFun should project game state into that model rather than inventing a parallel UI tree.
- Renderer owns observer-relative representation and rendering-computation policy; GitHackforFun must not build a parallel renderer.
- Visualize owns scene/frame visualization backends; its static SVG backend is a CPU artifact path, not a presented surface or GPU renderer.
- AnyApp owns local host/launcher integration.
- WebApp owns browser host integration.
- MyVR owns immersive host integration.
- CiAi owns the authorized autonomous development/build/deployment pipeline. Use its existing approved, pinned workflow contract; do not invent a workflow or bypass governance.
- StoryBuilder owns narrative, visitor journey, cross-experience continuity, and Pages composition—not game logic or host adapters.
- CreatorNetwork may provide authored audio/SFX where available; assets must not block core play.

Each station distinguishes implemented, verified, in-progress, and planned capabilities. Link technology explanations to owning repositories and, where practical, source files or tests.

## Pages and host strategy

The public Pages experience is the browser-facing introduction and WebApp-hosted entry point. AnyApp and MyVR should host the same experience contract through their own adapters. Shared narrative and content should be reusable; a Pages deployment does not prove AnyApp/MyVR integration.

CiAi should own governed Pages workflow. Before implementation, inspect the approved reusable workflow, required pins/variables, and repository configuration. Do not copy secrets or approval values into docs or commits. The first static Pages introduction was explicitly owner-authorized and deployed through CiAi in [run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755). This does not authorize package publication, releases, branch deletion, secret changes, or governance bypass.

## Deliverables

1. Cinematic outline and visitor journey for The Hollow Signal.
2. Story beats, characters/factions, location names, and in-world copy.
3. Pages information architecture and asset plan.
4. Technical ownership map for every station and host.
5. Content contract for implemented/verified/planned status labels.
6. Reduced-motion, keyboard, pointer, mobile, performance, and accessibility checklist.
7. Staged integration plan coordinated with GitHackforFun, CiAi, AnyApp, WebApp, MyVR, Renderer, Visualize, FSM_API, FSM_UserIO, GUI, and FSM_Execution/COS as applicable.

## Boundaries

No package publishing, release, branch deletion, secret changes, or unapproved workflow bypass. The first static Pages deployment was owner-authorized and completed through CiAi; later deployments must continue to follow the approved workflow. StoryBuilder coordinates story and Pages composition; domain and host implementation remain in their owning repositories.


## Verified Observatory path — 2026-12-09

The current implementation can demonstrate a real, bounded pipeline:

1. GitHackforFun.Core owns Minesweeper state and increments a monotonic game revision for accepted reveal/flag mutations.
2. GitHackforFun.GUI projects the live session into GUI.Core's immutable GuiNode tree. Reveal/Flag command IDs match the application-owned FSM_UserIO semantic names.
3. GitHackforFun.UserIO translates a device-neutral RevealCell or ToggleFlag action into SemanticIntent plus a validated CellAddress. Physical device capture is not connected. Authorization and dispatch are now implemented through a host-supplied IMinesweeperIntentAuthorizer and MinesweeperIntentDispatcher; the dispatcher validates the command and cell before mutating the same live session.
4. RendererComputationMachine uses FSM_API-backed state transitions to select Interactive representation for the board view.
5. GitHackforFun.Visualization creates a provenance-bearing RenderFrame and passes it through Visualize's existing RendererFrameAdapter to SvgVisualizerBackend.
6. Visualize emits a deterministic CPU-side SVG artifact. The backend explicitly reports WasPresented=false and no GPU execution time.

StoryBuilder may present this chain as an implemented technology demonstration, with a clear gap marker before physical host input/dispatch and after the SVG artifact where a real presentation backend should eventually appear. Do not depict this as a live game surface or GPU render. The Renderer/Visualize integration test run 48224893477 passed 2/2; the Core/GUI/UserIO run 48224893399 passed 24/24.


## Verified command-dispatch boundary — 2026-12-09

The GUI.Core projection declares Reveal and Flag command IDs. MinesweeperIntentAdapter.TranslateCommand maps those IDs to the published FSM_UserIO SemanticIntent contract plus a validated CellAddress. MinesweeperIntentDispatcher validates the command/board target, invokes the host-supplied IMinesweeperIntentAuthorizer, and applies the action to the same MinesweeperSession only after approval.

This proves the semantic-command-to-domain-dispatch boundary. It does not prove a physical keyboard/pointer/touch/voice/controller adapter or identity authentication; the host must supply those. The dispatcher has no permissive default policy. The expanded Core Tests run 48226726197 passed 32/32 tests after the first-reveal adjacency regression was added to the existing test method.


## Static Pages candidate — 2026-12-09

A first source-backed Pages composition now exists at `site/index.html`. It opens on the fractured moon and repeating extraction beacon, introduces the Map Room, then moves into an Observatory that traces the verified command/visualization chain. The visual survey grid is explicitly illustrative and not playable. The trace button only highlights the architecture sequence; it does not claim live telemetry or dispatch a game action.

The Observatory sequence is grounded in current implementation:
GUI.Core Reveal/Flag command ID → FSM_UserIO SemanticIntent + CellAddress → host-supplied IMinesweeperIntentAuthorizer → MinesweeperIntentDispatcher → same MinesweeperSession mutation and revision → RendererComputationMachine / RenderFrame → Visualize CPU SVG artifact. The SVG is not a presented GPU/window/browser/headset frame.

The site includes keyboard skip navigation, semantic landmarks, responsive layout, focus styles, and reduced-motion behavior. It links directly to owning repositories and source projects. It explicitly labels the playable browser board, dimensional unfolding, first-person traversal, and Beacon Run as future milestones.

StoryBuilder retains ownership of narrative and Pages composition. Please review the static candidate against issue #36's intended visitor journey and cross-experience continuity; this commit does not claim StoryBuilder approval or a completed WebApp host. CiAi's reusable Pages deployer is pinned at `bad4febf3eb45233f8d824842b339c5c6ed1a7b2`. The first Pages deployment completed successfully in [run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755); the live URL is https://trentbest.github.io/GitHackforFun/. This is a static narrative and Observatory introduction, not a playable WebApp host.


## Current domain update — deterministic reset — 2026-12-09

GitHackforFun.Core now exposes `MinesweeperGame.Reset()`. It restores the original seeded mine layout, clears all cell states and counters, resets the first-reveal random stream, and returns the game to `InProgress` without replacing the game object. The monotonic game revision advances once for the explicit reset. The regression test verifies restored layout, cleared progress, mine-count preservation, and repeatable safe opening. Core/GUI/UserIO CI passed 33/33 in [run 48251250761](https://github.com/TrentBest/GitHackforFun/actions/runs/48251250761); Renderer/Visualize integration passed 2/2 in [run 48251248810](https://github.com/TrentBest/GitHackforFun/actions/runs/48251248810), both on commit `25660b7506d8b0f0276054b52910e72eacdf9996`.



## WebApp host boundary review — 2026-12-09

The current `TrentBest/TheSingularityWorkshop.WebApp` development README describes a real .NET 10 ASP.NET Core Razor Components host with HTTP integration coverage, but its local Moniker/landing simulation is transitional and still uses page/actor FSMs with a private heartbeat. The typed FSM_COS `RuntimeAssembly` handoff to a canonical execution owner is not yet established. GitHackforFun has no WebApp adapter. StoryBuilder should therefore present the deployed GitHub Pages site as a static introduction/Observatory only, not as the WebApp host or a playable browser game. Do not invent a second execution loop to make the story appear complete.


## Browser Map Room implementation update — 2026-12-10

The Map Room now has a playable browser-local single-player client in `src/GitHackforFun.MineKeeper.Web`, built with .NET 10 Blazor WebAssembly and the existing GitHackforFun.Core / GitHackforFun.UserIO projects. Pages publishes the app to `/minekeeper/`; the root cinematic entry and Observatory remain the narrative shell.

The player can select Recruit, Surveyor, or Commander, reveal cells, flag by context menu or explicit Flag mode, and choose an explicit Place flag / Remove flag action (Place flag is the default flag action). Remove flag clears only marked cells; right-click remains a quick toggle. Players can inspect live counters/status, reset the original seeded board without replacing the session, or start a new local survey. Every board action uses the existing semantic-intent adapter and dispatcher. The browser-local authorizer is bound to the one in-memory session; it is not an authentication policy for a remote host.

**Composition request:** keep the cold-open Hollow Signal, but make the Map Room call-to-action launch the actual playable app. The game itself is a focused survey console; the Observatory should explain the verified Core → UserIO intent/dispatch boundary and label the browser-local authorization limitation. Keep the dimensional unfolding, first-person mine traversal, and Beacon Run as future story beats with visible planned labels. Do not claim the static WebAssembly app is the canonical WebApp/FSM_COS RuntimeAssembly experience. StoryBuilder owns story and Pages composition; GitHackforFun owns the game and client implementation.

The Blazor WebAssembly client is now live at https://trentbest.github.io/GitHackforFun/minekeeper/ following successful build, artifact validation, and pinned CiAi deployment in [run 48484216493](https://github.com/TrentBest/GitHackforFun/actions/runs/48484216493). Core/GUI/UserIO CI passed 33/33 and Renderer/Visualize integration passed 2/2 on the same candidate. Keep the playable Map Room linked from the cinematic cold open; dimensional unfolding, FPS traversal, and Beacon Run remain planned.


## Browser-local Map Room input and verification — 2026-12-12

The deployed Mine Keeper client now supports browser-native keyboard use through ordinary focusable buttons: Tab moves among available cells and Enter/Space activates the focused cell. Pointer reveal, right-click flagging, and explicit Flag Mode for touch are also implemented. This is not a host-level FSM_UserIO physical-device adapter, and it does not imply arrow-key movement, voice, or controller support. The live client remains browser-local single-player WebAssembly.

A real-browser automation suite is still missing. The next quality gate should exercise reveal, flag, reset, win/loss, keyboard activation, responsive layouts, and `/GitHackforFun/minekeeper/` subpath navigation before any new Pages publication. Keep this distinction visible in the Map Room's control legend and Observatory: browser-native input is implemented; repeatable browser automation is not yet verified.

## Verification refresh — 2026-12-12

The latest source/documentation candidate `e2d908a7e563c7fe5b2c7781ed363cb6527b0115` passed the Core / GUI.Core / FSM_UserIO adapter and dispatcher workflow [48946229452](https://github.com/TrentBest/GitHackforFun/actions/runs/48946229452) and the Renderer / Visualize integration workflow [48946229478](https://github.com/TrentBest/GitHackforFun/actions/runs/48946229478). The later `development` head includes documentation refreshes and the automated Sith Policy evidence commit; no game-code changes were made after that tested candidate in this documentation pass.

The current Sith Policy run [48946229453](https://github.com/TrentBest/GitHackforFun/actions/runs/48946229453) remains red because `FSM_AbstractionBuildout` is still an additional branch. It is an ancestor of `development` (development is 184 commits ahead; the extra branch has no unique commits). The branch has intentionally not been deleted; branch cleanup remains an owner action.

No new Pages deployment was performed. The existing live Map Room and Hollow Signal entry remain the public review targets above. Please carry forward the native Tab/Enter/Space support in the control legend, and do not imply arrow-key navigation or automated browser verification until those are implemented and tested.


## Map Room interaction refresh — 2026-12-12

Mine Keeper now exposes classic numbered-cell chord through a double-click on a revealed number. The gesture is accepted only when the number of adjacent hazard marks matches the displayed count; a misplaced mark can still reveal a mine. Present this as a real playable rule only after the current Core/UserIO CI candidate passes. Include the gesture in the Map Room control legend, alongside click-to-reveal, right-click-to-flag, and touch Flag Mode. Do not imply arrow-key navigation, voice/controller capture, multiplayer, or the 2D-to-3D transition is implemented.


## Verification and publication refresh — 2026-12-12

- The Map Room supports double-click chord on revealed numbered cells. The chord gesture is represented in the Core domain, FSM_UserIO semantic intent, authorization-gated dispatcher, browser client, and conditional neutral GUI projection. Current Core/GUI/UserIO CI passed 39/39 in [run 49072884672](https://github.com/TrentBest/GitHackforFun/actions/runs/49072884672); Renderer/Visualize integration passed 2/2 in [run 49072884643](https://github.com/TrentBest/GitHackforFun/actions/runs/49072884643). Coverage includes correct chording, mismatched flag-count no-op, and the loss caused by a misplaced flag.
- The chord-enabled Pages client was deployed in [run 49072502275](https://github.com/TrentBest/GitHackforFun/actions/runs/49072502275), an already-started push run from before the manual-dispatch publication gate. The subsequent gated Pages build [run 49072505953](https://github.com/TrentBest/GitHackforFun/actions/runs/49072505953) validated successfully and skipped deployment. Future Pages publication requires explicit workflow dispatch through CiAi.
- The browser project now uses patched .NET 10.0.16 package references after CI surfaced the advisory affecting 10.0.0–10.0.15.
- Browser-level automated interaction tests are still missing. No arrow-key board navigation, 2D-to-3D transition, FPS traversal, host-level physical input, or multiplayer is implied.


## Explicit Map Room flag actions — 2026-12-13

The Map Room now distinguishes **input mode** from **flag operation**. Reveal mode remains the default board-tap behavior. When Flag mode is armed, the flag-action selector defaults to **Place flag** and switches to **Remove flag** on activation; each operation is guarded so it cannot silently perform the opposite action. Right-click remains a direct flag/unflag shortcut. Please update the visitor control legend to describe Reveal / Flag mode, the Place flag ↔ Remove flag selector, right-click toggle, and double-click chord. This is implemented in the browser client source and guarded by Pages validation, but the latest change is not yet browser-automated or deployed.


## Flag-action interaction contract — 2026-12-14

The current Map Room exposes two independent choices: **Reveal / Flag mode** determines what a board tap requests, while **Place flag / Remove flag** determines the operation when Flag mode is active. Place flag is the default; Remove flag is a distinct, guarded operation that only clears an existing marker. Right-click remains a desktop toggle shortcut. New survey and reset return the selector to Place flag. Please reflect this distinction in the Map Room control legend rather than describing the selector as a generic flag toggle.

The feature candidate passed Core/GUI/UserIO **39/39** ([run 49181913649](https://github.com/TrentBest/GitHackforFun/actions/runs/49181913649)), Renderer/Visualize **2/2** ([run 49181913655](https://github.com/TrentBest/GitHackforFun/actions/runs/49181913655)), and Pages build/validation ([run 49181913917](https://github.com/TrentBest/GitHackforFun/actions/runs/49181913917)). The Pages deployment job was skipped; no new publication is implied. The browser interaction itself is still not covered by real-browser automation, so label that verification honestly.


## Real-browser verification gate — 2026-12-16

GitHackforFun has added a dedicated Playwright + Chromium workflow and browser-test project. The initial suite exercises the real Blazor client for the two-stage flag interaction (Reveal/Flag mode, then Place/Remove operation), opposite-state rejection, reset/new-survey default restoration, and native keyboard activation at a mobile viewport.

The first browser run is [49695056919](https://github.com/TrentBest/GitHackforFun/actions/runs/49695056919); it was pending when this handoff was refreshed. Do not present these browser interactions as newly verified until the workflow succeeds. Chord outcome coverage, win/loss automation, deployed Pages subpath navigation, and expanded accessibility checks remain open.

The Pages client has not been redeployed with the latest source. StoryBuilder owns the visitor journey and Map Room composition; GitHackforFun owns the rules, browser client, and browser-test implementation.


## Terminal-state storytelling — 2026-12-18

The current browser client now has a first-pass terminal presentation: victory receives a completion banner and staggered illumination of the safe cells already revealed by Core; loss receives a containment-breach banner, a highlighted detonated mine, and a brief board-impact effect. Reduced-motion settings suppress the motion while preserving the status announcement and final board. This is implemented in source but has not yet received dedicated browser win/loss automation or a new Pages deployment. Treat it as a first visual pass, not the final cinematic detonation. The 3D board remains planned.


## Cinematic premise — why the field must be swept

The player is not solving an arbitrary puzzle. They are the last available survey specialist assigned to open an evacuation corridor from a sealed extraction settlement beneath a fractured moon. A collapse has severed the surface route. The settlement's emergency beacon is fading, and the only surviving route crosses an abandoned, unstable minefield.

The original visual map is gone. The survey grid is all that remains: a damaged sensor network that can probe one sector at a time and report how many armed charges lie in the eight neighboring sectors. A blank sector is unknown, a revealed zero is confirmed clear ground, a number is a measured hazard count, and a flag is the surveyor's warning marker—not proof that the charge has been disarmed. The player must reason from incomplete evidence, avoid triggering a mine, and clear every safe sector needed to certify the route.

### Short cinematic: “The Last Safe Route” (target 75–90 seconds)

1. **Silence / the signal.** Fade up from black on the fractured moon. A distant settlement beacon pulses once, then falters. Dust drifts across an abandoned extraction field. Radio static resolves into the emergency operator: “Survey team, if you can hear me, the lower settlement is still sealed. We have one corridor left.”
2. **The assignment.** The camera arrives at a battered survey console. The operator explains that the old mine map was lost in the collapse. The network can no longer identify individual charges; it can only count hazards around each probe. “One reading. Eight surrounding sectors. That's all the ground will tell us.”
3. **Teach by doing.** The player is invited to probe a sector. The first safe reading illuminates neighboring sectors. A number appears with a subtle sensor pulse; a calm diegetic annotation explains that the number is the count of adjacent charges. An empty reading blooms outward to show confirmed clear ground. No long tutorial interrupts play.
4. **The warning.** A hazard marker is placed on a suspected sector. The operator says: “Mark what you believe. Don't mistake a marker for certainty.” If the player uses a numbered-cell chord, the system demonstrates that the surrounding count must match the markers; a wrong assumption can expose a live charge. This is a gameplay explanation, not a scripted fake failure.
5. **The stakes.** The beacon weakens. A short transmission from the settlement: “We can see your signal. Please tell us there's a way through.” The player now understands that every reveal is evidence and every flag is a hypothesis.
6. **Payoff.** On a real Core-confirmed win, the already-cleared board receives its completion illumination and the evacuation beacon steadies: “Corridor certified. Move the convoy.” On a real loss, the actual triggered mine is identified, the containment-breach treatment plays, and the operator falls silent before the post-loss board settles. Neither outcome is pre-scripted or fabricated by the cinematic.
7. **The larger reveal.** The survey grid holds on screen. The camera draws back; the map is framed as a model of the extraction field. StoryBuilder can then lead into the future dimensional-unfolding chapter: the very same board becoming the mine itself. That chapter remains visibly planned until the same-session 3D transition exists.

### In-world language and interaction copy

- Opening transmission: “Survey team, this is Relay Control. The lower settlement is sealed. The old route is gone. We need one safe corridor through the extraction field.”
- Console instruction: “Probe a sector. The reading reports armed charges in its eight neighboring sectors.”
- Number annotation: “Adjacent hazard count.”
- Flag annotation: “Suspected charge — marked, not disarmed.”
- Empty-cell annotation: “No adjacent charges detected. Clear ground confirmed.”
- Chord hint: “When the marks match the reading, clear the remaining neighboring sectors. A false mark can cost the route.”
- Win transmission: “All safe sectors verified. Corridor certified. Convoy, proceed.”
- Loss transmission: “Charge triggered. Survey terminated. Hold the corridor.”
- Transition tease: “This was never just a grid. It is the ground beneath your feet.”

### Cinematic production and implementation rules

- The cinematic should be a short, skippable, replayable cold open, with a direct “Enter the Map Room” path and a skip-to-game path. It must not block a returning player from starting a survey.
- Use the playable board as the tutorial surface. Explain one rule at the moment the player encounters it; avoid a wall of instructions.
- The first safe probe is already protected by the Core rule. Do not simulate a dangerous first click or invent a special cinematic-only board.
- Victory/loss cues must subscribe to actual Core terminal state. Current source has a first-pass victory banner/illumination and loss banner/detonated-mine impact treatment; these are implemented in source but not yet browser-verified or deployed. The richer radio/scene payoff is a design target, not an existing feature.
- Keep all fiction distinct from capability status. The playable browser client is local single-player; dimensional unfolding, FPS traversal, and team Beacon Run remain planned.
- Audio, voice acting, particles, and hero assets are optional enhancements. The story must remain understandable with captions and without sound. Respect reduced motion, keyboard access, mobile layout, and skip controls.
- StoryBuilder owns script, pacing, scene composition, and Pages continuity. GitHackforFun owns the game rules, state hooks, and client integration. The cinematic may never manufacture a win, loss, mine location, or live telemetry.


## Implemented Map Room cold-open — 2026-12-19

GitHackforFun has added a first playable narrative layer to the browser-local Map Room. On entry, a four-beat transmission introduces the settlement emergency, explains the eight-neighbor sensor model, makes clear that flags are hypotheses rather than disarmed charges, and connects safe-sector verification to the evacuation corridor.

The player may advance, skip directly to the live board, or replay the briefing. It is presentation-only: no synthetic board, no fake game outcomes, and no changes to Core state or intent authorization. This is a text-led cold-open with restrained CSS treatment—not yet the full cinematic scene, 3D unfolding, FPS traversal, or a root Pages replacement. Please review its pacing and narrative continuity against the broader Hollow Signal visitor journey in issue #36.

Source: [App.razor](https://github.com/TrentBest/GitHackforFun/commit/724e4c063ebb7381bb8c7b0dd84d17ca604b8253), [app.css](https://github.com/TrentBest/GitHackforFun/commit/d3efc47130b1d644c23a06621b63edfd9e28c868).

