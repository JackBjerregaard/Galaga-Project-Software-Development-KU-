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
    private Image image;
    private Image damagedImage;

    [SetUp]
    public void SetUp() {
        factory = new BlockFactory();
        shape = new StationaryShape(new Vector2(0, 0), new Vector2(0.1f, 0.1f));

        var assembly = typeof(BlockFactoryTests).Assembly;

        var imagePath = assembly.GetManifestResourceNames()
            .FirstOrDefault(name => name.EndsWith("teal-block.png"))
            ?? throw new FileNotFoundException("teal-block.png not found");

        image = new Image(imagePath);
        string damagedImagePath = imagePath.Replace(".png", "-damaged.png");
        damagedImage = new Image(damagedImagePath);
    }

    [Test]
    public void BlockFactory_CreatesUnbreakableBlock() {
        var block = factory.CreateBlock(shape, image, damagedImage, "Unbreakable");
        Assert.That(block, Is.TypeOf<UnbreakableBlock>());
    }

    [Test]
    public void BlockFactory_CreatesHardenedBlock() {
        var block = factory.CreateBlock(shape, image, damagedImage, "Hardened");
        Assert.That(block, Is.TypeOf<HardenedBlock>());
    }

    [Test]
    public void BlockFactory_CreatesNormalBlock_AsFallback() {
        var block = factory.CreateBlock(shape, image, damagedImage, "UnknownType");
        Assert.That(block, Is.TypeOf<Block>());
    }
[Test]
public void Image_CreatesSuccessfully_FromEmbeddedResource() {
    Assert.That(image, Is.TypeOf<Image>());
    }
}