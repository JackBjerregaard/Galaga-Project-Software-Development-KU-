namespace Breakout.GameComponents.PowerUps.PowerUpEffect;

using System;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps;
using DIKUArcade.Timers;

public class PlayerInvincibilityEffect : IEffect {
    private float duration;
    private static bool applied = false;
    public static int ActiveTimers = 0;
    public PlayerInvincibilityEffect(float duration = 10.0f) {
        this.duration = duration;
    }

    public void Activate(GameContext context) {
        if (applied)
            return;
        applied = true;

        context.Player.SetInvincible(true);
        ActiveTimers++;

        Console.WriteLine($"[PlayerInvincibilityEffect] Player is now invincible for {duration} seconds");

        var endEvent = new PlayerInvincibilityEndEvent(context.Player);
        var timePeriod = TimePeriod.NewSeconds(duration);
        BreakoutBus.GetBus().RegisterTimedEvent(endEvent, timePeriod);
    }


    public static void ResetEffect() {
        applied = false;
        ActiveTimers = 0;
        Console.WriteLine("[PlayerInvincibilityEffect] Effect reset");
    }
}