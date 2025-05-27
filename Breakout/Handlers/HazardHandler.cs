namespace Breakout.Handlers;

using System.Numerics;
using Breakout.Entities;
using Breakout.Events;
using Breakout.GameComponents.Hazards;
using Breakout.Timers;
using DIKUArcade.Timers;

public static class HazardHandler {
    private static readonly HazardFactory hazardFactory = new HazardFactory();

    public static Player? Player {
        get; set;
    }
    public static LevelTimer? Timer {
        get; set;
    }

    public static void HandleHazardCollected(HazardCollectedEvent evt) {
        Console.WriteLine($"[HazardHandler] Hazard triggered: {evt.Type}");

        if (Player == null || Timer == null) {
            Console.WriteLine("[HazardHandler] ERROR: Player or Timer not initialized.");
            return;
        }

        // Using factory to create hazard effects
        var dummyPosition = new Vector2(0, 0);  // Position is irrelevant for effect
        var hazardEntity = hazardFactory.CreateHazard(evt.Type, dummyPosition);

        hazardEntity.Effect.Apply(Player, Timer);

    }
}