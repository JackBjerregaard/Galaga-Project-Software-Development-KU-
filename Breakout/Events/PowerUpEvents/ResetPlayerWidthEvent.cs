namespace Breakout.Events.PowerUpEvents;

using Breakout.Entities;
using System.Numerics;

public class ResetPlayerWidthEvent {
    public Player Player {
        get;
    }
    public float OriginalWidth {
        get;
    }
    public Vector2 OriginalPosition {
        get;
    }

    public ResetPlayerWidthEvent(Player player, float originalWidth, Vector2 originalPosition) {
        Player = player;
        OriginalWidth = originalWidth;
        OriginalPosition = originalPosition;
    }
}