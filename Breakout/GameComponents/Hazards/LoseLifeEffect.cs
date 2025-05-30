namespace Breakout.GameComponents.Hazards;

using Breakout.Entities;
using Breakout.Events.HazardEvents;
using DIKUArcade.Timers;
/// <summary>
/// A hazard effect that causes the player to lose lives.
/// </summary>
public class LoseLifeEffect : IHazardEffect {
    private int livesToLose;

    /// <summary>
    /// Creates a lose-life effect.
    /// </summary>
    /// <param name="livestolose">Number of lives to remove from the player</param>
    public LoseLifeEffect(int livesToLose = 1) {
        if (livesToLose < 0) {
            throw new ArgumentException("livesToLose cannot be negative");
        }
        this.livesToLose = livesToLose;
    }
    /// <inheritdoc/>
    public void Apply(Player player, GameTimer timer) {
        var loseLifeEvent = new LoseLifeEvent(livesToLose);
        BreakoutBus.GetBus().RegisterEvent(loseLifeEvent);
    }
}