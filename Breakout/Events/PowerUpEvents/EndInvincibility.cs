namespace Breakout.Events.PowerUpEvents;

using Breakout.Entities;

public class PlayerInvincibilityEndEvent {
    public Player Player {
        get;
    }

    public PlayerInvincibilityEndEvent(Player player) {
        Player = player;
    }
}