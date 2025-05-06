namespace BreakoutTests.PointsTests;

using System.Numerics;
using Breakout.Blocks;
using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

[TestFixture]
public class PointsManagerTests {
    private PointsManager pointsManager;
    private PointsDisplay pointsDisplay;
    private Block testBlock;

    [SetUp]
    public void SetUp() {
        pointsManager = new PointsManager();
        
        var shape = new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(0.1f, 0.1f));
        var image = new NoImage();
        pointsDisplay = new PointsDisplay(pointsManager,  image, shape);
        testBlock = new Block(shape, image, health: 1, value: 100);
    }

    [Test]
    // Testing that you can not have negative points
    public void Test_NoNegativePoints() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        Assert.Throws<ArgumentException>(() => pointsManager.AddPoints(-10));
    }

    [Test]
    // Testing that you get points when destroying a block
    public void TestPointsAreAwarded() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        pointsManager.AddPoints(testBlock.Value);

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(100));
    }

    [Test]
    // Testing that points get awarded correctly
    public void AddPoints_AddsCorrectly() {
        var pointM = new PointsManager();
        Assert.That(pointM.TotalPoints, Is.EqualTo(0));

        pointM.AddPoints(100);
        Assert.That(pointM.TotalPoints, Is.EqualTo(100));
    }

    [Test]
    // Testing that Reset() method for resetting points works
    public void Test_ResetPoints() {
        pointsManager.AddPoints(100);
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(100));

        pointsManager.Reset();
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
    }

    [Test]
    // Testing for when multiple blocks are destroyed the points accumulate correctly
    public void Test_MultipleBlocksPointsAwarded() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
        pointsManager.AddPoints(testBlock.Value);

        var block2 = new Block(new Shape(), new NoImage(), 1, 200);
        pointsManager.AddPoints(block2.Value);

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(300));
    }

    [Test]
    // Testing for the case of blocks with a value of 0
    public void Test_NoPointsForZeroValueBlock() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
        var block = new Block(new Shape(), new NoImage(), 1, 0);

        pointsManager.AddPoints(block.Value);
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
    }

    [Test]
    // Testing for adding with a very large value
    public void Test_AddLargePoints() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        pointsManager.AddPoints(int.MaxValue);
        
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(int.MaxValue));
    }
}
namespace BreakoutTests.PointsTests;

using System.Numerics;
using Breakout.Blocks;
using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

[TestFixture]
public class PointsManagerTests {
    private PointsManager pointsManager;
    private PointsDisplay pointsDisplay;
    private Block testBlock;

    [SetUp]
    public void SetUp() {
        pointsManager = new PointsManager();

        var shape = new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(0.1f, 0.1f));
        var image = new NoImage();
        pointsDisplay = new PointsDisplay(pointsManager, image, shape);
        testBlock = new Block(shape, image, health: 1, value: 100);
    }

    [Test]
    // Testing that you can not have negative points
    public void Test_NoNegativePoints() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        Assert.Throws<ArgumentException>(() => pointsManager.AddPoints(-10));
    }

    [Test]
    // Testing that you get points when destroying a block
    public void TestPointsAreAwarded() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        pointsManager.AddPoints(testBlock.Value);

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(100));
    }

    [Test]
    // Testing that points get awarded correctly
    public void AddPoints_AddsCorrectly() {
        var pointM = new PointsManager();
        Assert.That(pointM.TotalPoints, Is.EqualTo(0));

        pointM.AddPoints(100);
        Assert.That(pointM.TotalPoints, Is.EqualTo(100));
    }

    [Test]
    // Testing that Reset() method for resetting points works
    public void Test_ResetPoints() {
        pointsManager.AddPoints(100);
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(100));

        pointsManager.Reset();
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
    }

    [Test]
    // Testing for when multiple blocks are destroyed the points accumulate correctly
    public void Test_MultipleBlocksPointsAwarded() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
        pointsManager.AddPoints(testBlock.Value);

        var block2 = new Block(new Shape(), new NoImage(), 1, 200);
        pointsManager.AddPoints(block2.Value);

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(300));
    }

    [Test]
    // Testing for the case of blocks with a value of 0
    public void Test_NoPointsForZeroValueBlock() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
        var block = new Block(new Shape(), new NoImage(), 1, 0);

        pointsManager.AddPoints(block.Value);
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
    }

    [Test]
    // Testing for adding with a very large value
    public void Test_AddLargePoints() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        pointsManager.AddPoints(int.MaxValue);

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(int.MaxValue));
    }
}