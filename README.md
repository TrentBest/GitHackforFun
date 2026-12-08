<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# GitHackforFun

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/GitHackforFun/actions/workflows/sith-policy.yml)

**Make software development an adventure.**  
*Explore. Experiment. Build. Share.*

GitHackforFun began as an ambitious FSM-driven 3D Minesweeper experiment. The repository preserves that prototype, but the opportunity has grown: turn it into a playful, hands-on workshop where people learn software concepts by exploring and building real interactive experiences.

This is not intended to be another static tutorial or a thin GitHub dashboard. The long-term product is an interactive environment for learning, experimenting with, and sharing software—grounded in real implementations from **The Singularity Workshop**.

## The experience we're building

- **Explore** — enter an interactive workshop and discover projects, systems, and challenges.
- **Learn by doing** — solve small challenges that teach state machines, architecture, testing, collaboration, and version control.
- **Build** — create and extend experiences using reusable Workshop capabilities.
- **Play together** — evolve toward collaborative challenges and synchronized experiences, with authority and trust boundaries designed explicitly.
- **Share** — preserve projects, progress, and playable demonstrations so others can learn from them.

The first playable game remains **3D Minesweeper**. It is the initial proving ground for deterministic game rules, FSM composition, 3D presentation, and eventually collaborative play—not evidence that those features are already complete.

## Technology direction

GitHackforFun should reuse the Workshop rather than create parallel infrastructure. The intended responsibilities are:

| Capability | Workshop technology | Intended role |
|---|---|---|
| State and behavior | [FSM_API](https://github.com/TrentBest/FSM_API) | Deterministic game, interaction, and workflow state |
| Runtime hosting and composition | [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) and [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) | Host and compose runtime behavior at explicit boundaries |
| User interaction | [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO) and [GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI) | Input, interaction surfaces, and application experience |
| Visual presentation | [Renderer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer) and [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize) | Render and explain live system state |
| Local execution | [AnyApp](https://github.com/TrentBest/AnyApp) | Local-first desktop hosting and capability discovery |
| Identity and entitlements | [Profiles](https://github.com/TrentBest/TheSingularityWorkshop.Profiles) | Reuse the Workshop's profile and access model where appropriate |
| Narrative and experience design | [StoryBuilder](https://github.com/TrentBest/StoryBuilder) | Coherent worlds, onboarding, progression, and Pages storytelling |
| Audio and creator assets | [CreatorNetwork](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork) | Optional authored sound, music, and presentation assets |

These are architectural directions, not claims that every integration is present today. Package references and APIs must be verified against each dependency's active development source before migration. GitHackforFun must not invent substitute APIs or publish against unverified packages.

## Current implementation: honest status

The existing application is a WPF desktop project targeting .NET Framework 4.8.1. It references CommunityToolkit.Mvvm, HelixToolkit.Wpf.SharpDX, FSM_API 1.0.11, and FSM_Bridge.Helix 0.0.1.

The prototype contains early application, board, player, and tile FSM scaffolding, plus a Helix 3D viewport and grid-generation code. A new platform-neutral `GitHackforFun.Core` project now contains deterministic board generation, adjacency counts, flagging, reveal/flood reveal, and win/loss rules, with an MSTest project covering those behaviors. The WPF prototype remains incomplete:

- Several FSM callbacks still throw `NotImplementedException`.
- The board-generation flow is incomplete.
- The visible viewport is not yet a complete Minesweeper game.
- No working peer-to-peer transport, replicated game state, or round-robin authority handoff is implemented.
- The current package references are historical and have not yet been reconciled with the Workshop's current development-branch architecture.

See [Implementation Status](docs/IMPLEMENTATION_STATUS.md) for the evidence-based inventory and next engineering steps.

## Product and architecture documents

- [Product Vision](docs/PRODUCT_VISION.md) — the experience, audience, principles, and staged product direction.
- [Implementation Status](docs/IMPLEMENTATION_STATUS.md) — what exists, what is incomplete, and what must be verified.
- [StoryBuilder Experience Brief](docs/STORYBUILDER_EXPERIENCE_BRIEF.md) — the proposed cinematic GitHackforFun Pages experience and narrative handoff.

## Development approach

The repository follows the Workshop's Sith branch policy:

- `development` is the active integration and implementation branch.
- `master` represents the published state.
- Dependency work targets the dependency's active development source until its release and validation are complete.
- No package publication, deployment, or release is implied by this project direction.

The first engineering slice now exists as a standalone, testable domain core. Next: execute the test suite on a .NET-enabled Windows runner, connect the tested model to the WPF presentation, and reconcile the old FSM integration against current development-source contracts. Only after a complete single-player session is verified should we add persistence or multiplayer.

## The point

Make the hard parts of software approachable by making them tangible and fun. A player should be able to enter, experiment, understand what happened, and leave having learned something real.

**AI elbow grease and Jazz hands.**
