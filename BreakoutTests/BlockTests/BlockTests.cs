namespace BreakoutTests.BlockTests;

using System.Numerics;
using Breakout;
using Breakout.Blocks;
using Breakout.Blocks.Types;
using Breakout.Entities;
using Breakout.Events;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

public class BlockTests {
    private Block normalBlock;
    private HardenedBlock hardenedBlock;
    private UnbreakableBlock unbreakableBlock;
    private Image image;
    private Image damagedImage;

    [SetUp]
    public void SetUp() {
        var shape = new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(0.1f, 0.1f));
        //var image = new NoImage();

        string imagePath = "BreakoutTests.Assets.Images.teal-block.png";
        string damagedImagePath = imagePath.Replace(".png", "-damaged.png");
        image = new Image(imagePath);
        damagedImage = new Image(damagedImagePath);

        normalBlock = new Block(shape, image, health: 1, value: 100);
        hardenedBlock = new HardenedBlock(shape, image, damagedImage);
        unbreakableBlock = new UnbreakableBlock(shape, image);
    }

    [Test]
    // Testing that block is a DIKUArcade entity
    public void normalBlockIsEntity() {
        Assert.That(normalBlock, Is.InstanceOf<Entity>(), "Block should be a DIKUArcade entity");
    }

    [Test]
    // Testing for initial health
    public void TestInitialHealth() {

        Assert.That(normalBlock.Health, Is.EqualTo(1));
    }

    [Test]
    // Testing for initial value
    public void TestInitialValue() {

        Assert.That(normalBlock.Value, Is.EqualTo(100));
    }

    [Test]
    // Testing for getting hit and losing health
    public void TestDecreasesHealth() {

        Assert.That(normalBlock.Health, Is.EqualTo(1));
        normalBlock.Hit();


        Assert.That(normalBlock.Health, Is.EqualTo(0));
    }

    [Test]
    // Testing for getting hit but not going negative
    public void TestHealthDoesGoNegative() {
        normalBlock.Hit();
        normalBlock.Hit();
        normalBlock.Hit();

        Assert.GreaterOrEqual(normalBlock.Health, 0);
    }

    [Test]
    // Testing for getting for its destroyed when reaching 0 health
    public void normalBlockDestroyed() {
        var blockContainer = new EntityContainer<Block>();
        blockContainer.AddEntity(normalBlock);

        Assert.That(normalBlock.IsDeleted, Is.False);

        normalBlock.Hit();

        Assert.That(normalBlock.IsDeleted, Is.True);
    }

    [Test]
    public void HardenedBlock_ChangesImageAfterFirstHit() {
        Assert.That(hardenedBlock.Image, Is.EqualTo(image));
        hardenedBlock.Hit();
        Assert.That(hardenedBlock.Image, Is.EqualTo(damagedImage));
    }

    [Test]
    public void HardenedBlock_DeletesAfterSecondHit() {
        Assert.That(hardenedBlock.IsDeleted(), Is.False);

        hardenedBlock.Hit();
        Assert.That(hardenedBlock.IsDeleted(), Is.False);

        hardenedBlock.Hit();
        Assert.That(hardenedBlock.IsDeleted(), Is.True);
    }

    [Test]
    public void UnbreakableBlock_HealthStaysMax() {
        unbreakableBlock.Hit();
        Assert.That(unbreakableBlock.Health, Is.EqualTo(int.MaxValue));
    }

    [Test]
    public void Block_SpawnsHazard_OnDestruction() {
        // Arrange
        var shape = new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(0.1f, 0.1f));
        var block = new Block(shape, image, health: 1, value: 100);

        HazardSpawnEvent? receivedEvent = null;
        BreakoutBus.GetBus().Subscribe<HazardSpawnEvent>(evt => {
            receivedEvent = evt;
        });

        // Act
        for (int i = 0; i < 50 && receivedEvent == null; i++) {
            block = new Block(shape, image, health: 1, value: 100); // reset block
            block.Hit();
        }
        BreakoutBus.GetBus().ProcessEvents();

        // Assert
        Assert.That(receivedEvent, Is.Not.Null, "Expected a HazardSpawnEvent to be fired");
    }

    [Test]
    public void PowerUpBlock_SpawnsPowerUp_OnDestruction() {
        var shape = new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(0.1f, 0.1f));
        var block = new PowerUpBlock(shape, image);

        PowerUpSpawnEvent? receivedEvent = null;
        BreakoutBus.GetBus().Subscribe<PowerUpSpawnEvent>(evt => {
            receivedEvent = evt;
        });

        block.Hit(); // Registers event

        BreakoutBus.GetBus().ProcessEvents(); // Delivers event

        Assert.That(receivedEvent, Is.Not.Null, "Expected a PowerUpSpawnEvent to be fired");
    }
}