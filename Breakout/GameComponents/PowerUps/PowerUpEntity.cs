namespace Breakout.GameComponents.PowerUps;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class PowerUpEntity : Entity {
    public IEffect Effect {
        get;
    }

    public PowerUpEntity(StationaryShape shape, IBaseImage image, IEffect effect)
        : base(shape, image) {
        this.Effect = effect;
    }
}