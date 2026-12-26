using NUnit.Framework;
using static MultiplayerRaceRules;

public class MultiplayerRaceRulesTests
{
    [Test]
    public void WaitsForSecondFinishDuringGracePeriod()
    {
        Assert.AreEqual(Verdict.Pending, Decide(PlayerState.Finished, 80,
            PlayerState.Racing, 0, false));
        Assert.AreEqual(Verdict.MasterWon, Decide(PlayerState.Finished, 80,
            PlayerState.Racing, 0, true));
    }

    [Test]
    public void EarlierSharedTickWinsRegardlessOfArrivalOrder()
    {
        Assert.AreEqual(Verdict.RivalWon, Decide(PlayerState.Finished, 91,
            PlayerState.Finished, 85, false));
        Assert.AreEqual(Verdict.MasterWon, Decide(PlayerState.Finished, 85,
            PlayerState.Finished, 91, false));
    }

    [Test]
    public void SameTickIsTie()
    {
        Assert.AreEqual(Verdict.Tie, Decide(PlayerState.Finished, 85,
            PlayerState.Finished, 85, false));
    }

    [Test]
    public void FailedRacerCannotWinButDoesNotEndOtherRacersAttempt()
    {
        Assert.AreEqual(Verdict.Pending, Decide(PlayerState.Failed, 0,
            PlayerState.Racing, 0, true));
        Assert.AreEqual(Verdict.RivalWon, Decide(PlayerState.Failed, 0,
            PlayerState.Finished, 100, false));
    }

    [Test]
    public void TwoFailuresHaveNoWinner()
    {
        Assert.AreEqual(Verdict.NoWinner, Decide(PlayerState.Failed, 0,
            PlayerState.Failed, 0, false));
    }
}
