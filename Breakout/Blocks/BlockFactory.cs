namespace Breakout.Blocks;

using Breakout.Blocks.Types;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class BlockFactory : IBlockFactory {
    public Block CreateBlock(Shape shape, Image image, Image damagedImage, string? type) {
        switch (type) {
            case "Unbreakable":
                return new UnbreakableBlock(shape, image);
            case "Hardened":
                return new HardenedBlock(shape, image, damagedImage);
            case "PowerUp":
                return new PowerUpBlock(shape, image);
            default:
                return new Block(shape, image, 1, 100);
        }
    }
}