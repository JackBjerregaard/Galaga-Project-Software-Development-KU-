namespace Breakout.GameComponents.PowerUps.PowerUpEffect;

using System;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps;
using DIKUArcade.Timers;

public class DoubleSpeedEffect : IEffect {
    private float speedFactor;
    private float duration;
    private static bool applied = false;
    public static int ActiveTimers = 0;

    public DoubleSpeedEffect(float speedFactor = 2.0f, float duration = 10.0f) {
        this.speedFactor = speedFactor;
        this.duration = duration;
    }

    public void Activate(GameContext context) {
        if (!applied)
            applied = true;

        if (context.Player == null) {
            Console.WriteLine("[DoubleSpeedEffect] ERROR: Called with null player");
            return;
        }

        context.Player.SpeedScalar = speedFactor;
        Console.WriteLine($"[DoubleSpeedEffect] Speed boost applied: multiplier set to {speedFactor}");

        ActiveTimers++;

        var resetEvent = new SpeedResetEvent(context.Player);
        var timePeriod = TimePeriod.NewSeconds(duration);
        BreakoutBus.GetBus().RegisterTimedEvent(resetEvent, timePeriod);
    }
    public static void ResetEffect() {
        applied = false;
        ActiveTimers = 0;
        Console.WriteLine("[DoubleSpeedEffect] Effect reset");
    }
}