# Math Kingdom — Human Playtesting (Assignment 8)
**Yuval Frankel**

**Status: data collection pending.** Replace the blank fields with actual observations, then export this report to PDF for Moodle.

## Study purpose and participants
The study evaluates the current 2D exact-sum platformer, specifically speed, time pressure, physical gaps and distractor numbers. The team has one member; the study therefore requires Yuval (experienced) and two people outside the course (new players). Use pseudonyms, not passwords.

| Alias | Group | Prior familiarity | Playtest date | Attempts |
|---|---|---|---|---|
| Yuval | Team member | Familiar | | |
| Tester 1 | External | New | | |
| Tester 2 | External | New | | |

## Method
All participants sign in to their own account on the same published WebGL build. Play Tutorial, Easy, Medium and Hard at default speed 6, with two attempts per level if possible. Keep baseline settings fixed, avoid coaching and record actual conditions. For movement-speed comparison, also try a familiar level at speeds 4, 6 and 8. Ask all participants the questionnaire after testing. Save attempt records to Unity Cloud, compare each participant's baseline performance, and analyze experimental runs separately.

The earlier Assignment 7 automated tests passed 5 EditMode and 2 PlayMode assertions. In the 432 modeled trials, the advanced strategy won 216/216 and the collect-all strategy 36/216; both physical bots lost all four maps. These are historical automated observations, not human playtest data. The new study tests navigation and usability directly.

## Feedback table
| Question | Yuval | External tester 1 | External tester 2 | Conclusion |
|---|---|---|---|---|
| Most comfortable movement speed (4/6/8)? | | | | |
| Timers reasonable or too short? | | | | |
| Which gaps were difficult/fair? | | | | |
| Did distractor numbers cause confusion? | | | | |
| Did players understand exact-sum goal and gate? | | | | |
| Enjoyment and suggested change? | | | | |

## Cloud performance (baseline attempts only)
| Group | Attempts | Wins | Losses | Abandoned | Win rate | Mean time of wins |
|---|---:|---:|---:|---:|---:|---:|
| Experienced | | | | | | |
| New players combined | | | | | | |

Win rate = wins / (wins + losses + explicit abandonments) × 100. Exclude experimental speed runs from the baseline comparison, and report their results separately. Report successful completion time only for actual wins (N/A if no wins). Compare per-level results too, because harder levels can distort an aggregate comparison if participants attempted different maps. New-player difficulty gap = experienced win rate minus new-player win rate, in percentage points; note the small sample and practice effects. Summarize common failure reasons and what happened on repeat attempts.

## Improvements
| Observed issue and evidence | Actual change made | Retest / effect |
|---|---|---|
| | | |
| | | |

Explain which settings were retained and why. Attach or summarize anonymized Unity Cloud records and the real tester feedback; do not include passwords. If a proposed change was not implemented, label it as a future recommendation rather than an improvement made.

## Conclusion
State how much harder the game was for new players based on actual cloud metrics, which of the four design questions were answered, which observed improvements were implemented and how retesting affected the results. Include any unresolved usability issues.
