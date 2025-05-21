namespace Breakout.GameComponents.PowerUps.ConcretePowerUps;

using Breakout.Entities;
using DIKUArcade.Entities;
using Breakout.Timers;
using DIKUArcade.Timers;
using Breakout.Events;
using System;
using Breakout.Events.PowerUpEvents;

public class DoubleSpeedEffect : IPowerUp {
    private float speedFactor;
    private float duration;
    private bool applied = false;

    public DoubleSpeedEffect(float speedFactor = 2.0f, float duration = 10.0f) {
        this.speedFactor = speedFactor;
        this.duration = duration;
    }

    public bool IsInstant => false;
    public float Duration => duration;

    public void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        if (applied) return;
        applied = true;
        
        if (player == null) {
            Console.WriteLine("[DoubleSpeedEffect] ERROR: Called with null player");
            return;
        }

        var originalVelocity = player.Shape.AsDynamicShape().Velocity;
        
        player.SetSpeedMultiplier(speedFactor);
        Console.WriteLine($"[DoubleSpeedEffect] Speed boost applied: multiplier set to {speedFactor}");
        
        var resetEvent = new SpeedResetEvent(player);
        var timePeriod = TimePeriod.NewSeconds(duration);
        BreakoutBus.GetBus().RegisterTimedEvent(resetEvent, timePeriod);
    }

    public void Deactivate() {
    }
}