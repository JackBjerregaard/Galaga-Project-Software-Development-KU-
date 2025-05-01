namespace BreakoutTests.LevelLoadingTests;

using System.IO;
using Breakout.Blocks.Types;
using Breakout.Blocks;
using NUnit.Framework;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using System.Numerics;

[TestFixture]
public class BlockFactoryTests {

    [Test]
    public void BlockFactory_CreatesIndestructibleBlock() {
        var factory = new BlockFactory();
        var shape = new StationaryShape(new Vector2(0,0), new Vector2(0.1f, 0.1f));
        string imagePath = "BreakoutTests.Assets.Images.teal-block.png";
        var block = factory.CreateBlock(shape, imagePath, "Unbreakable");

        Assert.That(block, Is.TypeOf<UnbreakableBlock>());
    }


}
