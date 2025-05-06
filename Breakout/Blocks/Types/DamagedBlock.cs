namespace Breakout.Blocks.Types;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class DamagedBlock : Block {
    public DamagedBlock(Shape shape, IBaseImage image)
        : base(shape, image, health: 1, value: 0) {
    }


}