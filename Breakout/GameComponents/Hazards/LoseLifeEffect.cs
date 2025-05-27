namespace Breakout.GameComponents.Hazards;

using Breakout.Entities;
using Breakout.Events.HazardEvents;
using DIKUArcade.Timers;

public class LoseLifeEffect : IHazardEffect {
    private int livesToLose;

    public LoseLifeEffect(int livesToLose = 1) {
        if (livesToLose < 0) {
            throw new ArgumentException("livesToLose cannot be negative");
        }
        this.livesToLose = livesToLose;
    }

    public void Apply(Player player, GameTimer timer) {
        var loseLifeEvent = new LoseLifeEvent(livesToLose);
        BreakoutBus.GetBus().RegisterEvent(loseLifeEvent);
    }
}