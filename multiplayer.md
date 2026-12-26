# Math Kingdom — Multiplayer Number Gate Race

## Game design

Math Kingdom's original 2D puzzle-platformer is extended with an online competitive mode for two players. The existing single-player game remains available. The multiplayer option is a separate room-based race on the existing Easy (Meadow) level. Both players use the original movement, platforms, numbered seals, timer and Number Gate. The first player who collects the exact target sum of 10 and reaches the green gate wins. A wrong sum, a fall or a timeout ends that player's attempt; the other player can still finish. If both attempts fail there is no winner. A simultaneous finish in the same Fusion simulation tick is a tie.

Each participant plays their own copy of the same map. Pickups are independent, so neither player can deprive the other of necessary numbers. When the opponent is nearby, an orange ghost shows their replicated position without interfering with movement, collisions or pickups. The HUD shows both names, sums and route progress. The default movement speed is locked to 6 units/s in the race. Both players start after a synchronized five-second countdown, with a 120-second shared time limit. The race does not permit individual retries or Live Ops speed changes.

## How Photon Fusion is used

- **Topology:** Photon Fusion 2 Shared Mode. Each client has state authority over its own network peer object; this is suitable for a small educational WebGL game.
- **Matchmaking:** A private room code becomes the Fusion session name. The session allows exactly two players. When both peer objects are ready, the Shared Mode master closes the room and schedules the countdown.
- **State replication:** `MathKingdomRacePeer` is a Fusion `NetworkBehaviour` spawned with `NetworkRunner.Spawn`. Its `[Networked]` properties carry the player name, readiness, position, sum, attempt state and completion tick. `SetPlayerObject` associates the object with the participant's `PlayerRef`.
- **Round coordination:** The master publishes two networked `TickTimer` values for the start and the deadline. Both clients run their actual local platformer and use the common deadline.
- **Winner selection:** The master compares valid finish ticks. A short two-second adjudication window allows nearly simultaneous finishes to arrive before a result is frozen. It then publishes one networked verdict. The other peer reads that verdict to show the same result. A participant disconnecting before the verdict cancels the race instead of awarding an automatic victory.
- **Limit:** On Shared Mode, the players report their own movement and arithmetic result; this is a friendly course prototype, not server-authoritative anti-cheat. No high-stakes leaderboard is implemented. The ghost is a visual approximation using received position snapshots, not a second local physics player.

## Code map

| File | Purpose |
|---|---|
| [MathKingdomRaceController.cs](Assets/Multiplayer/MathKingdomRaceController.cs) | Room lobby, runner lifecycle, start/deadline, HUD, race flow and opponent visual |
| [MathKingdomRacePeer.cs](Assets/Multiplayer/MathKingdomRacePeer.cs) | Fusion NetworkBehaviour and synchronized properties |
| [MultiplayerRaceRules.cs](Assets/Scripts/MultiplayerRaceRules.cs) | Race constants, result selection and tie/failure rules |
| [MathKingdomFusionSetup.cs](Assets/Editor/MathKingdomFusionSetup.cs) | SDK enablement and prefab creation tools |
| [MultiplayerRaceRulesTests.cs](Assets/Tests/Editor/MultiplayerRaceRulesTests.cs) | Unity EditMode tests for race decisions |

The implementation reuses the existing `GameBootstrap`, `Session`, `PlatformPlayer`, `Pickup2D`, `LiveConfig` and `Controls` components. It does not replace the original level definitions, account system or Unity Scene.

## Play

1. Open **Multiplayer Race** from the Math Kingdom menu or the account screen.
2. Enter a nickname and a private room code such as `MATH-RACE26`.
3. Click **Create / Join Room**. Ask a second player to open the same installed build and enter the same room code with their own nickname.
4. Wait for the countdown; move with A/D or the arrow keys, jump with Space or the on-screen controls.
5. Collect exactly 10 and reach the green gate. The result is synchronized to both screens.
6. Leave the room to return to the normal menu. Use a new room code for the next race.

The multiplayer lobby does not require Unity Authentication credentials. Photon uses its own network connection. If already signed in to Unity Cloud, the original game's attempt-saving behavior continues for the local run; the Photon race verdict itself is not added to that existing Cloud Save format.

## Setup and verification

See [Photon setup](docs/photon-setup.md) and the [multiplayer test checklist](docs/multiplayer-test-checklist.md). The source is designed for Fusion 2; SDK import, compilation, live networking and testing on itch.io must be performed against the actual Photon project.

