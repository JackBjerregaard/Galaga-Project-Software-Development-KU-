namespace Breakout.Events.PowerUpEvents;

public class AddTimeEvent {
    public int SecondsToAdd {
        get;
    }
    public object? Source {
        get;
    }

    public AddTimeEvent(int secondsToAdd, object? source = null) {
        SecondsToAdd = secondsToAdd;
        Source = source;
    }
}