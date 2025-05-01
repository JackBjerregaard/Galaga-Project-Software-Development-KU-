namespace Breakout.Blocks.Types;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class IndestructibleBlock : Block {
    public IndestructibleBlock(Shape shape, IBaseImage image)
        : base(shape, image, health: int.MaxValue, value: 0) {
    }

    public override void Hit() {
        // Do nothing — indestructible
    }
}