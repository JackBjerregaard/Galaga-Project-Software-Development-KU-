namespace Breakout.GameComponents.Hazards;

using Breakout.Entities;
using DIKUArcade.Timers;
using DIKUArcade.Entities;
using Breakout.Events;
using Breakout;


public class SlownessEffect : IHazardEffect {
    private float slowFactor;
    private float duration;

    public SlownessEffect(float slowFactor, float duration) {
        this.slowFactor = slowFactor;
        this.duration = duration;
    }

    public void Apply(Player player, GameTimer timer) {
        if(player.Shape is DynamicShape shape) {
            float originalVelocity = shape.Velocity.X;
            shape.Velocity.X *= slowFactor;

            var resetEvent = new SlownessEvent(player, originalVelocity);
            var time = TimePeriod.NewSeconds(duration);
            BreakoutBus.GetBus().RegisterTimedEvent(resetEvent, time);
        }
    }
}