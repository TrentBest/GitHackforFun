# Mine Keeper: The Crane Operator — 3D Experience Brief

**Status:** proposed design, not an implementation claim.  
**Permanent playable route:** /GitHackforFun/minekeeper/ — preserve it.  
**Game authority:** GitHackforFun.Core + FSM_UserIO.  
**Narrative:** StoryBuilder. **Presentation:** Workshop Renderer / Visualize and host adapters.

## Creative premise

The player operates a specialist mine-clearance crew member from a protected survey gantry. The character is introduced as **the Mine Remover**. The sequence should feel tense and memorable without gore or cheap horror. A flag is only a suspicion marker; a sensor reveal is not a disarm.

## Opening cinematic

1. **The failed crossing.** A recovery squad advances toward the fractured extraction field. Route beacons flicker. A warning interrupts them; a distant dust plume and ground collapse force the squad to retreat behind the perimeter. No graphic injury. Radio: “Hold! The old survey is wrong. Nobody crosses.”
2. **The Mine Remover.** Gantry floodlights ignite. A crane winch carries the specialist into view, visibly secured in a safety harness with a compact scanner. The camera moves from cinematic wide shot into the operator's first-person position.
3. **First deployment.** The crane moves above a selected cell and lowers the scanner probe, stopping above unknown ground. Core's accepted reveal supplies the sensor reading. Boots touch down only after Core confirms the cell is safe. The spatial number maps to the exact same 2D cell identity.
4. **Player control.** The gantry controls and field remain visible. The player selects a cell; the crane moves the Mine Remover to its corresponding position. The cinematic yields to play. Skip/replay and return to the original 2D Map Room remain available.

## Semantic actions become physical presentation

| Game action | Diegetic action | Invariant |
|---|---|---|
| Reveal | Crane moves scanner over cell; probe descends and reads | Hidden state remains hidden until Core accepts reveal. |
| Toggle flag | Drop/retrieve a bright survey beacon from above | Flag is not a disarm and does not make ground safe. |
| Chord | Operator signals a coordinated scan of hidden neighbors | Core decides result; a false marker can still trigger a mine. |
| Confirmed safe cell | Brief harness lowering and test step | Boots touch only after authoritative safe reveal. |
| Unknown/flagged cell | Avatar remains suspended; scanner/marker tool operates above | Never walk onto unverified ground. |

Do not move the avatar for pointer hover. Only accepted player actions cause meaningful travel. Use short, damped motion, quick lowering, and a fast return so the avatar never blocks the board.

## Camera, controls and accessibility

- Primary view: first-person operator position on the gantry, with the Mine Remover visible in the working area below.
- External wide/medium shots only for authored opening and major milestones.
- Desktop: pointer cell selection and click actions; retain keyboard-accessible 2D controls.
- Touch: tap to select with explicit Reveal / Place marker / Remove marker controls.
- MyVR: controller ray maps to the same cell identity and semantic action; host owns device capture.
- Skip/replay, reduced motion, captions, keyboard navigation, high-contrast state, and no-audio comprehension are required.

## Architecture

This is a presentation of the existing session, not a second game. 2D and 3D must share session ID, cell identities, revision, revealed values, flags and terminal state. The 3D scene never generates hazards or decides outcomes.

Use Workshop Renderer / Visualize and existing host composition contracts. No Three.js or parallel production renderer. Keep the current static Pages / Blazor WebAssembly route intact. The immersive 3D tabletop is the intended primary presentation, with an in-experience GUI control for switching to quiet 2D and back. Do not make 3D an optional side route. Preserve the established /minekeeper/ entry point throughout development; do not redirect it to unfinished work. See [Player Continuity and Contextual Navigation](PLAYER_CONTINUITY_AND_CONTEXTUAL_NAVIGATION.md) for the current owner-directed requirements.

## Capsule Clinic sibling

A small **Capsule Clinic** link points to the separate Experience in TrentBest/TheSingularityWorkshop.Experiences. Do not copy its source. Its current browser sample is an ASP.NET Core local host, not a public GitHub Pages game; until public hosting exists, link to the canonical Experience overview/source, not a fictitious Play URL.

## Implementation gates

1. Smoke-test the existing Mine Keeper Pages URL before and after each deployment.
2. Build a presentation-only gantry/crane scene with placeholder geometry using Workshop rendering.
3. Bind selected cell to crane target and prove identity/revision mapping.
4. Route reveal/flag/chord through the existing semantic boundary; scene updates from resulting Core observation.
5. Add cinematic and accessibility controls with StoryBuilder approval.
6. Enable 3D only after host/runtime integration is verified. Preserve 2D as a permanent fallback.

## Non-claims

No crane, avatar rig, spatial interaction, WebApp RuntimeAssembly host, MyVR input integration, public Capsule Clinic service, or live Hermit gameplay is implemented by this brief.
