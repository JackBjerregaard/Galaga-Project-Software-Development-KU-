namespace Breakout.GameComponents.Hazards;

using Breakout;
using Breakout.Entities;
using Breakout.Events.HazardEvents;
using DIKUArcade.Timers;
/// <summary>
/// A hazard effect that temporarily slows down the player.
/// </summary>
public class SlownessEffect : IHazardEffect {
    private float slowFactor;
    private float duration;
    /// <summary>
    /// Initializes the slowness effect with a given speed multiplier and duration.
    /// </summary>
    /// <param name="slowFactor">Multiplier for slowing player speed (e.g., 0.5f = half speed).</param>
    /// <param name="duration">How long the effect lasts in seconds.</param>
    public SlownessEffect(float slowFactor, float duration) {
        this.slowFactor = slowFactor;
        this.duration = duration;
    }
    /// <inheritdoc/>
    public void Apply(Player player, GameTimer timer) {

        if (player == null) {
            throw new ArgumentNullException(nameof(player));
        }

        if (timer == null) {
            throw new ArgumentNullException(nameof(timer));
        }

        var originalVelocity = player.Shape.AsDynamicShape().Velocity;

        player.SpeedScalar = 0.5f;
        Console.WriteLine($"Slowness applied: speed multiplier set to {slowFactor}");

        var resetEvent = new SlownessEvent(player, originalVelocity.X);
        var time = TimePeriod.NewSeconds(duration);
        BreakoutBus.GetBus().RegisterTimedEvent(resetEvent, time);

    }
}