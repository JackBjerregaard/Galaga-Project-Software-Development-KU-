namespace Breakout.GameComponents.PowerUps.ConcretePowerUps;

using System;
using System.Numerics;
using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.Events.PowerUpEvents;
using Breakout.Timers;
using DIKUArcade.Entities;
using DIKUArcade.Timers;

public class WidePlayerEffect : IPowerUp {
    private float duration;
    private static bool isApplied = false;
    private float scalar = 1.5f; // Make player 1.5x wider

    public WidePlayerEffect(float duration = 10.0f, float scalar = 1.5f) {
        this.duration = duration;
        this.scalar = scalar;
    }

    public bool IsInstant => false;
    public float Duration => duration;

    public void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        if (isApplied)
            return;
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

            var resetEvent = new ResetPlayerWidthEvent(player, originalWidth);
            var timePeriod = TimePeriod.NewSeconds(duration);
            BreakoutBus.GetBus().RegisterTimedEvent(resetEvent, timePeriod);
        }
    }
    public static void ResetEffect() {
        isApplied = false;
        Console.WriteLine("Wideplayer effect reset");
    }
}

