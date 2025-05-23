namespace Breakout.GameComponents.Hazards;

using System.Numerics;
using Breakout;
using Breakout.Entities;
using Breakout.Events;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Timers;

public class SlownessEffect : IHazardEffect {
    private float slowFactor;
    private float duration;

    public SlownessEffect(float slowFactor, float duration) {
        this.slowFactor = slowFactor;
        this.duration = duration;
    }

    public void Apply(Player? player, GameTimer? timer) {

        if (player == null) {
            Console.WriteLine("ERROR: SlownessEffect.Apply called with null player");
            return;
        }

        if (timer == null) {
            Console.WriteLine("ERROR: SlownessEffect.Apply called with null timer");
            return;
        }
        var originalVelocity = player.Shape.AsDynamicShape().Velocity;

        player.SetSpeedMultiplier(slowFactor);
        Console.WriteLine($"Slowness applied: speed multiplier set to {slowFactor}");

        var resetEvent = new SlownessEvent(player, originalVelocity.X);
        var time = TimePeriod.NewSeconds(duration);
        BreakoutBus.GetBus().RegisterTimedEvent(resetEvent, time);

    }
}