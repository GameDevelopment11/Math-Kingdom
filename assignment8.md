# Math Kingdom — Assignment 8

## Part A — Dynamic elements

[Dynamic elements design](dynamic.md) answers all seven design questions with numerical balancing, object locations and behavior, economy, available information, player control and gameplay strategies. [Level map](docs/level-maps.png) illustrates the four existing levels.

## Part B — Player accounts and saved data

The current game retains the four 2D platform levels and exact-sum gameplay. Player registration and sign-in use Unity Authentication (Username & Password). Each completed, failed or explicitly abandoned attempt is recorded using Unity Cloud Save. Each account has its own attempt history. The most recent attempt is loaded after successful sign-in.

The developer linked the local Unity project to Unity Cloud, enabled Username & Password and reported that in-editor registration works. Cloud persistence, separate account isolation, and the updated WebGL build should still be checked.

- [Cloud setup, saved data schema and verification instructions](docs/cloud-setup.md)
- [Cloud account implementation](Assets/Scripts/CloudAccount.cs)

The repository should contain the updated Assets, Packages and ProjectSettings folders from the locally linked Unity project. The itch.io game page and repository README should link to each other.

## Part C — Human playtesting

The following files support an actual playtest with the sole team member and two external participants:

- [Participant questionnaire](docs/playtest-questionnaire.md)
- [Attempt data collection table](docs/playtest-attempts.csv)
- [Editable report outline](docs/playtest-report.md)

Human feedback and actual cloud records must be collected before completing the PDF report for Moodle. Sample or simulated data does not establish human playtest results. Test account passwords must not be published.

## README update

Keep the existing README and its links to previous assignments. Add the following links to it:

- [Assignment 8 — Dynamic elements, player accounts and playtesting](assignment8.md)
- [Dynamic element design](dynamic.md)
- [Cloud setup](docs/cloud-setup.md)

Keep or add the actual public Math Kingdom itch.io link once the updated build is published.
