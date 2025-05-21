namespace Breakout.GameComponents.PowerUps;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class PowerUpEntity : Entity {
    public IPowerUp Effect {
        get;
    }

    public PowerUpEntity(StationaryShape shape, IBaseImage image, IPowerUp effect) : base(shape, image) {
        this.Effect = effect; 
    }
}