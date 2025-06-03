namespace Breakout.Events.HazardEvents;

/// <summary>
/// Event indicating the player has lost a number of lives.
/// </summary>
public class LoseLifeEvent {
    /// <summary>
    /// The number of lives lost.
    /// </summary>
    public int LivesLost {
        get;
    }

    public LoseLifeEvent(int livesLost) {
        LivesLost = livesLost;
    }
}