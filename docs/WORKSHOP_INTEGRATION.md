# Workshop Integration Contract

## Purpose

GitHackforFun is a consumer of the Workshop's reusable capabilities, not a replacement implementation of them. Game rules remain owned by GitHackforFun.Core. Each neighboring repository retains its own technical domain and public contract.

This document records what is actually connected, what the current source contracts support, and what remains a planned integration. A repository link or architecture target is not evidence of a working runtime integration.

## Implemented consumer boundary: FSM_UserIO

The new GitHackforFun.UserIO project references the published package TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1 and consumes its actual SemanticIntent contract.

MinesweeperIntentAdapter translates the application's device-neutral actions RevealCell and ToggleFlag into application-owned semantic names. It pairs each intent with a validated CellAddress so the target cell remains structured domain data rather than being smuggled into a string or misused as a global protocol identity.

The adapter deliberately does not:
- subscribe to keyboard, pointer, touch, voice, or controller events;
- infer or authenticate the source of an intent;
- authorize the requested action;
- dispatch a command or mutate MinesweeperGame;
- claim that the published Alpha 1 package contains the additional development-only FSM_UserIO contracts.

The eventual host adapter will collect physical input, translate it to this request, apply host policy, and only then call the domain operation. This keeps capability, intent, authorization, and execution separate.

## Ownership and integration matrix

| Technology | Owns | GitHackforFun integration state |
|---|---|---|
| GitHackforFun.Core | Board rules, cell identity/state, session continuity | Implemented; 15 core rules/session tests |
| FSM_UserIO | Source-neutral semantic intent and interaction contracts | First consumer adapter implemented against published SemanticIntent Alpha 1; five adapter regression tests pass |
| FSM_API | FSM definitions, runtime interaction, state transitions | Target for session/flow orchestration; not yet connected to the new core session |
| FSM_Execution / FSM_COS | Runtime execution and composition | Host/composition targets; no GitHackforFun runtime assembly yet |
| GUI.Core / GUI adapters | Neutral semantic GUI tree and platform manifestations | Not yet referenced; use GUI.Core for menus, controls, and observatory panels rather than writing a parallel GUI model |
| Renderer | Observer-relative representation and computational-detail policy; renderer-neutral frame | Not yet referenced by GitHackforFun; its current source requires FSM_API, ProtocolAi, and MicroBundleDomain dependency contracts in repository-source mode |
| Visualize | Visualizer frames and backend-specific visual artifacts; direct SVG backend is CPU/static and not a presented surface | Not yet referenced by GitHackforFun; its existing Renderer adapter is a useful source-backed integration pattern |
| StoryBuilder | Narrative, continuity, visitor journey, Pages composition | Issue #36 remains the cross-repository handoff |
| AnyApp / WebApp / MyVR | Host lifecycle and platform-specific presentation/input | Intended hosts; no GitHackforFun host adapter is verified |
| CiAi | Governed CI and deployment workflow | Core test workflow is local to this repository; Pages integration not yet installed |

## Why the boundaries matter

- FSM_UserIO describes semantic intent; it does not grant permission or execute game actions.
- FSM_API should own reusable state-machine behavior, not duplicate board rules.
- GUI describes controls and semantic presentation; it should not become a second game model.
- Renderer chooses observer-appropriate representations and computational work; it is not a UI framework or GPU backend.
- Visualize manifests suitable scene/frame data; its static SVG backend is a CPU artifact path and explicitly does not claim presentation or GPU execution.
- StoryBuilder coordinates the story and visitor journey; it does not implement game rules or host adapters.
- Hosts own physical input, application policy, lifecycle, and actual presentation surfaces.

## Next integration sequence

1. Connect a real host input adapter to MinesweeperIntentAdapter and test policy-approved reveal/flag operations against the same session.
2. Add a GUI.Core projection for the 2D board controls, status, and technology-observatory panels. Keep GUI nodes as a view of domain snapshots; the host remains the command dispatcher.
3. Integrate FSM_API against a pinned, verified development-source revision and its own dependency contracts. The published 1.x package and the unpublished 2.0 development surface are not interchangeable.
4. Add a presentation adapter that consumes Renderer representation/frame output and Visualize scene/frame snapshots. Use the existing Visualize RendererAdapter as the contract reference; do not create a parallel renderer or general-purpose SVG backend in GitHackforFun.
5. Prove the complete 2D vertical slice before animating the 2D-to-3D transition. Keep interpolation, camera/pivot, reduced-motion, and input gating in the presentation/host layer.
6. Add AnyApp, WebApp, and MyVR adapters one at a time, with host-specific smoke tests.
7. Coordinate the evidence-backed story stations and Pages source with StoryBuilder; use CiAi's approved pinned deployment contract only after the experience is ready and a human explicitly dispatches it.

## Evidence rules

A green domain test does not prove a host integration. A CPU SVG artifact does not prove a presented surface or GPU renderer. A static Pages site does not prove a live game. Multiplayer, CTF, FPS traversal, dimensional animation, and host integration remain unverified until their corresponding behavior and tests exist.


## Verification — 2026-12-09

The first FSM_UserIO consumer slice is verified by [Core Tests run 48222412490](https://github.com/TrentBest/GitHackforFun/actions/runs/48222412490) on commit [6370854](https://github.com/TrentBest/GitHackforFun/commit/637085400ce1e3a73bee0634269b992f98b4a1eb): **20/20 tests passed**. This includes 15 game/session tests and five semantic-intent adapter tests. The build restored the published FSM_UserIO Alpha 1 package and compiled GitHackforFun.Core, GitHackforFun.UserIO, and the test project.

The separate Sith Policy run [48222412729](https://github.com/TrentBest/GitHackforFun/actions/runs/48222412729) remains failed because the repository has three branches rather than the required two. The extra FSM_AbstractionBuildout branch remains untouched for owner review.
