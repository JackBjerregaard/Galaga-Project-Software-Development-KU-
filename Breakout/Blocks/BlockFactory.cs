namespace Breakout.Blocks;

using Breakout.Blocks.Types;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class BlockFactory : IBlockFactory {
    public Block CreateBlock(Shape shape, string imageName, string type) {
        string imagePath = $"Breakout.Assets.Images.{imageName}";
        var image = new Image(imagePath);
        var damagedImage = new Image($"Breakout.Assets.Images.{imageName.Replace(".png", "-damaged.png")}");

        switch (type) {
            case "Unbreakable":
                return new IndestructibleBlock(shape, image);
            case "Hardened":
                return new HardenedBlock(shape, image, damagedImage);
            case "Damaged":
                return new DamagedBlock(shape, damagedImage);
            default:
                return new Block(shape, image, 1, 100);
        }
    }
}