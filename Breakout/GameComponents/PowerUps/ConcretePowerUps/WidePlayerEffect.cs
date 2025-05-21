namespace Breakout.GameComponents.PowerUps.ConcretePowerUps;

using Breakout.Entities;
using DIKUArcade.Entities;
using Breakout.Timers;
using DIKUArcade.Timers;
using Breakout.Events;
using System;
using System.Numerics;
using Breakout.Events.PowerUpEvents;

public class WidePlayerEffect : IPowerUp {
    private float duration;
    private bool isApplied = false;
    private float scalar = 1.5f; // Make player 1.5x wider

    public WidePlayerEffect(float duration = 10.0f, float scalar = 1.5f) {
        this.duration = duration;
        this.scalar = scalar;
    }

    public bool IsInstant => false;
    public float Duration => duration;

    public void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        if (isApplied) return;
        isApplied = true;
        
        if (player.Shape is DynamicShape shape) {
            Vector2 originalPosition = shape.Position;
            float originalWidth = shape.Extent.X;
            
            shape.Position = new Vector2(
                originalPosition.X - (originalWidth * scalar - originalWidth) / 2f,
                originalPosition.Y
            );
            
            shape.Extent = new Vector2(originalWidth * scalar, shape.Extent.Y);
            
            Console.WriteLine($"[WidePlayerEffect] isApplied - Player width increased by {scalar}x for {duration} seconds");
            
            var resetEvent = new ResetPlayerWidthEvent(player, originalWidth, originalPosition);
            var timePeriod = TimePeriod.NewSeconds(duration);
            BreakoutBus.GetBus().RegisterTimedEvent(resetEvent, timePeriod);
        }
    }

    public void Deactivate() {
    }
}