namespace BreakoutTests.EntityTests;

using System.Numerics;
using Breakout.Entities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;


public class TestsPlayer {
    private Player testPlayer;
    private Player testPlayer2;
    private Player testPlayer3;

    [SetUp]
    public void Setup() {
        testPlayer = new Player(
            new DynamicShape(new Vector2(0.435f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage());

        testPlayer2 = new Player(
            new DynamicShape(new Vector2(0.87f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage());

        testPlayer3 = new Player(
            new DynamicShape(new Vector2(0.0f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage());
    }

    [Test]
    // Testing for player starting in the horizontal center of screen
    public void PlayerStartsCentered() {
        Assert.That(testPlayer.GetPosition().X, Is.EqualTo(0.435f));
    }

    [Test]
    // Testing for moving left should be possible
    public void MoveLeftTest() {
        Assert.That(testPlayer.GetPosition().X, Is.EqualTo(0.435f));

        testPlayer.SetMoveLeft(true);
        testPlayer.Move();

        Assert.That(testPlayer.GetPosition().X, Is.LessThan(0.435f));
    }
    [Test]
    // Testing for moving right should be possible
    public void MoveRightTest() {
        Assert.That(testPlayer.GetPosition().X, Is.EqualTo(0.435f));

        testPlayer.SetMoveRight(true);
        testPlayer.Move();

        Assert.That(testPlayer.GetPosition().X, Is.GreaterThan(0.435f));
    }

    [Test]
    // Testing for moving left at boundary
    public void LeftBoundaryTest() {
        var startX = testPlayer3.GetPosition().X;
        testPlayer3.SetMoveLeft(true);
        testPlayer3.Move();

        Assert.That(testPlayer3.GetPosition().X, Is.EqualTo(startX));
    }

    [Test]
    // Testing for moving right at boundary
    public void RightBoundaryTest() {
        var startX = testPlayer2.GetPosition().X;
        testPlayer2.SetMoveRight(true);
        testPlayer2.Move();

        Assert.That(testPlayer2.GetPosition().X, Is.EqualTo(startX));
    }

    [Test]
    // Testing for stuttering at the left edge of the screen
    public void NoStutterLeftEdge() {
        var startX = testPlayer3.GetPosition().X;

        testPlayer3.SetMoveLeft(true);

        for (int i = 0; i < 10; i++) {
            testPlayer3.Move();
            Assert.That(testPlayer3.GetPosition().X, Is.EqualTo(startX),
                                                $"Player stuttered on frame {i}");
        }
    }

    [Test]
    // Testing for stuttering at the right edge of the screen
    public void NoStutterRightEdge() {
        var startX = testPlayer2.GetPosition().X;

        testPlayer2.SetMoveRight(true);

        for (int i = 0; i < 10; i++) {
            testPlayer2.Move();
            Assert.That(testPlayer2.GetPosition().X, Is.EqualTo(startX),
                                                $"Player stuttered on frame {i}");
        }
    }

    [Test]
    // Testing to verify that the player is a DIKUArcade Entity
    public void PlayerIsEntity() {

        Assert.IsInstanceOf<Entity>(testPlayer, "Player is not an instance of DIKUArcade Entity");
    }

    [Test]
    // Testing to verify that player is a rectangular shape
    public void PlayerIsRectangularShape() {
        var shape = testPlayer.Shape;

        Assert.IsInstanceOf<DynamicShape>(shape, "Player shape is not a dynamic shape");
        Assert.That(shape.Extent.X, Is.EqualTo(0.13f));
        Assert.That(shape.Extent.Y, Is.EqualTo(0.02f));
    }

    [Test]
    // Testing to verify that player exists bottom half of the screen
    public void PlayerStartsInBottomHalf() {
        var positionY = testPlayer.GetPosition().Y;

        Assert.That(positionY, Is.GreaterThanOrEqualTo(0.0f),
                                    "Player Y position is below the screen");
        Assert.That(positionY, Is.LessThanOrEqualTo(0.5f),
                                "Player Y position is above the bottom half of screen");
    }
}