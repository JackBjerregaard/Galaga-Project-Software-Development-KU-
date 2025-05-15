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
        var reduceEvent = new ReduceTimeEvent(amountToReduce);
        BreakoutBus.GetBus().RegisterEvent(reduceEvent);
    }
}