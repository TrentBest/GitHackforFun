# Mine Keeper — Player Continuity, Presentation, and Experience Boundaries

**Status:** owner-directed architecture contract; implementation is staged and must be reported honestly.  
**Protected player entry:** https://trentbest.github.io/GitHackforFun/minekeeper/  
**Game owner:** GitHackforFun. **Narrative/composition:** StoryBuilder. **Holiday Sudoku owner:** TheSingularityWorkshop.Experiences. **Serialization primitive:** TheSingularityWorkshop.FSM_Serialization; Mine Keeper owns its domain snapshot schema and persistence lifecycle.

## 1. The familiar link is permanent

The existing `/minekeeper/` Pages path is the established player entry point. A family member already uses this exact link. Preserve it as the stable front door:

- Do not replace it, redirect it to another repository, or require players to learn a new URL.
- Keep a working Mine Keeper session available there throughout presentation upgrades.
- Add navigation and presentation controls inside the existing experience.
- The 2D/3D presentation switch must never change the public entry URL or create a second game session.

## 2. Immersive 3D is the primary presentation

The intended Mine Keeper experience is a true Workshop-native immersive 3D world-space tabletop. It is not an optional showcase preview. A player can use an in-experience GUI to switch between immersive 3D and a quiet, clean 2D presentation, and back again.

Both presentations are projections of one authoritative `MinesweeperSession` and expose the same semantic actions. Preserve session identity, cell identity, revision, board observations, flags, and terminal state. Core decides all game outcomes. No presentation may generate mines, infer hidden mine truth, or own a second rules implementation.

The 3D scene vocabulary includes a physical table/board, physical marker bins, selecting and placing markers, a crane and suspended Mine Remover/operator avatar, and scanner/probe interactions. A marker is a suspicion marker, never a disarm. The avatar's boots may touch down only after Core accepts a safe reveal. Use Workshop Renderer + Visualize and the owning host contracts; do not substitute a third-party renderer.

The existing `/minekeeper/visualize-preview/` is a one-shot frame integration proof only. It is not the immersive 3D experience, a live scene, a crane simulation, or proof of physical GPU performance.

## 3. Contextual information belongs in the world

The long-term Workshop information/advertising system should make useful information feel native to the environment rather than adding intrusive banner clutter.

Example: on a later camera composition, the player happens to see a billboard on the distant opposing side of the minefield. It might say:

> Celebrate your holidays with our Holiday Sudoku special.

The billboard is inspectable and interactive. A small Workshop information header may also be introduced as a restrained, accessible, non-blocking surface. It must not obscure gameplay or hijack focus.

A cadence such as changing the composition every ten plays is an aspiration, not a first-slice requirement. Frequency must not interrupt an active game. Contextual content should be clearly identified as Workshop information, optional to inspect, and respectful of player attention.

## 4. Crossing repository boundaries requires informed consent

Mine Keeper is a GitHackforFun experience. Holiday Sudoku is a separate Experience in [TheSingularityWorkshop.Experiences](https://github.com/TrentBest/TheSingularityWorkshop.Experiences). Its known published browser destination is the Experiences Pages Sudoku page: https://trentbest.github.io/TheSingularityWorkshop.Experiences/docs/site/sudoku/index.html. Verify that destination remains published before presenting it as playable.

Clicking an in-world billboard must not silently navigate away. First show a clear, accessible confirmation that names the destination and repository boundary, for example:

> Holiday Sudoku is a separate Experience hosted by The Singularity Workshop Experiences. Continue to its Pages site and leave GitHackforFun? Your Mine Keeper match will be saved first so you can resume it later.

Offer clear Continue and Stay here choices. Staying closes the prompt without changing the session. Continuing first requests a durable save and waits for confirmed success. If saving fails, remain in Mine Keeper and explain that the match was not safely saved. Only after confirmed persistence may the browser navigate to the other repository's Pages experience.

Do not imply that Holiday Sudoku has launched inside GitHackforFun. Do not pass arbitrary remote state into Mine Keeper or expose hidden mine truth.

## 5. Durable session continuity through FSM_Serialization

The player should be able to leave for another Experience and later return to the same Mine Keeper match. On returning to `/minekeeper/`, resume the most recently saved valid match automatically when possible; show a clear recovery status and provide a safe new-game path if the save is missing, invalid, unsupported, or corrupt.

Use the byte-stream and representation primitives provided by [TheSingularityWorkshop.FSM_Serialization](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization) where they fit. **Mine Keeper owns the meaning and versioned domain snapshot format**; FSM_Serialization is not a persistence framework, schema registry, or generic object-graph serializer. Do not invent a competing low-level byte-stream framework.

Before implementing, inspect the current development contract and coordinate with its owner. The persisted envelope must be validated for schema/version, game identity, session identity, integrity, and supported state before restoration. Persist only what is required to reconstruct the authoritative game session; never trust presentation-only or external billboard payloads as game state. Define migration/unsupported-version behavior explicitly. Do not claim durable resume until round-trip, corruption, version mismatch, and reload tests pass.

Saving is required before leaving GitHackforFun for a separate repository. Presentation switching between 3D and 2D should continue using the same in-memory session and does not require a save/restore cycle.

## 6. Independent Experiences, reusable presentation

Holiday Sudoku owns its own rules and authoritative puzzle session. It may reuse a generic Workshop tabletop composition pattern—physical board, piece/number bins, selection, placement affordances—but it does not inherit Mine Keeper rules or share a game session.

The reusable pattern belongs at the presentation/composition boundary. Each Experience remains independently authored, versioned, hosted, and responsible for its own domain semantics.

## 7. Ownership and first implementation slice

- **GitHackforFun:** Mine Keeper domain/session, same-session presentation adapters, 3D/2D GUI selection, save/resume integration, local boundary-confirmation UI, and safe navigation.
- **StoryBuilder:** canonical narrative, environmental information placement, billboard copy, camera composition, visitor journey, and boundary-transition wording.
- **Experiences:** Holiday Sudoku and its published destination; coordinate any receiving-side welcome/return behavior.
- **FSM_Serialization:** shared serialization contract and validation/migration semantics.
- **Renderer / Visualize / host repos:** their own rendering and host contracts.

First prove one Core-backed reveal/flag action through the immersive 3D tabletop, a GUI-driven switch to quiet 2D, and a switch back without changing the session ID or revision except for actual game mutations. Keep the familiar URL working. Then add persistence and the consent-based external Experience transition. The ad cadence, sophisticated billboard staging, snow, and broader cross-Experience campaign remain later aspirations.

## 8. Governance

All implementation work targets `development`. Keep `master` untouched and NuGet frozen. Do not delete branches, change secrets, guess deployment configuration, or claim unverified rendering, save, navigation, or Pages behavior. Update implementation status and StoryBuilder handoffs whenever evidence changes.
