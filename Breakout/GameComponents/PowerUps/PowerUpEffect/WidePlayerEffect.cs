namespace Breakout.GameComponents.PowerUps.PowerUpEffect;

using System;
using System.Numerics;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Timers;

public class WidePlayerEffect : IEffect {
    private float duration;
    private static bool isApplied = false;
    private float scalar = 1.5f;
    private const float NORMAL_WIDTH = 0.13f;
    private const float WIDE_WIDTH = NORMAL_WIDTH * 1.5f;
    public static int ActiveTimers = 0;

    public WidePlayerEffect(float duration = 10.0f, float scalar = 1.5f) {
        this.duration = duration;
        this.scalar = scalar;
    }

    public void Activate(GameContext context) {
        if (isApplied)
            isApplied = true;

        if (context.Player.Shape is DynamicShape shape) {
            float currentCentreX = ShapeUtils.GetCentreX(shape);

            float newX = currentCentreX - WIDE_WIDTH / 2f;

            newX = Math.Clamp(newX, 0.0f, 1.0f - WIDE_WIDTH);

            shape.Position = new Vector2(newX, shape.Position.Y);
            shape.Extent = new Vector2(WIDE_WIDTH, shape.Extent.Y);

            Console.WriteLine($"[WidePlayerEffect] Player width set to {WIDE_WIDTH} for {duration} seconds");


        }
        ActiveTimers++;
        var resetEvent = new ResetPlayerWidthEvent(context.Player, NORMAL_WIDTH);
        var timePeriod = TimePeriod.NewSeconds(duration);
        BreakoutBus.GetBus().RegisterTimedEvent(resetEvent, timePeriod);
    }

    public static void ResetEffect() {
        isApplied = false;
        ActiveTimers = 0;
        Console.WriteLine("Wideplayer effect reset");
    }
}