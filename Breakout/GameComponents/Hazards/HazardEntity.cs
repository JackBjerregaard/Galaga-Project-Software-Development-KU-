namespace Breakout.GameComponents.Hazards;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class HazardEntity : Entity {
    public IHazardEffect Effect {
        get;
    }

    public HazardEntity(StationaryShape shape, IBaseImage image, IHazardEffect effect)
        : base(shape, image) {
        this.Effect = effect;
    }
}