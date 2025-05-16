namespace Breakout.GameComponents.Hazards;

using Breakout.Entities;
using DIKUArcade.Timers;
using Breakout.Events;
using Breakout;

public class ReduceTimeEffect : IHazardEffect {
    private int amountToReduce;
    
    public ReduceTimeEffect(int amountToReduce) {
        this.amountToReduce = amountToReduce;
    }

    public void Apply(Player player, GameTimer timer) {
        int reduction = Math.Max(0, amountToReduce);
        var reduceEvent = new ReduceTimeEvent(reduction);
        BreakoutBus.GetBus().RegisterEvent(reduceEvent);
    }
}