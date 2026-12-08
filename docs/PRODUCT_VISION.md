# GitHackforFun — Product Vision

## One sentence

GitHackforFun is an interactive software playground where people learn, experiment, build, and collaborate by playing with real software systems.

## Why this project exists

The original repository explored 3D Minesweeper as a way to exercise FSM_API and a peer-to-peer game loop. The implementation never reached the behavior described by its early documentation. Rather than discard the experiment or preserve claims that are no longer true, this project will use it as the first small game inside a much larger, coherent learning-and-creation experience.

The Workshop now has a broader technology ecosystem: state-machine foundations, runtime composition, user interaction, GUI surfaces, rendering and visualization, local execution, narrative tooling, creator assets, and autonomous development workflows. GitHackforFun can make those capabilities understandable through direct experience.

## Product promise

A participant should be able to:

1. Enter a welcoming, explorable workshop.
2. Discover a challenge with a clear goal and an understandable reason to care.
3. Interact with a working example, not a static mockup.
4. See how their actions change the system.
5. Inspect the underlying concepts and implementation.
6. Extend the example safely.
7. Save, share, or replay the result.

The product should reward curiosity, experimentation, and understanding—not merely clicks, points, or speed.

## Experience pillars

### 1. Play is the interface

Use approachable challenges, visible feedback, and progressive discovery. The interface may feel like a game world, but the underlying behavior must be real and inspectable.

### 2. Learning is grounded in implementation

A challenge that teaches finite-state machines must use actual state transitions. A challenge that teaches version control must accurately represent Git concepts. Never imply that a simulated operation changed a real repository.

### 3. Small systems compose into larger ones

Build focused experiences with clear contracts. Reuse Workshop packages only where their verified responsibilities fit. GitHackforFun is a consumer and demonstrator of the stack, not a place to reimplement FSM_API, Renderer, GUI, or StoryBuilder.

### 4. Local-first, collaboration-ready

A useful first experience should work locally and should not require a hosted service. Design data and authority boundaries so collaboration can be added deliberately. Multiplayer is a capability to earn through tested synchronization and recovery, not a marketing label.

### 5. Narrative gives the experience purpose

Use StoryBuilder to make onboarding, challenges, characters, places, and progression coherent. Keep implementation facts separate from fictional framing. Narrative can explain a real capability; it must never disguise an unfinished one.

## First flagship: 3D Minesweeper

Minesweeper remains the first game because its rules are compact and its edge cases are rich enough to prove useful architecture:

- Deterministic board generation with a testable random seed.
- Explicit tile states and legal transitions.
- Neighbor counting and safe reveal behavior.
- Flood reveal for zero-adjacent-mine regions.
- Flagging and unflagging.
- Win and loss conditions.
- Restart and difficulty configuration.
- A presentation layer that reflects game state without owning game rules.

The first milestone should be a deterministic, tested rules engine. The WPF/Helix viewport should consume that model. FSM integration should orchestrate meaningful lifecycle and interaction behavior without forcing every data value into an FSM.

### Multiplayer comes later

The original README described round-robin peer authority, but the current source does not implement transport, replication, conflict handling, peer membership, or authority transfer. Do not restore those claims until there is a working protocol and tests for:

- Membership and disconnect/reconnect.
- Authoritative command validation.
- State versioning and synchronization.
- Duplicate and out-of-order messages.
- Host/authority loss and recovery.
- Deterministic replay or reconciliation.

## Product areas (staged, not all current)

1. **Workshop Hub** — discovery, onboarding, challenge selection, progress.
2. **Game Lab** — Minesweeper and future small, self-contained games.
3. **State Lab** — interactive FSM experiments and state-transition visualizations.
4. **Git Lab** — safe, clearly labeled exercises for commits, branches, diffs, reviews, and merge conflicts.
5. **Build Lab** — guided exercises that compose real Workshop capabilities.
6. **Co-op Lab** — collaborative challenges after synchronization and authority are proven.
7. **Showcase Gallery** — shareable experiences with source, evidence, and clear capability status.

## Non-goals and guardrails

- Not a replacement for GitHub.
- Not a generic AI chatbot with a game skin.
- Not a second implementation of the Workshop's core packages.
- Not a fake multiplayer demo.
- Not a browser-only dependency for the first local application.
- No autonomous publication, deployment, branch deletion, or package release.
- No dependency on unreleased package APIs until the source contract is inspected and validated.

## Delivery sequence

### Phase 0 — Truth and foundations
- Align documentation with the current source.
- Record the actual dependency and runtime state.
- Identify abandoned or incomplete prototype paths.
- Establish the branch and validation baseline.

### Phase 1 — First playable rules slice
- Extract or implement a deterministic Minesweeper domain model.
- Add unit tests for generation, adjacency, reveal, flagging, and terminal states.
- Keep UI and rendering out of the rules engine.

### Phase 2 — FSM and presentation integration
- Integrate against verified FSM_API development contracts.
- Model application/session lifecycle and player interaction.
- Render the board through the selected supported Workshop presentation path.
- Add an interactive diagnostic view of relevant state transitions.

### Phase 3 — Local experience
- Add difficulty selection, restart, progression, accessibility, and local save.
- Establish the local host and packaging strategy with AnyApp where appropriate.

### Phase 4 — Git learning challenges
- Build safe exercises around real Git concepts.
- Use disposable local repositories or explicitly isolated sandboxes.
- Make every simulated action visibly distinct from a real remote write.

### Phase 5 — Collaboration
- Specify protocol and authority model.
- Add synchronization and failure-recovery tests before marketing multiplayer.

### Phase 6 — Showcase and ecosystem expansion
- Coordinate a cinematic Pages experience with StoryBuilder.
- Use Renderer/Visualize for genuine interactive evidence.
- Add CreatorNetwork assets only where they improve the experience.
- Keep each package within its own domain.

## Definition of done

A feature is complete only when its behavior is implemented, tests or reproducible verification exist, documentation describes the actual behavior, and the showcase demonstrates that same behavior. Roadmap items and visual mockups must be labeled as such.
