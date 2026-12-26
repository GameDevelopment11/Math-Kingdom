#if MATHKINGDOM_FUSION
using Fusion;
using UnityEngine;

// One state-authoritative object per player. The existing physics avatar is local;
// its position, sum, status and completion tick are mirrored here by Fusion.
public sealed class MathKingdomRacePeer : NetworkBehaviour
{
    [Networked] public NetworkString<_32> Nickname { get; set; }
    [Networked] public int Ready { get; set; }
    [Networked] public Vector2 Position { get; set; }
    [Networked] public int Sum { get; set; }
    [Networked] public int Phase { get; set; }
    [Networked] public int FinishTick { get; set; }

    // Only the Shared Mode master writes the following coordination properties
    // on its own peer object; the other client reads them as replicated state.
    [Networked] public int Scheduled { get; set; }
    [Networked] public TickTimer Countdown { get; set; }
    [Networked] public TickTimer Deadline { get; set; }
    [Networked] public TickTimer FinishGrace { get; set; }
    [Networked] public int GraceStarted { get; set; }
    [Networked] public int Result { get; set; }

    public override void FixedUpdateNetwork()
    {
        if (Object.HasStateAuthority)
            MathKingdomRaceController.Instance?.NetworkStep(this);
    }
}
#endif
