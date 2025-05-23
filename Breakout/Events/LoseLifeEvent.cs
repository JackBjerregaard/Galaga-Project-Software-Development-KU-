namespace Breakout.Events;

public class LoseLifeEvent {
    public int LivesLost {
        get;
    }

    public LoseLifeEvent(int livesLost) {
        LivesLost = livesLost;
    }
}