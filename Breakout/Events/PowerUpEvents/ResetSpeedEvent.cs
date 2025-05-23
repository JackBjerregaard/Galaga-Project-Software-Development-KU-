namespace Breakout.Events.PowerUpEvents;

using Breakout.Entities;

public class SpeedResetEvent {
    public Player Player {
        get;
    }

    public SpeedResetEvent(Player player) {
        Player = player;
    }
}