namespace Breakout.Handlers;

using Breakout.Events;

public class HazardHandler {

    public static void HandleHazardCollected(HazardCollectedEvent evt) {
        Console.WriteLine($"[HazardHandler] Hazard triggered: {evt.Type}");
    }
}