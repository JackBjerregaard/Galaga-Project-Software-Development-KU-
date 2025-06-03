namespace Breakout.GameComponents.Hazards;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

/// <summary>
/// A game entity with a visual component and a collectible hazard effect.
/// </summary>
public class HazardEntity : Entity {
    /// <summary>
    /// The effect triggered when collected.
    /// </summary>
    public IHazardEffect Effect {
        get;
    }

    /// <summary>
    /// Initializes the entity with shape, image, and effect.
    /// </summary>
    public HazardEntity(StationaryShape shape, IBaseImage image, IHazardEffect effect)
        : base(shape, image) {
        this.Effect = effect;
    }
}