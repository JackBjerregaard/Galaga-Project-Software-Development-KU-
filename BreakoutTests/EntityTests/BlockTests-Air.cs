namespace BreakoutTests.EntityTests;

using System.Numerics;
using Breakout.Blocks;
using Breakout.Entities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

public class TestsBlock {
    private Block testBlock;

    [SetUp]
    public void SetUp() {
        var shape = new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(0.1f, 0.1f));
        var image = new NoImage();
        testBlock = new Block(shape, image, health: 1, value: 100);
    }

    [Test]
    // Testing that block is a DIKUArcade entity
    public void TestBlockIsEntity() {
        Assert.That(testBlock, Is.InstanceOf<Entity>(), "Block should be a DIKUArcade entity");
    }

    [Test]
    // Testing for initial health
    public void TestInitialHealth() {

        Assert.That(testBlock.Health, Is.EqualTo(1));
    }

    [Test]
    // Testing for initial value
    public void TestInitialValue() {

        Assert.That(testBlock.Value, Is.EqualTo(100));
    }

    [Test]
    // Testing for getting hit and losing health
    public void TestDecreasesHealth() {

        Assert.That(testBlock.Health, Is.EqualTo(1));
        testBlock.Hit();

        Assert.That(testBlock.Health, Is.EqualTo(0));
    }

    [Test]
    // Testing for getting hit but not going negative
    public void TestHealthDoesGoNegative() {
        testBlock.Hit();
        testBlock.Hit();
        testBlock.Hit();

        Assert.GreaterOrEqual(testBlock.Health, 0);
    }

    [Test]
    // Testing for getting for its destroyed when reaching 0 health
    public void TestBlockDestroyed() {
        var blockContainer = new EntityContainer<Block>();
        blockContainer.AddEntity(testBlock);

        Assert.That(testBlock.IsDeleted, Is.False);

        testBlock.Hit();

        Assert.That(testBlock.IsDeleted, Is.True);
    }
}