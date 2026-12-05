# Math Kingdom — Playtest plan

The four existing maps are retained. The player has confirmed they run; full completion and regression checks remain local verification tasks.

| Question | Values to compare | Measure / decision |
|---|---|---|
| Which movement speed is appropriate? | 4, 6, 8 units/s | Completion rate and time; confirm control comfort with humans. |
| How much time should each level allow? | 25%, 50%, 100% of its current timer | Timeout frequency; choose a generous margin above successful runs. |
| How many extra distractors are appropriate? | 0, 1, 2 extra values above target | Exact-sum success and wrong sums. |
| How wide should gaps be? | Current gap and current + 0.5 units | Estimated travel time; confirm actual jump feasibility manually. |
| Does mathematical planning help? | Collect-all vs minimum-cardinality exact subset | Success rate and final sum. |
| Which levels are physically difficult for automated players? | All four maps, both keyboard bots | Actual outcome, elapsed time and session events; observe falls and hazards. |

The first five questions use a controlled model in EditMode. It uses actual serialized level defaults and Session rules but estimates travel time, assumes pickups are selectable and does not simulate collisions or hazards. The sixth uses real keyboard input in PlayMode. The advanced physical bot attempts to skip unnecessary numbers and both bots jump near edges; neither is guaranteed to win. Human playtests are needed to assess enjoyment and fairness.

## Results

Run EditMode and PlayMode tests and retain Console lines beginning BALANCE and BOT_PHYSICS. No Unity execution results are claimed yet. Compare outcomes by level and strategy before changing defaults. Keep the original settings until results justify a change.
