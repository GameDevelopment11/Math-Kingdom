public static class MultiplayerRaceRules
{
    public const int PlayerLimit = 2;
    public const int LevelIndex = 1;
    public const int Target = 10;
    public const float Speed = 6f;
    public const float Duration = 120f;
    public const float CountdownSeconds = 5f;
    public const float FinishGraceSeconds = 2f;
    public const string PrefabResource = "MathKingdom/RacePeer";

    public enum PlayerState { Waiting, Racing, Finished, Failed }
    public enum Verdict { Pending, MasterWon, RivalWon, Tie, NoWinner }

    public static bool Terminal(PlayerState state) =>
        state == PlayerState.Finished || state == PlayerState.Failed;

    public static Verdict Decide(PlayerState master, int masterTick, PlayerState rival,
        int rivalTick, bool graceExpired)
    {
        bool a = master == PlayerState.Finished;
        bool b = rival == PlayerState.Finished;
        if (a && b)
        {
            if (masterTick == rivalTick) return Verdict.Tie;
            return masterTick < rivalTick ? Verdict.MasterWon : Verdict.RivalWon;
        }
        if (a && (Terminal(rival) || graceExpired)) return Verdict.MasterWon;
        if (b && (Terminal(master) || graceExpired)) return Verdict.RivalWon;
        if (master == PlayerState.Failed && rival == PlayerState.Failed)
            return Verdict.NoWinner;
        return Verdict.Pending;
    }
}
