# Agent Onboarding — GitHackforFun

## Repository role

GitHackforFun owns the Minesweeper game domain and its multi-presentation experience composition. The product direction is **The Hollow Signal**: a real Minesweeper survey map is intended to unfold into a traversable minefield, with a later team Beacon Run mode. The domain must remain host-neutral; no presentation or host may fork the game rules.

Read these source-of-truth documents before implementation:

- README.md
- docs/PRODUCT_VISION.md
- docs/EXPERIENCE_ARCHITECTURE.md
- docs/IMPLEMENTATION_STATUS.md
- docs/WORKSHOP_INTEGRATION.md
- docs/STORYBUILDER_EXPERIENCE_BRIEF.md

## Ownership boundaries

- **GitHackforFun.Core** owns Minesweeper rules, board/session identity, state, revisions, and game-specific behavior.
- **GitHackforFun.GUI** projects game state into the Workshop's neutral GUI.Core model. It does not render host widgets or dispatch actions.
- **GitHackforFun.UserIO** owns the game-specific FSM_UserIO intent adapter and authorized dispatcher. Physical device capture and identity authentication remain host responsibilities.
- **GitHackforFun.Visualization** composes Renderer and Visualize for provenance-bearing CPU-side artifacts. It must not implement a parallel renderer or claim that an SVG artifact was presented.
- **StoryBuilder** owns narrative, visitor journey, cross-experience continuity, and Pages composition. It does not implement game logic or host adapters.
- **CiAi** owns governed workflow/evidence and reusable Pages deployment infrastructure. Inspect its current contracts and exact pins before changing automation.
- Renderer, Visualize, FSM_API, FSM_UserIO, GUI, AnyApp, WebApp, MyVR, FSM_Execution/COS, and CreatorNetwork retain their own technical domains.

Do not introduce duplicate domain rules in JavaScript, a GUI layer, a host, or a visualization adapter. A presentation must be a projection of the same authoritative session.

## Branch and publication policy

- Work on development.
- master is the immutable published/package state.
- Do not create persistent feature branches.
- The required permanent branch inventory is exactly development and master.
- Never delete branches, merge, release, publish packages, change repository settings, change secrets, or deploy without explicit owner authorization for that exact action.
- A green CI result is evidence, not publication authorization.
- Preserve the legacy WPF prototype until a replacement host is proven; do not delete it merely because it is incomplete.

## Build and test

Core rules and application-adapter tests:

    dotnet test tests/GitHackforFun.Core.Tests/GitHackforFun.Core.Tests.csproj --configuration Release

Renderer/Visualize integration tests require the exact pinned source dependencies declared in .github/workflows/renderer-visualize-tests.yml under _dependencies/, or a WorkshopSourceRoot containing the expected sibling repositories:

- TheSingularityWorkshop.Renderer
- TheSingularityWorkshop.Visualize
- FSM_API
- TheSingularityWorkshop.ProtocolAi
- TheSingularityWorkshop.MicroBundleDomain

Run the integration suite with serialized MSBuild execution:

    dotnet test tests/GitHackforFun.Visualization.Tests/GitHackforFun.Visualization.Tests.csproj --configuration Release -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false

Pages source is site/. Run its structural and disclosure checks with:

    python3 tools/validate_pages.py

Do not claim a local or CI result unless the command/run actually completed successfully on the exact candidate SHA.

## Implementation and evidence rules

1. Inspect the current source and relevant tests before changing contracts.
2. Make the smallest coherent change that advances a real domain capability.
3. Add or strengthen regression tests for invariants and failure paths.
4. Update README and the relevant architecture/status documents in the same work slice.
5. Keep implemented, verified, in-progress, and planned features distinct.
6. Record exact dependency SHAs and exact workflow run URLs for cross-repository integration evidence.
7. Treat generated SVG as an artifact unless a real host reports successful presentation.
8. Do not claim browser gameplay, 2D-to-3D animation, FPS traversal, multiplayer, or AnyApp/WebApp/MyVR integration until each has working implementation and appropriate tests.
9. Keep public Pages read-only. Never expose secrets, private prompts, raw logs, or model reasoning.

## CiAi admission

This file is the repository-local onboarding prerequisite for CiAi ADP admission. It does not itself grant ADP eligibility, credentials, permissions, dispatch authority, or publication approval. CiAi must validate this file from the exact candidate commit and still apply its repository allowlist, workflow/evidence, permission, and human-approval policies.

## Completion report

Every work slice reports the exact repository, branch, and commit SHA; changed files; build/test commands and outcomes; authoritative CI run URLs correlated to that SHA; remaining gaps; and confirmation that no unauthorized merge, release, package publication, deployment, secret change, or destructive ref operation occurred.
