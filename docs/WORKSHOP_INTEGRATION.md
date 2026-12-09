# Workshop Integration Contract

## Purpose

GitHackforFun is a consumer of the Workshop's reusable capabilities, not a replacement implementation of them. Game rules remain owned by GitHackforFun.Core. Each neighboring repository retains its own technical domain and public contract.

This document records what is actually connected, what the current source contracts support, and what remains a planned integration. A repository link or architecture target is not evidence of a working runtime integration.

## Implemented consumer boundary: FSM_UserIO

The GitHackforFun.UserIO project references the published package TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1 and consumes its actual SemanticIntent contract.

MinesweeperIntentAdapter translates device-neutral actions and GUI.Core command IDs into application-owned semantic names. It pairs each intent with a validated CellAddress so the target cell remains structured domain data rather than being smuggled into a string or misused as a global protocol identity.

MinesweeperIntentDispatcher then validates the command and board bounds, asks the host-supplied IMinesweeperIntentAuthorizer, and only after approval applies Reveal or ToggleFlag to the same MinesweeperSession. Its immutable result reports Applied, Denied, Unsupported, or Rejected, the resulting game revision, and changed cells. There is no permissive default authorizer.

The adapter and dispatcher deliberately do not:
- subscribe to keyboard, pointer, touch, voice, or controller events;
- authenticate the caller or provide a default authorization policy;
- claim that the published Alpha 1 package contains the additional development-only FSM_UserIO contracts.

The host must supply physical input capture and a real authorization implementation. This keeps capability, intent, authorization, dispatch, and domain mutation separate.

## Implemented consumer boundary: GUI.Core

The GitHackforFun.GUI project references the actual GUI.Core source project from TheSingularityWorkshop.GUI. The reference is pinned in CI to development commit 00dd7ab242056d9837fc7a9658b11b3624091977; local sibling-source checkouts are supported through WorkshopSourceRoot.

MinesweeperGuiProjection builds an immutable GuiNode tree from the live MinesweeperSession:
- screen metadata includes the stable session ID and selected presentation;
- status nodes reflect game status, remaining safe cells, and flag count;
- board/cell nodes use stable row/column identities and expose only state that is currently revealed;
- Reveal and Flag controls declare the same semantic command IDs used by the FSM_UserIO adapter.

The projection does not render widgets, capture device events, dispatch commands, authorize actions, or mutate game state. Those are GUI adapter and host responsibilities. The board remains owned by GitHackforFun.Core; GUI.Core owns the neutral semantic UI tree.

## Implemented consumer boundary: Renderer → Visualize

MinesweeperGame now exposes a monotonic Revision. It starts at zero and advances once for each accepted flag toggle or reveal command; rejected/no-op actions do not advance it. This gives presentation consumers a reliable source revision without deriving one from a hash or inventing a timestamp.

GitHackforFun.Visualization builds one RenderDrawCommand per board cell and a RenderFrame carrying the session ID and exact game revision. It uses RendererComputationMachine with an FSM_API-backed RendererComputationContext to select Interactive representation for the current board view. The frame then passes through the existing TheSingularityWorkshop.Renderer.VisualizeAdapter RendererFrameAdapter.AdaptWithProvenance method. A matching VisualizerResourceCatalog supplies shared geometry and state-specific materials to Visualize's SvgVisualizerBackend.

This proves the frame-contract path and preserves session/revision provenance. The backend is explicitly static SVG/CPU: the result reports WasPresented=false and no GPU execution time. It is a useful Observatory artifact, not a live UI surface, GPU render, or proof of a browser/desktop/VR host. The current board view selects Interactive explicitly; observer-distance and adaptive-detail policy remain a follow-on integration.

## Ownership and integration matrix

| Technology | Owns | GitHackforFun integration state |
|---|---|---|
| GitHackforFun.Core | Board rules, cell identity/state, session continuity, mutation revision | Implemented; 16 game/session/revision tests |
| FSM_UserIO | Source-neutral semantic intent and interaction contracts | Adapter consumes published SemanticIntent Alpha 1; GUI command translation plus explicit host-authorized dispatcher; seven translation and six dispatch tests |
| GUI.Core / GUI adapters | Neutral semantic GUI tree and platform manifestations | GUI.Core source project consumed by GitHackforFun.GUI; three projection tests; no platform renderer/host surface yet |
| FSM_API | FSM definitions, runtime interaction, state transitions | Used through RendererComputationMachine for an FSM-backed Interactive representation; direct core-session orchestration remains unconnected |
| FSM_Execution / FSM_COS | Runtime execution and composition | Host/composition targets; no GitHackforFun runtime assembly yet |
| Renderer | Observer-relative representation and computational-detail policy; renderer-neutral frame | GitHackforFun.Visualization consumes RenderView, RenderDrawCommand, RenderFrame, and RendererComputationMachine; observer-distance policy is not yet integrated |
| Visualize | Visualizer frames and backend-specific visual artifacts; direct SVG backend is CPU/static and not a presented surface | Existing RendererFrameAdapter, VisualizerResourceCatalog, and SvgVisualizerBackend are consumed; two integration tests pass; no GPU/presented surface |
| StoryBuilder | Narrative, continuity, visitor journey, Pages composition | Issue #36 is the cross-repository handoff |
| AnyApp / WebApp / MyVR | Host lifecycle and platform-specific presentation/input | Intended hosts; no GitHackforFun host adapter is verified |
| CiAi | Governed CI and deployment workflow | Core/adapter test workflow is local to this repository; Pages integration not yet installed |

## Why the boundaries matter

- FSM_UserIO describes semantic intent; it does not grant permission. The application dispatcher invokes an explicit host-supplied authorizer before mutating game state.
- GUI describes controls and semantic presentation; it should not become a second game model.
- FSM_API should own reusable state-machine behavior, not duplicate board rules.
- Renderer chooses observer-appropriate representations and computational work; it is not a UI framework or GPU backend.
- Visualize manifests suitable scene/frame data; its static SVG backend is a CPU artifact path and explicitly does not claim presentation or GPU execution.
- StoryBuilder coordinates the story and visitor journey; it does not implement game rules or host adapters.
- Hosts own physical input, application policy, lifecycle, and actual presentation surfaces.

## Next integration sequence

1. Connect a real host input adapter and identity-aware authorizer to TranslateCommand/Dispatch; the current dispatcher has an interface but no host identity provider or physical input source.
2. Integrate FSM_API into the game/session lifecycle at meaningful boundaries; do not duplicate board rules or create an FSM per cell. The published 1.x package and unpublished 2.0 development source are not interchangeable.
3. Extend the Renderer integration from the explicit Interactive board view to observer-relative representation policy, near/distant/aggregate decisions, and 3D transforms where justified.
4. Replace the static SVG artifact path with a real platform presentation backend only through the owning host/renderer domains. Keep the SVG path as a deterministic CPU diagnostic.
5. Prove the complete 2D vertical slice with a real GUI host before animating the 2D-to-3D transition. Keep interpolation, camera/pivot, reduced-motion, and input gating in the presentation/host layer.
6. Add AnyApp, WebApp, and MyVR adapters one at a time, with host-specific smoke tests.
7. Coordinate the evidence-backed story stations and Pages source with StoryBuilder; use CiAi's approved pinned deployment contract only after the experience is ready and a human explicitly dispatches it.

## Evidence rules

A green domain test does not prove a host integration. A GUI tree is not a rendered interface. A CPU SVG artifact does not prove a presented surface or GPU renderer. A static Pages site does not prove a live game. Multiplayer, CTF, FPS traversal, dimensional animation, and host integration remain unverified until their corresponding behavior and tests exist.

## Verification

The FSM_UserIO and GUI.Core consumer slices are verified by [Core Tests run 48225785851](https://github.com/TrentBest/GitHackforFun/actions/runs/48225785851) on commit [dc6a24c](https://github.com/TrentBest/GitHackforFun/commit/dc6a24c9942c1b90ed082c3284ae8a7c066c33d2): **32/32 tests passed**. The run includes 16 game/session/revision tests, seven FSM_UserIO adapter/translation tests, six dispatcher/authorization tests, and three GUI.Core projection tests. GUI.Core is pinned to [development commit 00dd7ab](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/00dd7ab242056d9837fc7a9658b11b3624091977).

The Renderer/Visualize source integration is verified by [Renderer Visualize Integration run 48224893477](https://github.com/TrentBest/GitHackforFun/actions/runs/48224893477): **2/2 tests passed**. Exact source pins: Renderer 8f03ae72bd0deb313fa2609cff9ff17acb6db81f; Visualize 69a75030f6bef8b08aa670fa81489840e696793f; FSM_API deda57c20bf747ea7647a6f8a4e2ad0841729c1f; ProtocolAi fe471d2fd13f43a511cad41ddb7e4a7997670fe8; MicroBundleDomain 45a355251591ad2c679cbaa019e3ad5e322f7409.

The integration selects Interactive through RendererComputationMachine, preserves source ID/revision through RendererFrameAdapter, and creates a CPU SVG with SvgVisualizerBackend. The backend reports WasPresented=false and no GPU execution time; a real host renderer/presentation surface is still unconnected.


## CiAi Pages deployment boundary — 2026-12-09

GitHackforFun now owns a static Pages source under `site/` and a structural/status validator at `tools/validate_pages.py`. The page is a source-linked narrative and Observatory introduction, not a playable browser host and not a live telemetry dashboard.

The repository Pages workflow validates the site and uploads the exact `github-pages` artifact. It delegates the deployment job to CiAi's reusable workflow at immutable commit `bad4febf3eb45233f8d824842b339c5c6ed1a7b2`; that workflow invokes `actions/deploy-pages` at `d6db90164ac5ed86f2b6aed7e0febac5b3c0c03e`. The caller pins `actions/checkout` at `11d5960a326750d5838078e36cf38b85af677262` and `actions/upload-pages-artifact` at `5f327015a708106f6f1b7c9a633901af30fe80cb`. Only the reusable deployment job receives Pages write and OIDC permissions; the build job is read-only. Push publication is limited to the development branch and site-related changes, and manual dispatch rejects refs other than development.

This is direct reuse of CiAi's pinned Pages deployment adapter. CiAi's Pages publication-plan/workflow generator remains a pure declaration/generation layer; it does not itself execute GitHub deployment. The reusable workflow is the provider-side deployment boundary. The first deployment is verified by [GitHackforFun Pages run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755), which completed successfully for candidate SHA `88c03618fd4e8c5c2a26b4420ce635f18eaa328f`. The deployment job reported `https://trentbest.github.io/GitHackforFun/`. A green site build alone is not a deployment claim; the successful reusable deployment job is the evidence.

The Pages experience deliberately distinguishes the implemented command/observability path from the missing browser host: GUI.Core command declaration → FSM_UserIO semantic intent → host-supplied authorization → GitHackforFun dispatcher → same live Minesweeper session/revision → Renderer frame → Visualize CPU SVG artifact. Physical browser input, a live presentation surface, 2D-to-3D animation, FPS traversal, and multiplayer remain future integration work.


## Domain reset continuity — 2026-12-09

`MinesweeperGame.Reset()` restores the initial seeded mine layout and resets the game's mutable board state while retaining the same game instance. It reinitializes the first-reveal random stream so the safe-opening relocation is repeatable after reset. The explicit reset advances the monotonic revision once, allowing downstream GUI/Renderer projections to observe the reset as a new domain state. The regression is included in [Core Tests run 48251250761](https://github.com/TrentBest/GitHackforFun/actions/runs/48251250761), which passed 33/33; Renderer/Visualize integration passed 2/2 in [run 48251248810](https://github.com/TrentBest/GitHackforFun/actions/runs/48251248810), on the same candidate SHA.
