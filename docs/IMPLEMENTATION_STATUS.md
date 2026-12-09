# GitHackforFun — Implementation Status

> Historical snapshot originally reviewed on 2026-12-07; later evidence corrections below supersede earlier status statements. Current branch/policy inventory last checked on 2026-12-09.

## Repository baseline

- Repository: `TrentBest/GitHackforFun`
- Default branch: `master`
- Active implementation branch: `development`
- Existing additional branch: `FSM_AbstractionBuildout` (review before any manual cleanup; not deleted)
- Solution: `GitHackforFun.sln`
- Project: `FSM_WPF_MinesweeperFun/FSM_WPF_MinesweeperFun.csproj`
- Application type: WPF desktop executable
- Target framework: `net481`
- Nullable reference types: disabled
- Implicit usings: enabled
- Language version: latest

## Repository governance findings

The current branch inventory is `development`, `master`, and `FSM_AbstractionBuildout`. The Sith Policy workflow requires exactly `development` and `master`, so the extra branch makes the current policy result non-compliant.

The stale branch was compared against `development`: it is **97 commits behind and 0 commits ahead**, with its last commit dated 2025-09-23. No unique commits are present on that branch relative to current development. It is therefore a strong candidate for manual deletion. It has **not** been deleted; branch removal remains an owner action.

The policy workflow also contained a branch-boundary defect: when evaluating `development`, it attempted to push the checked-out development HEAD to `master` while refreshing the evidence badge. That push was rejected as non-fast-forward in the observed run. The workflow has now been corrected to write evidence back to the branch being evaluated (and to the default branch for delete-event reconciliation). This prevents a development commit from becoming an implicit master publication. The follow-up policy run is pending; the extra branch still needs manual review.

## Existing dependencies

| Dependency | Current project reference | Assessment |
|---|---|---|
| CommunityToolkit.Mvvm | 8.4.0 | Present in the project |
| HelixToolkit.Wpf.SharpDX | 2.27.3 | Present; viewport and geometry types are used |
| TheSingularityWorkshop.FSM_API | 1.0.11 | Historical NuGet reference; migration target requires source/API verification |
| TheSingularityWorkshop.FSM_Bridge.Helix | 0.0.1 | Historical NuGet reference; current source repository/package identity not yet verified |

Do not upgrade or replace these references by guessing package IDs or APIs. Inspect the current development source and dependency publication state first.

### FSM_API migration target confirmed

The current `FSM_API` repository's `development` branch documents the 2.0 development entry point as `FsmApi`, with the concise consumer surface:

```csharp
using FSM_API;

FsmApi.Create.CreateFiniteStateMachine();
FsmApi.Interact.Update("Update");
```

The legacy WPF code currently calls `FSM_API.Create` and `FSM_API.Interaction` directly. The 2.0 development surface renames the public entry point and exposes the concise interaction module as `Interact`. The development API is not the published 1.x package contract, and FSM_API's own README states that 2.0 is not published. GitHackforFun must integrate against the exact development source revision and tests rather than silently upgrading the NuGet reference or assuming compatibility. The development project currently targets `netstandard2.0` among its supported frameworks, which is compatible in principle with this application's `net481` target; the actual project-reference/build path still needs validation.

## Source evidence

| Area | Observed implementation | Status |
|---|---|---|
| WPF shell | `App.xaml`, `MainWindow.xaml`, code-behind | Present |
| 3D viewport | Helix `Viewport3DX`, lights, grid geometry binding | Partial |
| App lifecycle | Initialization, Running, Shutdown FSM definition | Partial |
| Board lifecycle | MineField definition and generation states | Partial / inconsistent identifiers |
| Player | Player FSM definition is an empty state placeholder | Incomplete |
| Tile | Unrevealed, Flagged, Revealed states are declared | Incomplete |
| Board interaction | BoardFSM methods throw `NotImplementedException` | Incomplete |
| Player interaction | PlayerFSM methods and transition conditions throw `NotImplementedException` | Incomplete |
| Tile behavior | TileFSM methods throw `NotImplementedException` | Incomplete |
| Cell state context | Minefield context classes exist | Needs behavior and ownership review |
| Domain rules core | `src/GitHackforFun.Core/Minesweeper/MinesweeperGame.cs` | Implemented; test execution pending |
| Multiplayer | No transport or replicated-state implementation found in the inspected source | Not implemented |
| Tests | `GitHackforFun.Core.Tests` MSTest project is registered in the solution | Present; execution pending |
| Pages experience | No Pages experience source found in the inspected tree | Not present in current solution |

## Corrected architectural facts

The old README described a four-state client model and round-robin peer authority. That is an aspiration from the prototype's design, not a capability of the current code. The inspected project does not contain a peer transport, message protocol, replication model, authority handoff, or multiplayer recovery implementation.

The old README also referred to an `FSM_Helix` package. The current project file instead references `TheSingularityWorkshop.FSM_Bridge.Helix` version `0.0.1`. The current source identity and compatibility of that package still need verification.

## Engineering risks to resolve

1. The application creates a MineField instance with a context type that must be checked against the FSM definition's actual name and state lifecycle.
2. The factory defines `MineFIeld` with a capitalization mismatch against the existence check for `MineField`.
3. The MineField transition predicates compare against empty state strings and are marked as unfinished.
4. The application update loop and Running state's update callback both call `FSM_API.Interaction.Update("Update")`; determine whether this creates duplicate updates.
5. The initialization completion check depends on processing-group counts; verify that the group is created and drained as intended.
6. The player and tile abstractions are incomplete and currently contain placeholder behavior.
7. The WPF view model and Helix geometry lifecycle need to be inspected as a separate rendering concern.
8. The new domain-rule tests have not yet been executed; the legacy WPF/FSM lifecycle still has no automated integration coverage.

These are review findings, not a complete diagnosis of runtime behavior.

## First implementation slice

A separate `netstandard2.0` core project and `net10.0` MSTest project have now been added to the solution.

Implemented in the core:
- Validated board configuration and deterministic seeded mine placement.
- Adjacent-mine counts.
- Immutable cell snapshots.
- Flag/unflag behavior and illegal-action rejection.
- Safe reveal and zero-cell flood reveal.
- Win/loss evaluation and mine exposure after loss.

Eleven test methods authored for deterministic generation, mine counts, adjacency, flagging, safe reveal, flood reveal, win/loss, flag-count consistency after loss, invalid configuration, and invalid coordinates. These tests have **not** yet been run. This environment has no .NET SDK installed, so no build or test success is claimed.

### Next slice — Align FSM ownership
- Inspect current FSM_API development contracts before changing integration.
- Define which FSM owns application/session lifecycle, board lifecycle, and player intent.
- Keep tile state as simple data unless independent lifecycle behavior is justified.
- Remove duplicate update ownership and document the single update boundary.
- Add lifecycle tests or reproducible integration checks.

### Slice C — Make the first game visible
- Bind the tested board model to the 3D presentation.
- Add selectable cells, clear visual states, camera controls, and feedback.
- Ensure the view reflects model state and does not calculate game rules.
- Demonstrate a complete single-player session before starting multiplayer.

### Slice D — Ecosystem integration
- Verify the correct current packages and source branches.
- Decide whether WPF remains the initial host or whether AnyApp becomes the launch boundary.
- Use FSM_UserIO / GUI for their actual input and UI responsibilities.
- Use Renderer / Visualize for the supported visualization responsibilities.
- Coordinate the public-facing narrative and Pages experience with StoryBuilder.
- Keep optional CreatorNetwork audio/assets separate from core game behavior.

## Verification log

- [x] Repository and branch inventory inspected.
- [x] Solution, project file, README, and principal FSM source inspected.
- [x] Documentation claims compared with implementation evidence.
- [ ] Local restore/build.
- [ ] Execute the new automated rules tests.
- [ ] WPF runtime smoke test.
- [x] Current FSM_API 2.0 development public entry-point and target-framework contract inspected.
- [ ] Integrate against an exact, validated FSM_API development source revision.
- [ ] Current Helix bridge identity/compatibility review.
- [ ] StoryBuilder Pages experience implementation.
- [ ] Pages deployment verification.

No build, test, deployment, or release success is claimed by this status document.


## Updated product direction — 2026-12-08

The product direction has changed materially. WPF/Helix is no longer the required host and may be retired once a replacement vertical slice is verified. Unity is not a required dependency. The intended experience is one live, host-neutral game session with multiple presentations and hosts:

- 2D Minesweeper survey.
- A dimensional transition that unfolds the same cells/session into 3D.
- FPS traversal of that same minefield.
- A later team capture-the-flag mode with opposing objectives across the field.
- A technology observatory that traces real input, FSM_API orchestration, domain changes, presentation, and host responsibilities to reusable source.

The story concept is **The Hollow Signal**: a remote mining settlement has gone silent; the player surveys its hazardous field, descends into the same map as a 3D mine, and later helps one of two recovery crews retrieve the opposing beacon. StoryBuilder issue [#36](https://github.com/TrentBest/StoryBuilder/issues/36) has been updated with this direction.

### Architecture decisions

- The domain session is the source of truth; changing mode or host must not generate a new board.
- Preserve session identity, cell IDs, seed, hazards, reveals, flags, and terminal state through the 2D-to-3D transition.
- Lerp is appropriate for position and scale; quaternion slerp is appropriate for orientation interpolation where needed. Renderer should own the visual treatment of the pivot, camera, depth, easing, and reduced-motion alternative.
- Capture-the-flag remains planned until multiplayer transport, authority, replication, conflict handling, reconnect, and recovery are implemented and tested.
- AnyApp, WebApp, and MyVR are intended hosts, not yet verified integrations.
- No persistence is required to demonstrate mode continuity; keep the current session in memory.

See [Experience Architecture](EXPERIENCE_ARCHITECTURE.md) for the detailed contracts and implementation sequence.

### CiAi / Pages inspection

The GitHackforFun development branch currently contains only the Sith Policy workflow; it does not yet contain a Pages workflow or Pages source. AnyApp's development Pages workflow provides a current example of the governed pattern: pinned checkout/action commits, a validation/build job, the pinned CiAi repository-contract workflow, and a separate deployment job gated behind an explicit workflow_dispatch input with default false. CiAi's own development branch provides the reusable Pages deployment workflow.

Do not copy AnyApp's site-specific validation markers or assume GitHackforFun already has a Pages integration. When the actual experience source is ready, adapt the approved pinned workflow contract, validate the output, and keep publication behind an explicit human dispatch. No deployment has been performed.

### Current evidence boundary

- The platform-neutral Minesweeper core, a presentation-independent MinesweeperSession, and fourteen MSTest methods are present; tests have not been executed.
- A complete 2D playable presentation is not yet verified.
- The dimensional transition, FPS traversal, capture-the-flag, and technology observatory are design targets.
- AnyApp, WebApp, and MyVR adapters are not yet verified.
- StoryBuilder coordination issue #36 is updated; no Pages implementation or deployment is claimed.


## Shared-session implementation slice — 2026-12-08

Added `MinesweeperSession` and `PresentationMode` to the platform-neutral core. A session owns one game instance and stable session ID; its presentation can be selected as Flat2D, Spatial3D, or FirstPerson without regenerating the board. The session deliberately does not perform animation or host-specific rendering. The host/presentation layer owns lerp/slerp, camera/pivot motion, easing, and input gating.

Added three session tests for initial presentation, preserving the same game/session and cell state across presentation changes, and rejecting undefined presentation values. The suite now contains **fourteen authored test methods** (eleven Minesweeper rules tests plus three session tests). Tests remain unexecuted; no build success is claimed.


### Host maturity details reviewed — 2026-12-08

- **AnyApp:** its development README describes the native desktop host and a static Host Deck showcase. The README tracks the RuntimeAssembly-to-FSM_Execution handoff as incomplete. The existing Pages workflow is a strong CiAi pattern reference, not a workflow already installed in GitHackforFun.
- **WebApp:** its development README defines the browser manifestation of AnyApp/FSM_COS. It explicitly identifies its current page FSM + 100 actor FSM private-heartbeat implementation as transitional rather than the target canonical composition path. Its static Pages portal is not proof of a fully hosted GitHackforFun experience.
- **MyVR:** its development README documents a portable core and Android/OpenXR frame/stereo-view milestone, but explicitly says scene rendering, live controller/hand input, canonical Experience resolution, and a full rendered VR Experience remain incomplete. Its browser Pages preview is not a headset session.

These findings reinforce the adapter-first plan. Do not claim any of the three hosts is already running GitHackforFun.


### Opening-move rule — 2026-12-08

The core game now guarantees a safe first accepted reveal by relocating the selected mine to a randomly chosen safe destination and recalculating adjacent counts. The configured mine total is preserved. Callers can opt out with `ensureFirstRevealSafe: false` for explicit no-protection scenarios and deterministic loss-path tests. The session factory exposes the same option. A regression test covers relocation, reveal, status, and mine-count preservation. The full suite now contains 15 authored test methods; execution remains pending a .NET 10 runner.


### Repeatable core verification — 2026-12-08

Added `.github/workflows/core-tests.yml` to restore, build, and execute the host-neutral `.NET 10` MSTest project on pushes and pull requests targeting `development`. The workflow uses immutable full-commit action pins for checkout and .NET setup, read-only repository permissions, and runs only the platform-neutral core test project (not the legacy WPF application). The workflow has been added but its first GitHub Actions result is pending; test execution is not yet claimed.


## Evidence correction — 2026-12-09

This section supersedes earlier statements in this historical snapshot that described test execution as pending. GitHub Actions [Core Tests run 48222412490](https://github.com/TrentBest/GitHackforFun/actions/runs/48222412490), on development commit [6370854](https://github.com/TrentBest/GitHackforFun/commit/637085400ce1e3a73bee0634269b992f98b4a1eb), restored, built, and passed **20/20 tests**:
- 12 Minesweeper game-rule tests.
- 3 Minesweeper session/presentation continuity tests.
- 5 FSM_UserIO semantic-intent adapter tests.

The new GitHackforFun.UserIO project consumes the published TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1 SemanticIntent contract. Its adapter maps RevealCell and ToggleFlag to application-owned semantic intent names and pairs each with a validated CellAddress. It does not capture physical input, authorize, dispatch, or mutate the game.

See [Workshop Integration Contract](WORKSHOP_INTEGRATION.md) for verified ownership boundaries and the next source-integration sequence. FSM_API orchestration, GUI.Core projection, Renderer/Visualize presentation, host adapters, playable 2D UI, 2D-to-3D animation, FPS traversal, CTF, and Pages remain unverified/planned.

The separate Sith Policy run [48222412729](https://github.com/TrentBest/GitHackforFun/actions/runs/48222412729) fails because the branch inventory remains `development`, `master`, and `FSM_AbstractionBuildout`. The latter is still 97 commits behind and 0 ahead according to the prior comparison. No branch was deleted, and `master` remains untouched.


## Evidence correction — GUI.Core integration — 2026-12-09

The current GUI projection is implemented in GitHackforFun.GUI and consumes the actual TheSingularityWorkshop.GUI/src/Core project at pinned development revision 00dd7ab242056d9837fc7a9658b11b3624091977. The workflow checks out that public source repository into _dependencies and builds against GUI.Core; local sibling-source checkouts are supported through WorkshopSourceRoot.

MinesweeperGuiProjection projects the live session ID, presentation mode, game status, remaining-safe-cell count, flag count, and stable row/column cell identities into an immutable GuiNode tree. It declares Reveal and Flag command IDs using the FSM_UserIO adapter's semantic names. It does not render widgets or execute commands.

GitHub Actions [Core Tests run 48223426880](https://github.com/TrentBest/GitHackforFun/actions/runs/48223426880), on development commit [67bfe6f](https://github.com/TrentBest/GitHackforFun/commit/67bfe6fb874a92316592e854ce4b9650a9de14ac), built GitHackforFun.Core, GitHackforFun.UserIO, GUI.Core, GitHackforFun.GUI, and the tests, then passed **23/23 tests**. The 23 tests comprise 12 game-rule, 3 session-continuity, 5 FSM_UserIO adapter, and 3 GUI projection tests.

FSM_API orchestration, Renderer/Visualize presentation, a real platform GUI renderer/host, physical input dispatch, playable 2D game UI, 2D-to-3D animation, FPS traversal, CTF, host adapters, and Pages remain unverified/planned. The GUI tree is a neutral model, not a rendered game.


## Evidence correction — Renderer / Visualize integration — 2026-12-09

MinesweeperGame now exposes a monotonic Revision. It begins at zero, increments once for each accepted flag toggle or reveal, and remains unchanged for rejected/no-op actions. This provides an exact source revision for projections and renderer frames.

GitHackforFun.Visualization consumes the current Renderer and Visualize source contracts. It uses RendererComputationMachine with an FSM_API-backed context to select Interactive representation for the board view, builds a RenderFrame with the Minesweeper session ID and game revision, adapts it through the existing RendererFrameAdapter.AdaptWithProvenance, registers matching logical geometry/material resources, and invokes Visualize's SvgVisualizerBackend.

GitHub Actions [Renderer Visualize Integration run 48224893477](https://github.com/TrentBest/GitHackforFun/actions/runs/48224893477) passed **2/2 tests**. It checked out immutable source revisions:
- Renderer: 8f03ae72bd0deb313fa2609cff9ff17acb6db81f
- Visualize: 69a75030f6bef8b08aa670fa81489840e696793f
- FSM_API: deda57c20bf747ea7647a6f8a4e2ad0841729c1f
- ProtocolAi: fe471d2fd13f43a511cad41ddb7e4a7997670fe8
- MicroBundleDomain: 45a355251591ad2c679cbaa019e3ad5e322f7409

The core/GUI/UserIO workflow [48224893399](https://github.com/TrentBest/GitHackforFun/actions/runs/48224893399) passed **24/24 tests**: 16 game/session/revision, five FSM_UserIO, and three GUI.Core projection tests.

This proves a source-pinned Renderer → Visualize CPU artifact path and an FSM_API-backed Renderer representation transition. It does not prove observer-distance policy integration, GPU rendering, a presented window/browser/headset surface, physical input dispatch, a complete playable 2D UI, 2D-to-3D animation, FPS traversal, CTF, host integration, or Pages deployment.


## Evidence correction — semantic intent dispatch — 2026-12-09

The FSM_UserIO path now extends beyond translating an action. MinesweeperIntentAdapter.TranslateCommand accepts the command IDs declared by GUI.Core and produces the matching SemanticIntent plus validated CellAddress. MinesweeperIntentDispatcher validates the command and board bounds, invokes the host-supplied IMinesweeperIntentAuthorizer, and only then applies the domain action to the same live MinesweeperSession. It returns an immutable dispatch result with status, changed cells, and game revision. No permissive default authorizer or physical input adapter is supplied.

GitHub Actions [Core Tests run 48225785851](https://github.com/TrentBest/GitHackforFun/actions/runs/48225785851), on commit [dc6a24c](https://github.com/TrentBest/GitHackforFun/commit/dc6a24c9942c1b90ed082c3284ae8a7c066c33d2), passed **32/32 tests**: 16 game/session/revision, seven intent translation, six dispatcher/authorization, and three GUI.Core projection tests.

The actual bounded command path is now: GUI.Core command ID → FSM_UserIO SemanticIntent + CellAddress → host-supplied authorizer → MinesweeperIntentDispatcher → MinesweeperGame mutation → revisioned GUI/Renderer projections. Physical keyboard/pointer/touch/voice/controller capture and identity authentication remain host-owned.


## Latest verification and regression follow-up — 2026-12-09

The latest completed Actions runs before the adjacency follow-up passed:
- [Core Tests run 48226113310](https://github.com/TrentBest/GitHackforFun/actions/runs/48226113310): 32/32 core, GUI, and UserIO tests passed.
- [Renderer Visualize Integration run 48226113231](https://github.com/TrentBest/GitHackforFun/actions/runs/48226113231): 2/2 integration tests passed.

A subsequent domain review found an invariant worth enforcing after safe-first-reveal mine relocation: every current mine cell must report zero adjacent-mine count, and every safe cell's count must match the relocated layout. `CalculateAdjacentCounts` now clears the count for mine cells before continuing, and the first-reveal regression test checks the full board after relocation. The existing first-reveal regression test was expanded rather than adding another test method, so the suite remains at 32 methods. The fix and strengthened test have now been verified by [Core Tests run 48226726197](https://github.com/TrentBest/GitHackforFun/actions/runs/48226726197), which passed 32/32. The pinned Renderer/Visualize integration also passed 2/2 in [run 48226726134](https://github.com/TrentBest/GitHackforFun/actions/runs/48226726134).

The latest Sith Policy run [48226113232](https://github.com/TrentBest/GitHackforFun/actions/runs/48226113232) still fails because the repository contains three branches: `development`, `master`, and `FSM_AbstractionBuildout`. The extra branch is 97 commits behind and 0 ahead. It has not been deleted; cleanup remains a manual owner action. No Pages workflow or deployment was introduced.


## Current Pages candidate and CI evidence — 2026-12-09

The repository is public. A first static Pages experience has been added under `site/index.html`. It is a cinematic, accessible introduction to The Hollow Signal and a source-linked Observatory tour; the survey grid is explicitly illustrative, the trace interaction highlights the documented pipeline, and the page does not claim to be a playable browser game or live telemetry surface.

The Pages content validator is `tools/validate_pages.py`. It checks the entry point, language and viewport metadata, unique IDs, valid in-page links, accessible names, and explicit implementation-status disclosures.

The Pages workflow is `.github/workflows/pages.yml`. It is scoped to the development branch, validates and uploads the exact `site/` artifact, and calls CiAi's reusable `deploy-pages.yml` workflow at immutable commit `bad4febf3eb45233f8d824842b339c5c6ed1a7b2`. The reusable workflow uses `actions/deploy-pages` at `d6db90164ac5ed86f2b6aed7e0febac5b3c0c03e`. The caller pins checkout at `11d5960a326750d5838078e36cf38b85af677262` and Pages artifact upload at `5f327015a708106f6f1b7c9a633901af30fe80cb`. Manual dispatch is restricted to development. The build job does not receive Pages write or OIDC permissions; only the reusable deployment job receives them.

This is a static public introduction, not a WebApp host adapter. It does not instantiate the .NET game core, capture browser input, render a live board, or prove GPU/window/headset presentation. The dimensional shift, FPS traversal, and Beacon Run remain planned.

The Renderer/Visualize integration workflow was hardened after a confirmed MSBuild reference-assembly file race. The serialized build passed on candidate `1b799652af62ceecf7b3f9e1b696abcfda8a1217`: [Core Tests run 48245122489](https://github.com/TrentBest/GitHackforFun/actions/runs/48245122489) passed 32/32, and [Renderer Visualize Integration run 48245122366](https://github.com/TrentBest/GitHackforFun/actions/runs/48245122366) passed 2/2. The Sith Policy run [48245122460](https://github.com/TrentBest/GitHackforFun/actions/runs/48245122460) remains failed because the third branch `FSM_AbstractionBuildout` is still present; it has not been deleted.

A root `AgentOnboarding.md` now records the repository-specific CiAi admission and implementation contract. Its presence is necessary but not sufficient for ADP eligibility; CiAi must still apply its allowlist, evidence, permissions, and approval policies.

Pages deployment is verified: [GitHackforFun Pages run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755) completed successfully for candidate SHA `88c03618fd4e8c5c2a26b4420ce635f18eaa328f`. The CiAi deployment job created the Pages deployment and reported `https://trentbest.github.io/GitHackforFun/`. The exact deployment workflow reference was `TrentBest/TheSingularityWorkshop.CiAi/.github/workflows/deploy-pages.yml@bad4febf3eb45233f8d824842b339c5c6ed1a7b2`.


The Core Tests run [48246852354](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852354) passed 32/32 on the same Pages candidate SHA, and the serialized Renderer/Visualize integration run [48246852412](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852412) passed 2/2. Both required implementation suites are green on the exact deployed Pages candidate SHA.

## Latest branch-governance snapshot — 2026-12-09

The repository still has three branches: `development`, `master`, and `FSM_AbstractionBuildout`. The comparison `FSM_AbstractionBuildout...development` reports development 139 commits ahead and 0 behind; the extra branch contains no commits unique to it. The Sith Policy workflow remains red until the owner manually removes the stale branch. No branch deletion was performed.
