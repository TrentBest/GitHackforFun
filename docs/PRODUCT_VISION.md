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
