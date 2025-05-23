namespace Breakout.Events.PowerUpEvents;

using System.Numerics;
using Breakout.Entities;

public class ResetPlayerWidthEvent {
    public Player Player {
        get;
    }
    public float OriginalWidth {
        get;
    }

    public ResetPlayerWidthEvent(Player player, float originalWidth) {
        Player = player;
        OriginalWidth = originalWidth;
    }
}