namespace Breakout.Events.PowerUpEvents;

public class PowerUpDeactivateEvent {
    public string PowerUpType {
        get;
    }

    public PowerUpDeactivateEvent(string powerUpType) {
        PowerUpType = powerUpType;
    }
}