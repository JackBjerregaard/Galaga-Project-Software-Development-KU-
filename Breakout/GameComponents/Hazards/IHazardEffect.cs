namespace Breakout.GameComponents.Hazards;

using Breakout.Entities;
using DIKUArcade.Timers;
/// <summary>
/// Defines a strategy for applying a hazard effect to the player.
/// </summary>
public interface IHazardEffect {
    /// <summary>
    /// Applies the hazard effect to the specified player using the given timer.
    /// </summary>
    /// <param name="player">The player affected by the hazard.</param>
    /// <param name="timer">The game timer for scheduling timed events.</param>
    void Apply(Player player, GameTimer timer);
}