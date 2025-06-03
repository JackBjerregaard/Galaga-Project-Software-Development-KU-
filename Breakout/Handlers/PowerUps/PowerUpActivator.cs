namespace Breakout.Handlers.PowerUps;

using Breakout.Events;
using Breakout.GameComponents.PowerUps;
public class PowerUpActivator {
    private readonly PowerUpFactory powerUpFactory;

    public PowerUpActivator(PowerUpFactory powerUpFactory) {
        this.powerUpFactory = powerUpFactory;
    }

    public void ActivatePowerUp(PowerUpCollectedEvent evt, GameContext context) {
        Console.WriteLine($"[PowerUpActivator] Activating: {evt.Type}");

        try {
            var effect = powerUpFactory.CreateEffect(evt.Type);
            effect.Activate(context);
            Console.WriteLine($"[PowerUpActivator] Success: {evt.Type}");
        } catch (ArgumentException ex) {
            Console.WriteLine($"[PowerUpActivator] Error: {ex.Message}");
        }
    }
}