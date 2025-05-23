namespace Breakout.GameComponents.PowerUps.ConcretePowerUps;

using System;
using Breakout.Entities;
using Breakout.Events;
using Breakout.Events.PowerUpEvents;
using Breakout.Timers;
using DIKUArcade.Entities;
using DIKUArcade.Timers;

public class PlayerInvincibilityEffect : IPowerUp {
    private float duration;
    private bool applied = false;

    public PlayerInvincibilityEffect(float duration = 15.0f) {
        this.duration = duration;
    }

    public bool IsInstant => false;
    public float Duration => duration;

    public void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        if (applied)
            return;
        applied = true;

        player.SetInvincible(true);
        Console.WriteLine($"[PlayerInvincibilityEffect] Player is now invincible for {duration} seconds");
        var endEvent = new PlayerInvincibilityEndEvent(player);
        var timePeriod = TimePeriod.NewSeconds(duration);
        BreakoutBus.GetBus().RegisterTimedEvent(endEvent, timePeriod);
    }

    public void Deactivate() {
    }
}