namespace Breakout.GameComponents.Hazards;

using Breakout;
using Breakout.Entities;
using Breakout.Events.HazardEvents;
using DIKUArcade.Timers;

public class ReduceTimeEffect : IHazardEffect {
    private int amountToReduce;
    private bool applied = false;

    public ReduceTimeEffect(int amountToReduce) {
        this.amountToReduce = amountToReduce;
    }

    public void Apply(Player player, GameTimer timer) {
        if (applied)
            return;
        applied = true;

        int reduction = Math.Max(0, amountToReduce);
        var reduceEvent = new ReduceTimeEvent(reduction);
        BreakoutBus.GetBus().RegisterEvent(reduceEvent);
    }
}