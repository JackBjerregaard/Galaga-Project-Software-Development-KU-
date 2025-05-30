namespace BreakoutTests.PointsTests;

using System.Numerics;
using System.Reflection;
using Breakout;
using Breakout.Blocks;
using Breakout.Events;
using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

/// <summary>
/// Unit tests for the <see cref="PointsManager"/> class,
/// verifying correct behavior for awarding, resetting, and managing points.
/// </summary>

[TestFixture]
public class PointsManagerTests {
    private PointsManager pointsManager;
    private PointsDisplay pointsDisplay;
    private Block testBlock;

    [SetUp]
    public void SetUp() {
        BreakoutBus.ResetBus();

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

        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(-10));

        var ex = Assert.Throws<TargetInvocationException>(() => {
            BreakoutBus.GetBus().ProcessEvents();
        });

        Assert.That(ex.InnerException, Is.TypeOf<InvalidOperationException>());
        Assert.That(ex.InnerException.Message, Is.EqualTo("Failed to add points"));
    }

    [Test]
    // Testing that you get points when destroying a block
    public void TestPointsAreAwarded() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(testBlock.Value));
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(100));
    }

    [Test]
    // Testing that points get awarded correctly
    public void AddPoints_AddsCorrectly() {
        var pointM = new PointsManager();
        Assert.That(pointM.TotalPoints, Is.EqualTo(0));

        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(100));
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointM.TotalPoints, Is.EqualTo(100));
    }

    [Test]
    // Testing that Reset() method for resetting points works
    public void Test_ResetPoints() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(100));
        BreakoutBus.GetBus().ProcessEvents();
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(100));

        BreakoutBus.GetBus().RegisterEvent(new ResetPointsEvent());
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
    }

    [Test]
    // Testing for when multiple blocks are destroyed the points accumulate correctly
    public void Test_MultipleBlocksPointsAwarded() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(testBlock.Value));
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(testBlock.Value));

        var block2 = new Block(new Shape(), new NoImage(), 1, 200);
        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(block2.Value));
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(300));
    }

    [Test]
    // Testing for the case of blocks with a value of 0
    public void Test_NoPointsForZeroValueBlock() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        var block = new Block(new Shape(), new NoImage(), 1, 0);
        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(block.Value));
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
    }

    [Test]
    // Testing for adding with a very large value
    public void Test_AddLargePoints() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(int.MaxValue));
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(int.MaxValue));
    }

    [Test]
    // Testing multiple reset events
    public void Test_MultipleResets() {
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));

        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(100));
        BreakoutBus.GetBus().ProcessEvents();
        BreakoutBus.GetBus().RegisterEvent(new ResetPointsEvent());
        BreakoutBus.GetBus().RegisterEvent(new ResetPointsEvent());
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
    }

    [Test]
    // Testing that unsubscribe actually stops event handeling
    public void Test_UnsubscribeStopsHandlingEvents() {
        pointsManager.Unsubscribe();

        BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(100));
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
    }

    [Test]
    // Testing for many add events in a row
    public void Test_ManyAdditions() {
        for (int i = 0; i < 1000; i++) {
            BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(10));
        }
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(pointsManager.TotalPoints, Is.EqualTo(10000));
    }
}
