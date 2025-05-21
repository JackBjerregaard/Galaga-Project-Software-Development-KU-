namespace Breakout.Events.PowerUpEvents;

public class AddTimeEvent {
    public int SecondsToAdd { get; }

    public AddTimeEvent(int secondsToAdd) {
        SecondsToAdd = secondsToAdd;
    }
}