namespace Breakout.Blocks;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public interface IBlockFactory {
    Block CreateBlock(Shape shape, string imageName, string type);
}