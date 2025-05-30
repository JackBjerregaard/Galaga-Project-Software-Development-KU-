namespace Breakout.GameComponents.Hazards;

using Breakout;
using Breakout.Entities;
using Breakout.Events.HazardEvents;
using DIKUArcade.Timers;
/// <summary>
/// A hazard effect that reduces the level timer by a given number of seconds.
/// </summary>
public class ReduceTimeEffect : IHazardEffect {
    private int amountToReduce;
    private bool applied = false;

    /// <summary>
    /// Creates a new reduce-time effect.
    /// </summary>
    /// <param name="amountToReduce">Seconds to subtract from the level timer.</param>
    public ReduceTimeEffect(int amountToReduce) {
        this.amountToReduce = amountToReduce;
    }
    /// <inheritdoc/>
    public void Apply(Player player, GameTimer timer) {
        if (applied)
            return;
        applied = true;

        int reduction = Math.Max(0, amountToReduce);
        var reduceEvent = new ReduceTimeEvent(reduction);
        BreakoutBus.GetBus().RegisterEvent(reduceEvent);
    }
}