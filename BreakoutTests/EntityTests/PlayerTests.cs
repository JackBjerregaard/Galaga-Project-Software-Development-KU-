namespace BreakoutTests.EntityTests;

using System.Numerics;
using Breakout.Entities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Input;
using NUnit.Framework;

/// <summary>
/// Unit tests for the <see cref="Player"/> class, verifying player behavior, movement, boundaries,
/// input handling, and properties such as speed multiplier and shape.
/// </summary>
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

        Assert.That(startX, Is.EqualTo(0.0f));

        testPlayer3.SetMoveLeft(true);
        testPlayer3.Move();

        Assert.That(testPlayer3.GetPosition().X, Is.EqualTo(startX));
    }

    [Test]
    // Testing for moving right at boundary
    public void RightBoundaryTest() {
        var startX = testPlayer2.GetPosition().X;

        Assert.That(startX, Is.EqualTo(0.87f));

        testPlayer2.SetMoveRight(true);
        testPlayer2.Move();

        Assert.That(testPlayer2.GetPosition().X, Is.EqualTo(startX));
    }

    [Test]
    // Testing for stuttering at the left edge of the screen
    public void NoStutterLeftEdge() {
        var startX = testPlayer3.GetPosition().X;

        Assert.That(startX, Is.EqualTo(0.0f));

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

        Assert.That(startX, Is.EqualTo(0.87f));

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
        Assert.That(testPlayer.Shape, Is.Not.Null);
       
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
    [Test]
    // Testing to verify that speedMultiplier increases movement speed
    public void SpeedMultiplierAffectsVelocity() {
        testPlayer.SetMoveRight(true);
        testPlayer.SpeedScalar = 2.0f;
        var initialX = testPlayer.GetPosition().X;

        Assert.That(initialX, Is.EqualTo(0.435f));
        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(2.0f));

        testPlayer.Move();
        var movedX = testPlayer.GetPosition().X;

        Assert.That(movedX, Is.GreaterThan(initialX + 0.015f - 0.001f), "Speed multiplier not applied properly");
    }
    [Test]
    // Testing that calling ResetSpeedMultiplier resets the multiplier to 1.0
    public void ResetSpeedMultiplierWorks() {
        testPlayer.SpeedScalar = 3.0f;

        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(3.0f));

        testPlayer.ResetSpeedMultiplier();

        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(1.0f), "Speed multiplier not reset properly");
    }

    [Test]
    // Testing that moving left and right at the same time results in no movement
    public void SimultaneousLeftAndRight() {
        var startX = testPlayer.GetPosition().X;

        Assert.That(startX, Is.EqualTo(0.435f));

        testPlayer.SetMoveLeft(true);
        testPlayer.SetMoveRight(true);
        testPlayer.Move();

        Assert.That(testPlayer.GetPosition().X, Is.EqualTo(startX), "Player should not move when both directions are active");
    }

    [Test]
    // Testing that KeyHandler responds to Right key press and moves the player
    public void KeyHandlerMovesPlayerRight() {
        var startX = testPlayer.GetPosition().X;

        Assert.That(startX, Is.EqualTo(0.435f));

        testPlayer.KeyHandler(KeyboardAction.KeyPress, KeyboardKey.Right);
        testPlayer.Move();

        Assert.That(testPlayer.GetPosition().X, Is.GreaterThan(startX));
    }

    [Test]
    // Testing that KeyHandler responds to Left key press and moves the player
    public void KeyHandlerMovesPlayerLeft() {
        var startX = testPlayer.GetPosition().X;

        Assert.That(startX, Is.EqualTo(0.435f));

        testPlayer.KeyHandler(KeyboardAction.KeyPress, KeyboardKey.Left);
        testPlayer.Move();

        Assert.That(testPlayer.GetPosition().X, Is.LessThan(startX));
    }

    [Test]
    // Testing that releasing a movement key stops the player's movement
    public void KeyReleaseStopsMovement() {
        var initialX = testPlayer.GetPosition().X;

        Assert.That(initialX, Is.EqualTo(0.435f));

        testPlayer.SetMoveRight(true);
        testPlayer.Move();
        var afterMoveX = testPlayer.GetPosition().X;

        Assert.That(afterMoveX, Is.GreaterThan(initialX), "Player did not move after pressing right");

        testPlayer.SetMoveRight(false);
        testPlayer.Move();
        var afterReleaseX = testPlayer.GetPosition().X;

        Assert.That(afterMoveX, Is.EqualTo(afterReleaseX), "Player continued moving after key release");
    }

    [Test]
    // Testing the simulation of the player relesing the Left arrow key after having moved left
    public void KeyHandler_ReleasesLeftKey_StopsLeftMovement() {
        testPlayer.SetMoveLeft(true); // start moving
        var posBefore = testPlayer.GetPosition().X;

        Assert.That(posBefore, Is.EqualTo(0.435f));

        testPlayer.KeyHandler(KeyboardAction.KeyRelease, KeyboardKey.Left);
        testPlayer.Move();

        var posAfter = testPlayer.GetPosition().X;
        Assert.That(posAfter, Is.EqualTo(posBefore), "Player should stop moving left after key release");
    }

    [Test]
    // Testing the simulation of the player relesing the Right arrow key after having moved left
    public void KeyHandler_ReleasesRightKey_StopsRightMovement() {
        testPlayer.SetMoveRight(true); // start moving
        var posBefore = testPlayer.GetPosition().X;

        Assert.That(posBefore, Is.EqualTo(0.435f));

        testPlayer.KeyHandler(KeyboardAction.KeyRelease, KeyboardKey.Right);
        testPlayer.Move();

        var posAfter = testPlayer.GetPosition().X;
        Assert.That(posAfter, Is.EqualTo(posBefore), "Player should stop moving right after key release");
    }
}