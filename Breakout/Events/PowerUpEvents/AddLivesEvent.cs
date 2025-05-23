namespace Breakout.Events.PowerUpEvents;

public class AddLivesEvent {
    public int LivesAdded {
        get;
    }
    public int MaxLives {
        get;
    }

    public AddLivesEvent(int livesAdded, int maxLives) {
        LivesAdded = livesAdded;
        MaxLives = maxLives;
    }
}