namespace BreakoutTests.LevelLoadingTests;

using System.IO;
using System.Linq;
using System.Numerics;
using Breakout.Blocks;
using Breakout.Blocks.Types;
using Breakout.LevelLoader;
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

        string imagePath = "BreakoutTests.Assets.Images.teal-block.png";
        string damagedImagePath = imagePath.Replace(".png", "-damaged.png");
        image = new Image(imagePath);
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
    public void BlockFactory_HandlesNullTypeAsFallback() {
        var block = factory.CreateBlock(shape, image, damagedImage, null);
        Assert.That(block, Is.TypeOf<Block>());
    }

    [Test]
    public void Place_IgnoresInvalidImagePaths_AndDoesNotThrow() {
        var map = new[] { new[] { 'x' } };
        var metadata = new Dictionary<string, string> { { "Normal", "x" } };
        var legend = new Dictionary<char, string> { { 'x', "nonexistent.png" } };
        var level = new Level(map, metadata, legend);

        var container = BlocksPlacer.Place(level);

        Assert.That(container.CountEntities(), Is.EqualTo(0));
    }
}