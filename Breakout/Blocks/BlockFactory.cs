namespace Breakout.Blocks;

using Breakout.Blocks.Types;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class BlockFactory : IBlockFactory {
    public Block CreateBlock(Shape shape, string imagePath, string type) {
        var image = new Image(imagePath);
        var damagedImage = new Image(imagePath.Replace(".png", "-damaged.png"));

        switch (type) {
            case "Unbreakable":
                return new UnbreakableBlock(shape, image);
            case "Hardened":
                return new HardenedBlock(shape, image, damagedImage);
            case "Damaged":
                return new DamagedBlock(shape, damagedImage);
            default:
                return new Block(shape, image, 1, 100);
        }
    }
}