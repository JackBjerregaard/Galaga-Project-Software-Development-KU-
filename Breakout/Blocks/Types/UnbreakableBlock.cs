namespace Breakout.Blocks.Types;

using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class UnbreakableBlock : Block {
    public UnbreakableBlock(Shape shape, IBaseImage image)
        : base(shape, image, health: int.MaxValue, value: 0) {
    }

    public override void Hit(PointsManager points) {
    }
}