# GitHackforFun

[**Open the live Hollow Signal Pages experience ↗**](https://trentbest.github.io/GitHackforFun/)

[![Core Tests](https://github.com/TrentBest/GitHackforFun/actions/workflows/core-tests.yml/badge.svg?branch=development)](https://github.com/TrentBest/GitHackforFun/actions/workflows/core-tests.yml) [![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/GitHackforFun/actions/workflows/sith-policy.yml)

**One mine. One model. Many worlds.**  
*Survey. Unfold. Explore. Compete. Understand. Reuse.*

GitHackforFun is becoming a multi-host game and technology showcase built around one memorable idea: begin with familiar 2D Minesweeper, unfold that same board into a 3D minefield, then evolve the mine into a team capture-the-flag arena. The point is not just to play. It is to let future developers see how The Singularity Workshop composes reusable technology—and how they can reuse it.

## The story: The Hollow Signal

A remote mining settlement beneath a fractured moon has gone silent. A survey network still pulses from its sealed extraction field. The player enters as a survey specialist, learns the mine through a 2D safety map, and then watches that same map unfold into a place. In the later team mode, two recovery crews race across the hazardous field to restore the opposing beacon.

StoryBuilder coordinates the narrative and Pages experience. Fiction supplies purpose; it does not stand in for unimplemented behavior.

## The signature experience

1. **Survey in 2D.** Play Minesweeper with real board rules, reveal/flag actions, numbered-cell chord, and visible state.
2. **Unfold into 3D.** Transform the same cells and session into spatial terrain. Lerp positions/scales, slerp orientations where appropriate, and coordinate camera/pivot to make the board appear to rotate into the third dimension.
3. **Explore in first person.** Traverse the mine and interact with its spatial representation.
4. **Compete in teams.** Capture the opposing beacon across the minefield. Hazards create meaningful route choices; team play remains planned until networking and recovery are implemented.
5. **Inspect the technology.** Trace an action from input through FSM_API orchestration, domain behavior, presentation, host, and visualization. Follow links to the owning Workshop repositories and learn how to reuse each piece.

The essential continuity is one in-memory session. A dimensional shift must not generate a new board or lose cell identity, seed, hazards, reveals, or flags. No save system is required to demonstrate this.

## One experience, three host targets

| Host | Intended role | Status |
|---|---|---|
| [AnyApp](https://github.com/TrentBest/AnyApp) | Local-first desktop hosting | Target; integration not yet verified |
| WebApp / public Pages | Browser-local game and public showcase | A playable static Blazor WebAssembly client is built from GitHackforFun.Core and GitHackforFun.UserIO and published under `site/minekeeper/`; canonical WebApp / FSM_COS host integration remains unverified |
| MyVR | Immersive spatial presentation and interaction | Target; integration not yet verified |

The game/domain model remains host-neutral. Each host provides its own lifecycle, input, and rendering adapter; no host gets a forked Minesweeper engine. The Pages source now includes a playable browser-local Mine Keeper client at `/minekeeper/`. The client is a .NET 10 Blazor WebAssembly app that references the existing Core and UserIO projects; it uses the same Core rules, semantic intent adapter, dispatcher, and a narrowly scoped authorizer bound to that browser-local session. It supports browser-native Tab navigation and Enter/Space activation through ordinary focusable buttons, pointer reveal, right-click flag toggling, double-click chord on revealed numbered cells, and touch-friendly Flag Mode with an explicit Place flag / Remove flag selector (Place flag is the default flag action). This is not a host-level physical-device adapter; arrow-key board navigation, voice, and controller capture are not connected. Automated real-browser interaction tests remain a quality gate. The static client is single-player and has no server, multiplayer, canonical WebApp host, or FSM_COS RuntimeAssembly handoff. The cinematic entry and Observatory remain at the root. The first playable client deployment was [run 48484216493](https://github.com/TrentBest/GitHackforFun/actions/runs/48484216493); the chord-enabled client was later deployed through the pinned CiAi workflow in [run 49072502275](https://github.com/TrentBest/GitHackforFun/actions/runs/49072502275). The initial browser-client candidate passed Core/GUI/UserIO tests 33/33 and Renderer/Visualize integration 2/2; the chord-enabled candidate now passes 38/38 Core/GUI/UserIO tests in [run 49072677317](https://github.com/TrentBest/GitHackforFun/actions/runs/49072677317) and Renderer/Visualize integration 2/2 in [run 49072677207](https://github.com/TrentBest/GitHackforFun/actions/runs/49072677207). The earlier static-only deployment [run 48246852755](https://github.com/TrentBest/GitHackforFun/actions/runs/48246852755) is historical evidence only.

## Workshop technology boundaries

| Capability | Owning technology | GitHackforFun consumes it for |
|---|---|---|
| State and behavior | [FSM_API](https://github.com/TrentBest/FSM_API) | Meaningful session, mode, and interaction transitions |
| Runtime composition | [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution), [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) | Runtime hosting and composition at verified boundaries |
| Input and UI | [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO), [GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI) | Device-independent intent and user-facing surfaces |
| Rendering and visualization | [Renderer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer), [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize) | Spatial presentation and live explanation |
| Local host | [AnyApp](https://github.com/TrentBest/AnyApp) | Desktop launch and local capabilities |
| Browser / immersive hosts | WebApp and MyVR | Browser and VR host adapters |
| Narrative | [StoryBuilder](https://github.com/TrentBest/StoryBuilder) | The Hollow Signal, onboarding, progression, Pages composition |
| Governed automation | [CiAi](https://github.com/TrentBest/TheSingularityWorkshop.CiAi) | Approved CI and Pages workflow |
| Optional authored assets | [CreatorNetwork](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork) | Audio and creator assets where available |

These are ownership boundaries and intended integrations, not blanket claims that every dependency is already connected. Inspect each active development contract before integration; do not invent APIs or silently substitute published packages for unreleased development source.

## Current implementation truth

The repository contains:
- A legacy WPF/Helix 3D prototype targeting .NET Framework 4.8.1. It is not the required future host and may be retired once the replacement path is proven.
- A platform-neutral GitHackforFun.Core Minesweeper rules project with seeded generation, adjacency, flagging, reveal/flood reveal, a safe first accepted reveal that preserves mine count, win/loss behavior, and a MinesweeperSession that keeps one live game instance while switching between flat 2D, spatial 3D, and first-person presentation modes.
- A GitHackforFun.UserIO adapter and dispatcher that consume the published FSM_UserIO Alpha 1 SemanticIntent contract. GUI command IDs map to semantic requests plus validated cell addresses; a host-supplied authorizer must approve before the dispatcher applies a reveal/flag operation to the same live session. Physical device capture and identity authentication remain host-owned.
- A GitHackforFun.GUI projection that uses the pinned GUI.Core source contract to produce a neutral GuiNode tree for session metadata, board cells, status, and declarative Reveal/Flag commands. It does not render widgets or dispatch commands.
- A GitHackforFun.Visualization adapter that uses RendererComputationMachine (FSM_API-backed) to select the interactive representation, creates a provenance-bearing RenderFrame, and hands it to Visualize through the existing RendererFrameAdapter and SvgVisualizerBackend. The result is a CPU-side SVG artifact, not a GPU or presented frame.
- The game exposes a monotonic revision that advances for accepted reveal/flag mutations and explicit resets; GUI and Renderer projections carry the current revision.
- The Core/GUI/UserIO suite now contains **39 MSTest methods** and passed 39/39 on the chord-enabled candidate in [Core Tests run 49072884672](https://github.com/TrentBest/GitHackforFun/actions/runs/49072884672). Coverage includes seeded rules, reset, session continuity, revision tracking, semantic-intent translation, authorization/dispatch, GUI projection, and numbered-cell chord. The pinned Renderer/Visualize integration passed 2/2 in [run 49072884643](https://github.com/TrentBest/GitHackforFun/actions/runs/49072884643). Pages build and validation passed in [run 49072505953](https://github.com/TrentBest/GitHackforFun/actions/runs/49072505953); its deployment job was skipped as intended.
- Documentation describing the target experience, reusable technology ownership, integration boundaries, and evidence limits.

The legacy WPF FSM scaffolding is incomplete; several callbacks still throw NotImplementedException. No working multiplayer transport, replicated match state, or authority recovery exists. No AnyApp, WebApp, or MyVR integration is yet verified. The development branch now contains the static Pages source, the Blazor WebAssembly Mine Keeper client, a structural/accessibility/artifact/status validator, and a CiAi-backed deployment workflow. The Pages validator also fails closed on Three.js module imports, dependency declarations, and common hosted distributions; the Workshop-owned Renderer / Visualize path is the only approved production rendering direction. Browser-local single-player gameplay is implemented; canonical WebApp hosting, dimensional unfolding, FPS traversal, and multiplayer remain unverified or planned. See [Implementation Status](docs/IMPLEMENTATION_STATUS.md) and [Workshop Integration](docs/WORKSHOP_INTEGRATION.md) for the source-backed inventory.

## Mine Keeper 3D direction and stable links

The existing playable Mine Keeper URL remains **https://trentbest.github.io/GitHackforFun/minekeeper/**. It is not being renamed or redirected while the crane-operator 3D experience is developed. The proposed cinematic and interaction contract is documented in [Mine Keeper: The Crane Operator](docs/MINE_KEEPER_3D_EXPERIENCE.md) and tracked in [issue #10](https://github.com/TrentBest/GitHackforFun/issues/10). This is a design proposal, not a claim that the crane, avatar rig, or 3D host is implemented.

The Map Room and Observatory also link to the separate [Capsule Clinic Experience](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/experiences/CapsuleClinic). That link is intentionally to its canonical Experience overview: its current browser sample is a local ASP.NET Core host, not a public GitHub Pages game. No Capsule Clinic code is copied into this repository.

## Architecture and coordination

- [Product Vision](docs/PRODUCT_VISION.md)
- [Experience Architecture](docs/EXPERIENCE_ARCHITECTURE.md)
- [Implementation Status](docs/IMPLEMENTATION_STATUS.md)
- [Workshop Integration Contract](docs/WORKSHOP_INTEGRATION.md)
- [Renderer / Visualize integration workflow](https://github.com/TrentBest/GitHackforFun/actions/workflows/renderer-visualize-tests.yml)
- [StoryBuilder Experience Brief](docs/STORYBUILDER_EXPERIENCE_BRIEF.md)
- [StoryBuilder coordination issue #36](https://github.com/TrentBest/StoryBuilder/issues/36)

GitHackforFun owns game rules and game-specific composition. StoryBuilder owns story and Pages composition. Renderer, Visualize, GUI, FSM_UserIO, AnyApp, WebApp, MyVR, FSM_API, and CiAi retain their own domains.

## Development and governance

- Work on development; master remains the published reference.
- The repository now has exactly two branches: `development` and `master`. The legacy `FSM_AbstractionBuildout` branch is absent; its historical WPF/Helix work remains preserved in Git history. The latest Sith Policy run passed on December 21, 2026: [run 50710332125](https://github.com/TrentBest/GitHackforFun/actions/runs/50710332125).
- The chord-enabled Mine Keeper client was deployed through the pinned CiAi workflow in [run 49072502275](https://github.com/TrentBest/GitHackforFun/actions/runs/49072502275). As of 2026-12-19, the owner has authorized automatic Pages publication for validated pushes to `development`; the workflow packages the exact pushed candidate and deploys it through the pinned CiAi adapter. Manual dispatch remains restricted to `development`. NuGet publication and `master` mutation remain outside this authorization.
- Validate behavior before promoting a capability from planned to implemented/verified.

**AI elbow grease and Jazz hands.**


### Numbered-cell chord

Mine Keeper now supports the classic Minesweeper chord action. Double-click a revealed numbered cell after marking the matching number of adjacent hazards; the remaining hidden neighbors are revealed as one game action. A misplaced mark can still detonate a mine. The gesture crosses the same FSM_UserIO semantic-intent, local authorization, and dispatcher boundary as reveal and flag. Automated Core/GUI/UserIO coverage passed 39/39 on the current feature candidate; browser-level interaction automation remains a separate quality gate.


### Explicit flag actions

Mine Keeper keeps Reveal mode as the normal board-tap behavior. In Flag mode, the action selector starts at **Place flag** and switches to **Remove flag** when clicked. Each action only performs its named operation; a place request does not clear an existing flag, and a remove request does not place one. Right-click remains a fast desktop toggle. The source validator checks this UI contract; real-browser interaction tests remain a separate gate.
