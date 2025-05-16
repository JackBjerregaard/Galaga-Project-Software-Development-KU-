namespace Breakout.Handlers;

using Breakout.Events;

public static class PowerUpHandler {

    public static void HandlePowerUpCollected(PowerUpCollectedEvent evt) {
        Console.WriteLine($"[PowerUpHandler] Power-up collected: {evt.Type}");
    }
}