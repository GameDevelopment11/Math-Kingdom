# Math Kingdom — Cloud setup and publishing

## 1. Open the project

1. Unzip the Assignment 8 project in Finder. In Unity Hub choose Add > Add project from disk, then choose the folder containing Assets, Packages and ProjectSettings. Use Unity 6000.0.38f1 or a compatible Unity 6 installation with WebGL Build Support.
2. Wait until the Package Manager downloads Authentication 3.5.2, Cloud Save 3.4.0 and their dependencies.
3. If Unity asks to restart for input settings, accept. Open Assets/Scenes/Main.unity. If Unity cannot load the scene correctly, use Assignment > Recreate Main Scene (if missing or broken), confirm, then open the generated Main scene.
4. Inspect the Console. Do not build or upload with red errors.

## 2. Configure your own Unity Gaming Services project

The course requires your own Unity Cloud project; no account or project secrets are bundled.

1. Sign in at https://cloud.unity.com/ and create a project named Math Kingdom Assignment 8 (create an account if not already registered).
2. In Unity: Edit > Project Settings > Services. Sign in, choose your organization and the new project, then Link. Verify the cloud project name/ID matches the dashboard.
3. In Unity Dashboard, open the Player Authentication service for that project. Add the Username & Password identity provider and save the configuration. Alternatively use Services > Authentication > Configure in the Editor if available.
4. In the same project open Cloud Save and Player Management. Use the same environment for editor and browser verification (the SDK uses the default production environment unless configured otherwise).
5. Press Play. Enter a test alias such as yuval_test and choose a unique password (8–30 characters with lowercase, uppercase, number and symbol). Click Create account once, then use Sign in on subsequent visits. Do not reuse personal passwords.
6. Complete or fail a level. Wait for **Saved to Unity Cloud.** Return to the menu. Sign out, then sign in with the same account. The menu should display the most recent outcome. Create a different test account and confirm it cannot see the first player's result.
7. In the dashboard, select the correct project/environment, open Player Management, select the player's ID and inspect Cloud Save Player Data. Gameplay telemetry is recorded under separate attempt_* keys. The same information is in latest_attempt for the most recent saved attempt.

## 3. What is stored

| Key | Value |
|---|---|
| tester_alias | Tester's chosen pseudonymous username (not a password) |
| latest_attempt | JSON string with the most recently saved attempt |
| attempt_<unique id> | JSON string preserving one independent attempt |

Each attempt includes unique ID, alias, level, outcome (Won, Lost or Abandoned), reason, target, final sum, number of pickups, time limit, elapsed and remaining gameplay seconds, starting and ending movement speed, UTC start and finish. The timer records gameplay time; use the separate UTC timestamps only as wall-clock context. No password, payment details or authentication tokens are stored in the attempt records.

A win, loss, retry while playing or return to menu while playing queues a record. Requests are sent sequentially. The latest record is loaded on sign-in. This is checkpoint-style persistence, not a continuously saved player position. Player data is client-written for a low-stakes educational study, not an anti-cheat leaderboard. Use one device/account session at a time to avoid last-write races. Failed records are held in memory and can be retried from the menu; do not close the browser until the save is confirmed. Closing the tab during an active attempt or failed upload may lose that attempt. Authentication recovery is not provided; ask testers to remember their unique test credentials. Do not collect or publish testers' passwords.

## 4. WebGL / itch.io

1. In Unity choose File > Build Profiles and switch to WebGL. In Player Settings, for WebGL use a reasonable canvas such as 960 × 540 (or 1280 × 720); if the browser reports compression/server errors choose Decompression Fallback or disable compression.
2. Choose Assignment > Build WebGL (or Build from the Build Profiles window), pointing it to a new empty output folder. The Main scene is included in the build settings.
3. In Finder, open the output folder. Select its contents, including index.html, Build and TemplateData, and any StreamingAssets folder. Compress the selected contents together so index.html is at the ZIP root.
4. Edit the existing Math Kingdom itch.io project, upload the new ZIP and mark it as playable in browser. Keep the game kind HTML. Enter a viewport size matching the build. Save.
5. Open the itch page in a fresh browser tab. Make a browser test account, play, wait for the cloud save confirmation, then sign out and back in. Confirm the result also appears in Unity Player Management. Check controls, full rendering, timer, hazard/exit, retry and cloud save. Test the published link before sharing with the two outside testers.
6. Put your GitHub repository URL in the itch description. Put the public itch URL in your repository README. Keep the existing course organization/repository rather than creating a duplicate.

## 5. GitHub

Upload the updated Assets, Packages and ProjectSettings contents to the existing Math Kingdom repository, preserving old assignment documentation and unrelated files. Upload dynamic.md at the repository root and docs/level-maps.png inside docs, so the diagram renders. Include the new cloud setup documentation if desired. Do not upload Library, Temp, Logs or WebGL output folders. Add actual public itch link to README. A Unity Cloud project identifier is a project reference; do not upload service-account keys, private API secrets or tester passwords.

## Local verification checklist
- [x] Main scene opens and the login screen runs, as reported by the developer.
- [x] Unity project linked to Unity Cloud; Username & Password enabled and account registration reported working.
- [ ] EditMode and PlayMode tests run without errors.
- [ ] Invalid credential attempts give understandable feedback.
- [ ] Confirm subsequent sign-in, sign-out and isolation between separate accounts.
- [ ] Terminal wins, losses, explicit retries and menu exits create attempt records.
- [ ] Re-login restores latest attempt. Check Cloud Save dashboard values.
- [ ] The same behavior works on the live itch.io WebGL version.
- [ ] All three human players use distinct accounts and complete the study.

<img width="827" height="437" alt="Screenshot 2026-12-21 at 10 01 29 PM" src="https://github.com/user-attachments/assets/cf64f2fe-f5e7-43b0-bd7e-16db2de6d5dc" />



<img width="246" height="303" alt="Screenshot 2026-12-21 at 10 03 14 PM" src="https://github.com/user-attachments/assets/ed224302-645d-458e-bd16-448250245c50" />



Official SDK references:
- https://docs.unity.com/en-us/authentication/platform-signin/username-password
- https://docs.unity.com/en-us/cloud-save/get-started
- https://docs.unity.com/en-us/cloud-save/tutorials/unity-sdk
- Course example: https://github.com/gamedev-at-ariel/test-cloud-save
