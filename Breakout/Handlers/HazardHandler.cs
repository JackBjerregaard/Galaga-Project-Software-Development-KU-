namespace Breakout.Handlers;

using System.Numerics;
using Breakout.Entities;
using Breakout.Events;
using Breakout.GameComponents.Hazards;
using Breakout.Timers;

/// <summary>
/// Static handler for hazard collection events.
/// Applies the correct hazard effect to the player.
/// </summary>
public static class HazardHandler {
    private static readonly HazardFactory hazardFactory = new HazardFactory();

    /// <summary>
    /// The player affected by hazard effects.
    /// </summary>
    public static Player? Player {
        get; set;
    }

    /// <summary>
    /// The level timer used for timed hazard effects.
    /// </summary>
    public static LevelTimer? Timer {
        get; set;
    }

    /// <summary>
    /// Handles a collected hazard by creating the corresponding effect and applying it to the player.
    /// </summary>
    /// <param name="evt">The hazard collection event.</param>
    public static void HandleHazardCollected(HazardCollectedEvent evt) {
        if (Player == null || Timer == null) {
            throw new InvalidOperationException("Player or Timer is not initialized. Cannot apply hazard effect.");
        }

        // Using factory to create hazard effects
        var dummyPosition = new Vector2(0, 0);  // Position is irrelevant for effect
        var hazardEntity = hazardFactory.CreateHazard(evt.Type, dummyPosition);

        hazardEntity.Effect.Apply(Player, Timer);

    }
}