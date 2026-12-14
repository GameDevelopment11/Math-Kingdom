# Math Kingdom — Restore the Number Gates

**Tagline:** Jump across platforms. Collect the right numbers. Restore the kingdom!

## Game Concept

Math Kingdom is a single-player 2D educational puzzle-platformer. A mysterious Number Storm has scattered the kingdom's numerical seals. The player controls a courier who travels across platforms, collects numbered objects and restores the Number Gates by reaching an exact target sum. The challenge combines arithmetic, planning, timing and platforming skills.

The game includes four selectable levels: Tutorial – First Gate, Easy – Meadow, Medium – Storm Bridge, and Hard – Citadel. Difficulty increases through wider gaps, additional numbers and hazards.

**Platform:** Desktop web browser (Unity WebGL), with keyboard movement and jumping.

## Formal Elements

### 1. Players

The game is intended primarily for students aged 10–16 who know basic addition, as well as casual puzzle-platformer players. It is a single-player game in which the player competes against the game system, not against other players. No previous strategy-game experience is necessary. The tutorial introduces the controls and the exact-sum objective.

### 2. Objectives

The main objective is to restore the Number Gates by completing all four levels. In each level, the player must collect a combination of numbers whose sum exactly equals the displayed target, then reach the green gate before time expires.

The HUD displays the current sum, target sum and remaining time. For example, when the target is 10, collecting 2, 3 and 5 produces the required sum. Collecting unnecessary numbers can prevent the player from achieving the target.

### 3. Procedures

**Beginning:** The main menu introduces the Number Storm and the courier's mission. The player selects a level. The tutorial explains movement using A/D or the arrow keys and jumping using Space. Guidance arrows and instructions introduce the numbered collectibles and the green Number Gate.

**Core gameplay loop:**

1. Inspect the target sum, platforms and visible numbers.
2. Decide which numbers to collect and which to avoid.
3. Move and jump between platforms while avoiding hazards and falls.
4. Collect the selected numbers and monitor the running sum and remaining time.
5. Reach the green gate with the exact target sum.

**Concrete example:** With a target of 10 and available numbers 2, 3, 5 and 7, the player can collect 2 + 3 + 5 or 3 + 7. Collecting every number would produce 17 and fail the exact-sum requirement.

**Ending:** Reaching the gate with the correct sum produces a victory message. Reaching it with an incorrect sum, running out of time or encountering a fatal hazard produces a defeat message. The player can retry or return to the level menu.

**Teaching the procedures:** The tutorial provides contextual instructions and visual guidance. The displayed running sum provides immediate feedback when numbers are collected.

### 4. Rules

- The player moves horizontally and jumps between platforms.
- Collecting a numbered object adds its value to the running sum.
- Each collected object is removed from the level and cannot be collected repeatedly during the same attempt.
- The gate is restored only when the running sum exactly equals the target.
- The countdown runs during gameplay; expiration causes defeat.
- Falling out of the playable area or encountering a fatal hazard causes defeat.
- A retry resets the level, including the sum, timer and collectibles.
- The player may select any of the four levels from the main menu.

### 5. Resources

- **Number collectibles:** Finite mathematical resources distributed across platforms. The player must select a suitable subset rather than collect everything indiscriminately.
- **Remaining time:** A limited resource that decreases during the attempt, encouraging efficient movement and decision-making.
- **Available platforms and safe routes:** Spatial opportunities that determine how the player can reach numbers and the gate.
- **Current sum:** A tracked game state rather than a spendable currency. It indicates progress toward the exact target and helps the player decide which numbers to collect next.

The interface displays the current sum, target and remaining time. The game does not use a gold economy, tower construction or castle-health system.

### 6. Conflicts

**Player versus system:** The player faces platform gaps, hazards, limited time and the exact-sum constraint. Higher difficulty levels introduce more demanding navigation and number-selection decisions.

**Player versus self:** The player must balance quick movement with careful arithmetic. For example, with a current sum of 5 and a target of 10, collecting 5 would satisfy the objective, whereas collecting 7 would exceed it.

**Player versus other players:** None. The game is single-player.

### 7. Boundaries

The game world consists of finite, side-scrolling 2D platform maps. Platforms define safe movement areas, while gaps and the space below the platforms represent danger. The player moves through the level toward the Number Gate.

- **Meaning:** Gold-colored numbered objects represent the scattered numerical seals; the green gate represents the level objective; red hazards represent danger.
- **Mobility:** Horizontal movement and jumping determine which platforms and collectibles the player can reach.
- **Orientation:** The camera follows the player, and the HUD continuously displays the mathematical objective and remaining time.
- **Interest:** The four levels progress from introductory movement and arithmetic to more demanding platform gaps, distracting numbers and hazards.
- **Guidance:** Tutorial arrows, contextual instructions, numbered objects and the distinct green gate help the player understand the environment.

### 8. Outcomes

Each level has two principal outcomes: victory when the player reaches the Number Gate with the exact target sum, and defeat when the player fails the sum requirement at the gate, runs out of time or encounters a fatal obstacle.

Success depends on arithmetic reasoning, route selection, timing and movement skills. The player can retry a failed level or select another level from the menu. Completing all four levels is the overall player objective; each level has its own victory state.

The game is not a zero-sum competition between human players. It is a single-player challenge against the game system.

---

## Review of Existing Games — Market Research

Relevant comparison categories include educational arithmetic games, mathematical puzzle games and platform games with collectible-based objectives.

### 1. Prodigy Math

Official link: https://www.prodigygame.com/main-en/prodigy-math

Prodigy Math combines fantasy adventure, battles and mathematical practice. Both games connect mathematics with progression through a fantasy world. Math Kingdom differs by making arithmetic part of physical platform navigation: players select numbered collectibles while jumping across platforms and must reach an exact sum to open a gate.

![Prodigy Math gameplay](prodigy.png)

### 2. DragonBox Numbers

Official link: https://dragonbox.com/products/numbers

DragonBox Numbers teaches early number sense through interactive number characters and activities. Both games make numbers interactive. Math Kingdom combines number selection and addition with movement, timing and obstacle avoidance rather than focusing on direct manipulation of number characters.

![DragonBox Numbers gameplay](dragonbox.png)

### 3. Math Blaster (historical comparison)

Legacy link: https://www.themathblaster.com/Mathblaster.html

Math Blaster combined mathematical exercises with arcade-style adventures. Both games use action-oriented gameplay to encourage arithmetic practice. Math Kingdom differs through its specific exact-sum collectible mechanic: selecting the correct subset of numbers is directly connected to navigating a platform level and unlocking its exit.

![Math Blaster gameplay](math-blaster.png)

---

## Most Distinctive Formal Elements

**Procedures:** Arithmetic and platforming are integrated into the same gameplay loop. The player physically navigates to the numbers needed to reach the target.

**Resources:** Number collectibles and remaining time create meaningful constraints. Collecting more objects is not always beneficial because the final sum must be exact.

**Conflicts:** The player balances mathematical planning against platforming challenges, hazards and time pressure.

**Objectives:** The exact target sum provides a clear mathematical goal, while the Number Gate provides a visible spatial goal.

The distinguishing design goal of Math Kingdom is to combine arithmetic subset selection with real-time platforming. This is a description of the game's intended experience, not a claim that no similar game exists.
