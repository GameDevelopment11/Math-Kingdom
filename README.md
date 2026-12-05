# Math Kingdom 2D
ITCH link - https://yvvvvvv.itch.io/mathkingdom2d

Unity 6000.0.38f1. Open this folder in Unity Hub. Wait for package import and automatic Main scene creation. If needed choose **Assignment > Generate Main Scene**, open `Assets/Scenes/Main.unity`, and press Play. If Unity asks to restart for Input System activation, accept.

## Gameplay
Restore the Number Gates by collecting an exact sum. WASD/arrows and Space; on-screen controls are also provided. Menu and Retry are always available. Live Ops changes speed or reloads `Assets/StreamingAssets/liveops.json`.

## Maps
Tutorial: First Gate (120 seconds, animated guidance); Easy: Meadow (120 seconds); Medium: Storm Bridge (90 seconds, one moving hazard); Hard: Citadel (60 seconds, two moving hazards). All use target 10, with progressively narrower platforms and distractor numbers. The level definitions are editable on the Game Bootstrap Inspector.

## Code map
- [Controls](Assets/Scripts/Controls.cs#L1-L8)
- [GameBootstrap](Assets/Scripts/GameBootstrap.cs#L1-L20)
- [KingdomHUD](Assets/Scripts/KingdomHUD.cs#L1-L16)
- [LiveConfig](Assets/Scripts/LiveConfig.cs#L1-L14)
- [MovingHazard](Assets/Scripts/MovingHazard.cs#L1-L3)
- [NumberRules](Assets/Scripts/NumberRules.cs#L1-L10)
- [Pickup2D](Assets/Scripts/Pickup2D.cs#L1-L3)
- [PlatformPlayer](Assets/Scripts/PlatformPlayer.cs#L1-L8)
- [Pulse](Assets/Scripts/Pulse.cs#L1-L3)
- [Session](Assets/Scripts/Session.cs#L1-L15)

## Tests
Open Window > General > Test Runner > EditMode > Run All. Tests cover exact sum, subset feasibility and session transitions.

## Build
Install WebGL Build Support for this Unity version. Switch platform to WebGL in File > Build Profiles, then Assignment > Build WebGL. Zip the contents of WebGLBuild (index.html at the archive root) and upload as an HTML game on itch.io. Keep Assets, Packages and ProjectSettings in GitHub; exclude Library, Temp and builds.

## Verification checklist
- Run the tutorial or terrain for at least 30 seconds.
- Verify correct and incorrect sums, timeout, retry and menu.
- Run EditMode tests and check Console for errors.
- Test each selectable map and WebGL build.

Unity execution and WebGL publishing require a local Unity installation; these checks are not claimed as completed.

## Automated playtesting

See [playtest plan](playtest-plan.md). The runtime Session exposes a general-purpose Changed event; tests subscribe to it without runtime dependencies on tests.

- [Balance experiments](Assets/Tests/Editor/BalanceTests.cs): collect-all and exact-subset strategies, 432 modeled trials across four maps, speeds, timers, gaps and distractor counts. Travel is estimated, not physics.
- [Physical bots](Assets/Tests/PlayMode/BotPlayTests.cs): two keyboard-driven strategies, all four maps, actual collision and session behavior. Failed runs are recorded as observations rather than hidden.
- [Session events](Assets/Scripts/Session.cs): state and score notifications.

Open Test Runner, run EditMode > Run All, then PlayMode > Run All. Allow several minutes for physical trials. Inspect Console for BALANCE and BOT_PHYSICS records. Do not interpret a passing test as proof that a bot won: the outcome is logged separately. No test results have been fabricated. Existing level settings and gameplay are unchanged.
