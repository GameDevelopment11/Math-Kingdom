# Math Kingdom — Dynamic Elements
**Yuval Frankel | Assignment 8**

Math Kingdom is the current single-player 2D puzzle-platformer, not the earlier tower-defense concept. The Courier moves and jumps across platforms, selects numbered seals whose sum must equal exactly 10, avoids red storm hazards and reaches the green Number Gate before time expires.

## 1. Main object properties and numerical balance

The following are the initial values in the Assignment 7 source carried forward into this design. They are baseline settings, not a claim that human playtesting has already validated them.

| Object / property | Initial value | Design rationale |
|---|---:|---|
| Courier horizontal speed | 6 units/s | Middle of the 4, 6 and 8 units/s tested in Assignment 7; allows both careful control and traversal. |
| Jump initial vertical speed | 9 units/s | Gives enough height to reach the alternating raised platforms. |
| Courier dimensions | 0.7 × 0.9 units | Small enough to land on narrow platforms while remaining visible. |
| Gravity scale | 1 | Normal 2D gravity; predictable acceleration and landing. |
| Number seal | 0.65 × 0.65 units | Distinct collision area and readable number. |
| Gate | 1 × 1.7 units | Clearly distinguishable from a collectible. |
| Target | 10 in all four levels | Simple arithmetic; difficulty comes from choosing a correct subset under pressure. |
| Hazard | 0.55 × 0.55 units; amplitude 1.2 units; angular rate 2 rad/s | Repeated motion creates an observable timing challenge without random behavior. |
| Hazard or fall | Immediate loss (fall below y = -7) | Clear feedback; retry resets the attempt. |
| Platform height difference | 1.3 units | Adds a vertical challenge while retaining the same movement mechanics. |

| Level | Timer (s) | Width | Gap | Seals (left to right) | Hazards |
|---|---:|---:|---:|---|---:|
| Tutorial – First Gate | 120 | 4.5 | 0.6 | 2, 3, 5 | 0 |
| Easy – Meadow | 120 | 4.0 | 1.0 | 2, 3, 5 | 0 |
| Medium – Storm Bridge | 90 | 3.0 | 1.8 | 2, 3, 5, 7 | 1 |
| Hard – Citadel | 60 | 2.2 | 2.5 | 2, 3, 5, 7, 8 | 2 |

### Calculations

With the standard gravity magnitude of 9.81 units/s², the ideal maximum jump height is 9²/(2 × 9.81) ≈ 4.13 units; the ideal time in air at equal takeoff and landing heights is 2 × 9/9.81 ≈ 1.83 s. At speed 6, the nominal equal-height horizontal range is about 11.0 units. These are theoretical continuous-motion bounds, not guaranteed playable jump distances: takeoff position, platform height, collider clearances and player input matter. Even the largest 2.5-unit edge gap is smaller than the nominal range, but the actual physical bot failures show why landing and timing must be tested with humans.

A simple route estimate is gate x / speed + 0.5 s per numbered platform. Using the map coordinates below, the approximate baseline travel times are 4.90, 4.92, 6.25 and 7.58 s respectively. This represents uninterrupted ideal navigation and does not include planning, failed jumps or waiting for hazards. Timers of 120, 120, 90 and 60 s are deliberately much more generous than the model. A possible later tuning is 60/60/45/30 s, but only after observing real completion times and timeout rates; no timer change is made in this version.

The hazard's period is 2π/2 ≈ 3.14 s and maximum horizontal speed is 1.2 × 2 = 2.4 units/s. A player can observe the repeating motion and choose when to pass rather than depend on chance.

The first two levels have one exact subset (2+3+5); Medium introduces alternative plans (2+3+5 or 3+7); Hard adds 2+8. Collecting all numbers gives 10, 10, 17 and 25 respectively. The more advanced levels therefore reward selective collection, while the tutorial teaches basic controls and addition.

In the earlier EditMode logs, 432 modeled trials were recorded: the advanced subset-selection bot won 216/216 and the collect-all bot won 36/216. These were abstract estimates, not physics simulations. The two earlier physical PlayMode bot tests passed their assertions but neither bot won any level (0/8 combined attempts). This does **not** demonstrate that the maps are impossible or that speed 6 is optimal. It shows that feasible arithmetic alone does not guarantee successful platforming.

## 2. Object locations and map

![Four Math Kingdom level maps](docs/level-maps.png)

All coordinates below are in Unity world units, using the level definitions in the saved Assignment 7 source. The diagram is a design map calculated from the procedural layout, not an in-game screenshot. Each stage starts on a 5-unit platform centered at x=0, y=-2. The Courier begins at (0,-0.9). Seals sit 0.85 units above their platform center. Hazards, when present, start 1.8 units above the corresponding platform center and oscillate horizontally. The exit platform is 4 units wide, centered at y=-2, with the gate at y=-0.6.

| Level | Number platform centers (x, y), listed in seal order | Hazard centers at rest | Gate (x, y) |
|---|---|---|---|
| Tutorial | (5.35,-2), (10.45,-0.7), (15.55,-2) | None | (20.40,-0.6) |
| Easy | (5.50,-1.85), (10.50,-0.55), (15.50,-1.85) | None | (20.50,-0.6) |
| Medium | (5.80,-1.70), (10.60,-0.40), (15.40,-1.70), (20.20,-0.40) | (5.80,0.10) | (25.50,-0.6) |
| Hard | (6.10,-1.55), (10.80,-0.25), (15.50,-1.55), (20.20,-0.25), (24.90,-1.55) | (6.10,0.25), (10.80,1.55) | (30.50,-0.6) |

For platform width w and edge gap g, the first numbered platform is centered at x=2.5+w/2+g. Each subsequent center adds w+g. The final gate platform is placed w/2+2+g after the last numbered platform. This keeps the edge-to-edge gap consistent within each level.

The start platform is wide to allow players to become comfortable with movement. Tutorial arrows point to the seals. Alternating platform heights teach jumping; narrower platforms and wider gaps increase precision requirements. The first two levels contain no hazards so players can learn without moving obstacles. Medium and Hard introduce hazards near early seals, forcing timing decisions before the gate. All seal values are visible and the final gate is visually distinct in green. These choices combine navigation and arithmetic rather than separating them into independent tasks.

## 3. Object and character behaviors

| Object | Rule |
|---|---|
| Courier | Horizontal input determines velocity; a jump sets upward velocity only when the player is grounded. Falling below the level boundary ends the attempt. |
| Number seal | A player-trigger collision adds the printed positive integer to the running sum, then disables that object so it cannot be collected twice in one attempt. |
| Gate | Collision tests whether the current sum equals 10. Exact equality wins; otherwise the attempt is lost. |
| Storm hazard (non-player obstacle) | It has no pursuit AI. It oscillates horizontally around its original position: x(t)=x₀+1.2 sin(2t). Contact with the Courier ends the attempt. |
| Countdown | Decreases while the game is playing; reaching zero causes defeat. |
| Tutorial guidance | Pulsing arrows and context-sensitive instructional text indicate destinations and objective. |
| Session | Menu → Playing → Won or Lost. Retry recreates the map and resets the sum and timer. |

There is no autonomous friendly NPC, dialogue AI, enemy pathfinding or combat in this implementation. The moving storm functions as a rule-driven non-player obstacle.

Complex behavior emerges from simple rules. The arithmetic constraint makes an apparently useful collectible dangerous if it causes an overshoot. A high jump may let the player skip a distractor, but the same jump can change landing position or intersect a moving hazard. Players may wait for a hazard to move away, trading remaining time for safety. On the Hard map, multiple feasible subsets imply different collection routes, timing decisions and exposure to hazards.

## 4. Economy and prices

There is no transaction-based internal economy or real-money external economy in the current prototype. Seals are mathematical resources, not spendable coins. The running sum must be exactly 10 and is reset on retry; no inventory, money, store, purchases or trading is implemented.

A suitable optional future internal economy would award separate practice stars after finishing a level, without affecting the exact-sum objective. Example proposed prices: 1 star for an optional cosmetic color, 2 stars for a decorative trail, and 4 stars for a purely visual gate theme. Awarding one star per successful level would make the simplest cosmetic available after one success and the gate theme after four. Prices are intentionally small and unlocks never change jumping, speed, timers or educational difficulty. No real-money trading is appropriate for the educational target audience, and no economy is added as part of the current cloud-save update.

## 5. Information and perspective

The player sees the current level, current sum, target, remaining seconds and relevant controls in the HUD. Number seals show their values; platforms, red hazards and the green gate are visible in the current camera view. The camera follows the Courier horizontally with a look-ahead offset. The orthographic 2D side view makes jump distances and landing surfaces easier to judge than a perspective camera. The full map is not simultaneously visible; the player discovers distant platforms through movement.

Feedback is immediate: the running sum increases and a collected seal disappears. Victory, incorrect sum, fall, hazard and timeout produce explicit outcome messages. The player can infer whether another number is useful by comparing the current sum with the target. The login and cloud-save status provide account and attempt-persistence feedback outside the mathematical challenge.

## 6. Controls

The game uses direct, real-time control. A/D or left/right arrows move the Courier, Space jumps, and on-screen buttons offer equivalent horizontal movement and jump inputs. Physics and the timer continue during play; there are no turns. Direct control suits a platformer because success depends on jump timing and precision, while real-time movement creates a meaningful trade-off with arithmetic planning. Menu and Retry allow recovery from errors. Live Ops can adjust movement speed for controlled experiments.

## 7. Meaningful choices and strategies

Players choose which numbers to collect, when to jump, whether to bypass a seal, whether to wait for an obstacle, and whether to retry after making an irreversible arithmetic error.

| Strategy | Strength | Weakness |
|---|---|---|
| Collect every number | Simple and valid on Tutorial/Easy | Guaranteed wrong sum on Medium/Hard if all seals are collected |
| Pre-plan exact subset | Avoids overshooting; can reduce unnecessary pickups | Requires anticipating spatial obstacles and alternative routes |
| Reactive selection | Flexible if new numbers become visible while moving | May collect an irreversible wrong value or miss a needed seal |
| Cautious navigation | Reduces risky jumps and hazard collisions | Uses more time |
| Fast navigation | Saves time | Increases the risk of imprecise jumps and collisions |

No universal dominant route is established, because safety, timing and the set of reachable numbers can differ. Exact-sum planning dominates indiscriminate collection for the mathematical requirement on Medium and Hard, but not necessarily for physical execution. Collecting all seals on those two maps is a dominated arithmetic strategy relative to selecting an exact subset: even if it reaches the gate, it cannot win. Intentionally collecting a positive seal after reaching 10 is also dominated unless restarting, because the sum can only increase within that attempt.

The intended balance is to reward planning, precision and adaptability together. Part C human testing will measure how movement speed, timers, distractors and gaps affect actual player experience before further changes are made.
