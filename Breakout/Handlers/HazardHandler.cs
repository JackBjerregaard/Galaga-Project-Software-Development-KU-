namespace Breakout.Handlers;

using Breakout.Events;
using Breakout.GameComponents.Hazards;
using System.Numerics;
using Breakout.Entities;
using DIKUArcade.Timers;

public class HazardHandler {
    private static readonly HazardFactory hazardFactory = new HazardFactory();

    public static Player Player {get; set;}
    public static GameTimer Timer {get; set;}

    public static void HandleHazardCollected(HazardCollectedEvent evt) {
        Console.WriteLine($"[HazardHandler] Hazard triggered: {evt.Type}");

        // Using factory to create hazard effects
        var dummyPosition = new Vector2(0, 0);  // Position is irrelevant for effect
        var hazardEntity = hazardFactory.CreateHazard(evt.Type, dummyPosition);

        hazardEntity.Effect.Apply(Player, Timer);
        
    }
}