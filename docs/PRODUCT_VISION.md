# GitHackforFun — Product Vision

## One sentence

GitHackforFun is a reusable, multi-host interactive game and learning experience that turns Minesweeper into a gateway for understanding how The Singularity Workshop composes real software systems.

## The memorable moment

A player begins with a familiar 2D Minesweeper board. They learn its rules, see the game state change, and discover that the board is not a collection of UI buttons: it is a domain model being presented through a view.

Then they switch dimensions. The same board unfolds into a navigable 3D minefield. Cells lift, rotate, and settle into depth; the camera follows the transformation; hazards and revealed information remain the same. The player has not loaded a different game or copied the board into a second implementation. They have changed the presentation and interaction mode of the same world.

Then the purpose changes again. Two teams enter from opposite sides. The opposing team's capture flag is beyond the minefield. Players now have a reason to cross the terrain, coordinate, take risks, and use the information they learned in the puzzle phase. The board that was once an abstract puzzle is now a tactical landscape.

That is the showcase: **one model, many experiences, composed from reusable technology.**

## The story: The Hollow Signal

A remote mining settlement has gone silent beneath a fractured moon. Its survey network still emits a faint signal from the old extraction field. The mine's original safety map survives, but the terrain has shifted and two recovery crews disagree about which beacon should be brought online first.

The player first enters as a survey specialist. The 2D tactical map is the comprehensible way to understand the field: identify hazards, reveal routes, and learn how the system records knowledge. When the player chooses to descend, the map unfolds into the mine itself. Later, two recovery crews compete to retrieve the other side's beacon.

StoryBuilder owns narrative continuity and presentation. GitHackforFun owns game rules, world-state contracts, and game-specific mode composition. Fiction must never be presented as evidence of an unimplemented technical capability.

## Product promise

A participant should be able to:
1. Play a complete 2D Minesweeper session.
2. Inspect how an action changes actual game state.
3. Switch to a 3D presentation without losing the board, seed, revealed cells, flags, or progress.
4. Explore the same minefield as navigable terrain.
5. Understand how FSM_API and the Workshop compose lifecycle, behavior, input, rendering, hosting, and visualization.
6. Find the owning repository and source for each capability.
7. Reuse the patterns and contracts in their own application.
8. Eventually play team-based capture-the-flag over that same minefield.

No save system is required to prove this vision. The essential continuity is in-memory continuity of the same live session while changing its presentation and mode.

## Experience pillars

### One domain, multiple views
Minesweeper rules and board state are independent of 2D, 3D, FPS, desktop, browser, or VR presentation. Host-specific projects adapt input and output; they do not fork game rules.

### The transition teaches composition
The 2D-to-3D transformation interpolates the same cell identities from planar coordinates into spatial transforms, with an intentional pivot, depth layout, camera motion, easing, and reduced-motion alternative. Position and scale can use linear interpolation (lerp); orientation should use quaternion spherical interpolation (slerp) where appropriate. This is a presentation transition, not a mutation of board rules.

### Learning is grounded in implementation
A challenge that teaches finite-state machines must use actual state transitions. A visualization must read real runtime state. A diagram must link to the source that implements the shown responsibility.

### Reuse is the product
A player should follow a visible capability from the game into the Workshop repository that owns it, understand the contract, and reuse the composition pattern. GitHackforFun consumes the Workshop; it does not reimplement FSM_API, Renderer, GUI, UserIO, AnyApp, WebApp, MyVR, or StoryBuilder.

### Multiple hosts, one experience contract
- **AnyApp:** local-first desktop execution and local capability access.
- **WebApp:** browser-hosted experience and public Pages entry.
- **MyVR:** immersive presentation and spatial interaction.

These are target integrations, not claims that all three hosts are already wired. Shared domain and experience contracts remain host-neutral; each adapter must be verified against its host's current development source.

### Multiplayer is an earned capability
Capture-the-flag is a planned second major mode. Do not claim team play until transport, session membership, authoritative commands, synchronization, conflict handling, disconnect/reconnect, and recovery are implemented and tested.

## Architecture contract

- **Domain:** board configuration, seeded generation, cells, hazards, reveals, flags, terminal rules, team objectives, and match state.
- **FSM composition:** session lifecycle, mode changes, player intent, match phases, and coordination across bounded components. FSMs orchestrate meaningful behavior; ordinary values and collections remain ordinary data.
- **Input:** host-independent player intents mapped from keyboard, pointer, controller, or VR interaction.
- **Presentation:** 2D board, 3D terrain, and FPS world are projections of the same domain state.
- **Transition:** a presentation transform maps cell identity from 2D layout to 3D world layout; animation never creates a second board.
- **Hosts:** AnyApp, WebApp, and MyVR adapters provide lifecycle, input, rendering surface, and platform capabilities without owning game rules.
- **Observability:** expose state transitions and component boundaries so a player can inspect how the experience is composed.
- **Narrative:** StoryBuilder supplies fictional framing, onboarding, and continuity without owning game mechanics.

See [Experience Architecture](EXPERIENCE_ARCHITECTURE.md) for mode flow, ownership boundaries, and implementation plan.

## Product sequence

1. Truth and foundations — retire legacy host assumptions, preserve useful domain work, and document the multi-host target.
2. Playable 2D Minesweeper — complete and test domain rules and a clean 2D presentation.
3. FSM composition and observability — use verified FSM_API development contracts to orchestrate session/game lifecycle and expose real transitions.
4. 2D-to-3D reveal — transform the same board into spatial terrain with identity and state preserved.
5. FPS traversal and objectives — add movement, interaction, hazard feedback, and a solo traversal objective.
6. Team capture-the-flag — add team sessions, opposing flags, synchronized match state, and authority/recovery.
7. Host adapters — bring the same experience to AnyApp, WebApp, and MyVR through verified integration contracts.
8. StoryBuilder showcase — deliver cinematic narrative and technology tour once showcased behavior is real and verifiable.

## Non-goals and guardrails

- No requirement to preserve WPF or Unity dependencies. They may be retired when the replacement path is verified.
- No parallel game-rule implementations per host or mode.
- No unnecessary save/persistence system; preserve the live session through mode changes.
- No fake multiplayer, fake network state, fake FSM visualization, or simulated remote repository writes presented as real.
- No dependency on unreleased package APIs until the exact source contract is inspected and validated.
- No autonomous package publication, release, Pages deployment, or branch deletion.

## Definition of done

A feature is complete only when behavior is implemented, tests or reproducible verification exist, documentation describes actual behavior, and the showcase demonstrates that same behavior. Planned hosts and multiplayer must be clearly distinguished from verified integrations.
