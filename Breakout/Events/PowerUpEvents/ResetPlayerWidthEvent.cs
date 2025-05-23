namespace Breakout.Events.PowerUpEvents;

using Breakout.Entities;
using System.Numerics;

public class ResetPlayerWidthEvent {
    public Player Player { get; }
    public float OriginalWidth { get; }
    
    public ResetPlayerWidthEvent(Player player, float originalWidth) {
        Player = player;
        OriginalWidth = originalWidth;
    }
}