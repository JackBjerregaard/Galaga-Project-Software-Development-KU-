namespace Breakout.Events.HazardEvents;

public class LoseLifeEvent {
    public int LivesLost {
        get;
    }

    public LoseLifeEvent(int livesLost) {
        LivesLost = livesLost;
    }
}