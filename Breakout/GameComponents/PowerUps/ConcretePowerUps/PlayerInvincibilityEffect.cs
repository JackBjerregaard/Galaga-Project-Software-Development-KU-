namespace Breakout.GameComponents.PowerUps.ConcretePowerUps;

using Breakout.Entities;
using DIKUArcade.Entities;
using Breakout.Timers;
using DIKUArcade.Timers;
using Breakout.Events;
using Breakout.Events.PowerUpEvents;
using System;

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