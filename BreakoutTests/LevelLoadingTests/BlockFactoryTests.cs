namespace BreakoutTests.LevelLoadingTests;

using System.IO;
using System.Linq;
using System.Numerics;
using Breakout.Blocks;
using Breakout.Blocks.Types;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

[TestFixture]
public class BlockFactoryTests {
    private IBlockFactory factory;
    private StationaryShape shape;
    private string imagePath;

    [SetUp]
    public void SetUp() {
        factory = new BlockFactory();
        shape = new StationaryShape(new Vector2(0, 0), new Vector2(0.1f, 0.1f));

        var assembly = typeof(BlockFactoryTests).Assembly;

        imagePath = "BreakoutTests.Assets.teal-block.png";
    }

/*     [Test]
    public void BlockFactory_CreatesUnbreakableBlock() {
        var block = factory.CreateBlock(shape, imagePath, "Unbreakable");
        Assert.That(block, Is.TypeOf<UnbreakableBlock>());
    }

    [Test]
    public void BlockFactory_CreatesHardenedBlock() {
        var block = factory.CreateBlock(shape, imagePath, "Hardened");
        Assert.That(block, Is.TypeOf<HardenedBlock>());
    }

    [Test]
    public void BlockFactory_CreatesNormalBlock_AsFallback() {
        var block = factory.CreateBlock(shape, imagePath, "UnknownType");
        Assert.That(block, Is.TypeOf<Block>());
    } */
[Test]
public void Image_CreatesSuccessfully_FromEmbeddedResource() {
    var assembly = typeof(BlockFactoryTests).Assembly;

    var resourceName = assembly.GetManifestResourceNames()
        .FirstOrDefault(name => name.EndsWith("teal-block.png"))
        ?? throw new FileNotFoundException("teal-block.png not found");

    var image = new Image(resourceName);

    Assert.That(image, Is.TypeOf<Image>());
}
}