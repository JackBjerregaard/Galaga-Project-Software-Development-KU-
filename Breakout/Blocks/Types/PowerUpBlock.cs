namespace Breakout.Blocks.Types;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using Breakout.Events;

public class PowerUpBlock : Block {

    public PowerUpBlock(Shape shape, IBaseImage image) : base(shape, image, health: 1, value: 200) {
    }

    public override void Hit() {
        if (Health > 0) {
            Health--;
            if (Health <= 0) {
                BreakoutBus.GetBus().RegisterEvent(new PowerUpSpawnEvent(Shape.Position, "SplitPowerUp"));
                BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(Value));
                DeleteEntity();
            }
        }
    }
}