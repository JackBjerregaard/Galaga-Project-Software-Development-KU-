namespace Breakout.GameComponents.Hazards;

using System.Numerics;
/// <summary>
/// Interface for a factory that creates hazard entities based on type.
/// </summary>
public interface IHazardFactory {
    /// <summary>
    /// Creates a hazard entity of the given effect type at the specified position.
    /// </summary>
    /// <param name="effectType">The type identifier for the hazard effect.</param>
    /// <param name="position">The spawn position of the hazard.</param>
    /// <returns>A new hazard entity.</returns>
    HazardEntity CreateHazard(string effectType, Vector2 position);
}