namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public interface IBlockFactory {
    Block CreateBlock(Shape shape, Image image, Image damagedImage, string? type);
}