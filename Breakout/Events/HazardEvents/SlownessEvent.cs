namespace Breakout.Events.HazardEvents;

using Breakout.Entities;
public class SlownessEvent {
    public Player Player {
        get;
    }
    public float OriginalVelocity {
        get;
    }

    public SlownessEvent(Player player, float originalVelocity) {
        Player = player;
        OriginalVelocity = originalVelocity;
    }
}
