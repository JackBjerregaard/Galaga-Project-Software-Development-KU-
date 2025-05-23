namespace Breakout.Handlers;

using System.Numerics;
using Breakout.Entities;
using Breakout.Events;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps;
using Breakout.Timers;
using DIKUArcade.Entities;

public static class PowerUpHandler {
    private static readonly PowerUpFactory powerUpFactory = new PowerUpFactory();

    public static Player? Player {
        get; set;
    }
    public static EntityContainer<Ball>? balls {
        get; set;
    }
    public static LevelTimer? Timer {
        get; set;
    }

    public static void HandlePowerUpCollected(PowerUpCollectedEvent evt) {
        Console.WriteLine($"[PowerUpHandler] Power-up collected: {evt.Type}");

        if (Player == null || balls == null) {
            Console.WriteLine("[PowerUpHandler] ERROR: Player or balls not initialized.");
            return;
        }

        try {
            var dummyPosition = new Vector2(0, 0);
            var powerUpEntity = powerUpFactory.CreatePowerUp(evt.Type, dummyPosition);

            powerUpEntity.Effect.applyPowerUp(Player, balls, Timer);
        } catch (ArgumentException ex) {
            Console.WriteLine($"[PowerUpHandler] ERROR: {ex.Message}");
        }
    }
}
