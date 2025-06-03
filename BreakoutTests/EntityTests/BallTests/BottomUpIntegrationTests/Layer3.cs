namespace BreakoutTests.EntityTests.BallTests.BottomUpIntegrationTests;
using System;
using System.Numerics;
using Breakout.Entities.Ball;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;
[TestFixture]
[Category("Layer III - Ball Unit Tests")]
public class BallUnitTests {
    private Ball ball;
    private DynamicShape ballShape;

    [SetUp]
    public void SetUp() {
        ballShape = new DynamicShape(new Vector2(0.5f, 0.1f), new Vector2(0.03f, 0.03f));
        ball = new Ball(ballShape, new NoImage());
    }

    [Test]
    public void Ball_Activate_SetsIsActiveTrue() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive initially");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity initially");

        // Act
        ball.Activate();

        // Assert
        Assert.That(ball.IsActive, Is.True, "Ball should be active after activation");
    }

    [Test]
    public void Ball_Deactivate_SetsIsActiveFalse() {
        // Arrange
        ball.Activate();
        // Precondition: Ball should be active before deactivation
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active before deactivation");

        // Act
        ball.Deactivate();

        // Assert
        Assert.That(ball.IsActive, Is.False, "Ball should be inactive after deactivation");
    }

    [Test]
    public void Ball_Move_WhenActive_MovesPosition() {
        // Arrange
        // Precondition: Ball starts inactive with zero velocity
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity");

        ball.Activate();
        ballShape.ChangeVelocity(new Vector2(0.01f, 0.01f));
        Vector2 startPosition = ballShape.Position;

        // Precondition: Ball should be active with non-zero velocity before moving
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active before moving");
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero), "Precondition: Ball should have velocity before moving");

        // Act
        ball.Move();

        // Assert
        Assert.That(ballShape.Position, Is.Not.EqualTo(startPosition), "Ball position should change when moving while active");
    }

    [Test]
    public void Ball_Move_WhenInactive_DoesNotMove() {
        // Arrange
        // Precondition: Ball should be inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        ballShape.ChangeVelocity(new Vector2(0.01f, 0.01f));
        Vector2 startPosition = ballShape.Position;

        // Precondition: Ball should be inactive with velocity set
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should remain inactive");
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero), "Precondition: Ball should have velocity set");

        // Act
        ball.Move();

        // Assert
        Assert.That(ballShape.Position, Is.EqualTo(startPosition), "Ball position should not change when moving while inactive");
    }

    [Test]
    public void Ball_Reset_RestoresInitialStateAndDeactivates() {
        // Arrange
        Vector2 originalPosition = ballShape.Position;

        // Precondition: Ball should start in known state
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should start with zero velocity");
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition), "Precondition: Ball should be at original position");

        // Modify ball state
        ball.Activate();
        ballShape.Position = new Vector2(0.8f, 0.8f);
        ballShape.ChangeVelocity(new Vector2(0.01f, 0.01f));

        // Precondition: Ball should be in modified state before reset
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active before reset");
        Assert.That(ballShape.Position, Is.Not.EqualTo(originalPosition), "Precondition: Ball should be at modified position before reset");
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero), "Precondition: Ball should have non-zero velocity before reset");

        // Act
        ball.Reset();

        // Assert
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition), "Ball should return to original position after reset");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Ball should have zero velocity after reset");
        Assert.That(ball.IsActive, Is.False, "Ball should be inactive after reset");
    }

    [Test]
    public void Ball_ChangeDirection_UpdatesVelocityWithCorrectSpeed() {
        // Arrange
        // Precondition: Ball should have zero velocity and known speed
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity initially");
        Assert.That(ball.Speed, Is.EqualTo(0.015f), "Precondition: Ball should have default speed");

        Vector2 newDirection = new Vector2(1.0f, 1.0f);
        float expectedSpeed = 0.015f;

        // Act
        ball.ChangeDirection(newDirection);

        // Assert
        Vector2 expectedVelocity = Vector2.Normalize(newDirection) * expectedSpeed;
        Assert.That(ballShape.Velocity.X, Is.EqualTo(expectedVelocity.X).Within(0.0001f), "Ball X velocity should match expected direction and speed");
        Assert.That(ballShape.Velocity.Y, Is.EqualTo(expectedVelocity.Y).Within(0.0001f), "Ball Y velocity should match expected direction and speed");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(expectedSpeed).Within(0.0001f), "Ball velocity magnitude should equal speed");
    }

    [Test]
    public void Ball_ChangeDirection_WithZeroVector_DoesNothing() {
        // Arrange
        // Precondition: Ball should have zero velocity
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity");

        // Act
        ball.ChangeDirection(Vector2.Zero);

        // Assert
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Ball velocity should remain zero when given zero direction");
    }

    [Test]
    public void Ball_ChangeSpeed_UpdatesSpeedProperty() {
        // Arrange
        // Precondition: Ball should have default speed and zero velocity
        Assert.That(ball.Speed, Is.EqualTo(0.015f), "Precondition: Ball should have default speed");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity");

        ball.Activate();
        ball.ChangeDirection(new Vector2(1.0f, 0.0f));

        // Precondition: Ball should be active with velocity set
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f), "Precondition: Ball should have initial speed velocity");

        float newSpeed = 0.025f;

        // Act
        ball.ChangeSpeed(newSpeed);

        // Assert
        Assert.That(ball.Speed, Is.EqualTo(newSpeed), "Ball speed property should be updated");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(newSpeed).Within(0.0001f), "Ball velocity magnitude should match new speed");
    }

    [Test]
    public void Ball_ChangeSpeed_WhenInactive_UpdatesSpeedOnly() {
        // Arrange
        // Precondition: Ball should be inactive with default speed and zero velocity
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");
        Assert.That(ball.Speed, Is.EqualTo(0.015f), "Precondition: Ball should have default speed");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity");

        float newSpeed = 0.025f;

        // Act
        ball.ChangeSpeed(newSpeed);

        // Assert
        Assert.That(ball.Speed, Is.EqualTo(newSpeed), "Ball speed property should be updated even when inactive");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Ball velocity should remain zero when inactive");
    }

    [Test]
    public void Ball_AdjustPosition_UpdatesPosition() {
        // Arrange
        Vector2 originalPosition = ballShape.Position;
        Vector2 newPosition = new Vector2(0.7f, 0.3f);

        // Precondition: Ball should be at original position
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition), "Precondition: Ball should be at original position");
        Assert.That(newPosition, Is.Not.EqualTo(originalPosition), "Precondition: New position should be different from original");

        // Act
        ball.AdjustPosition(newPosition);

        // Assert
        Assert.That(ballShape.Position, Is.EqualTo(newPosition), "Ball position should be updated to new position");
        Assert.That(ballShape.Position, Is.Not.EqualTo(originalPosition), "Ball position should no longer be at original position");
    }

    [Test]
    public void Ball_InitialState_IsCorrect() {
        // Arrange & Act
        // Ball is created in SetUp

        // Assert - Verify initial state
        Assert.That(ball.IsActive, Is.False, "Ball should start inactive");
        Assert.That(ball.Speed, Is.EqualTo(0.015f), "Ball should have default speed constant");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Ball should start with zero velocity");
        Assert.That(ballShape.Position, Is.EqualTo(new Vector2(0.5f, 0.1f)), "Ball should start at specified position");
        Assert.That(ballShape.Extent, Is.EqualTo(new Vector2(0.03f, 0.03f)), "Ball should have specified size");
    }

    [Test]
    public void Ball_MultipleActivateDeactivate_StateChangesCorrectly() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");

        // Act & Assert - Multiple state transitions
        ball.Activate();
        Assert.That(ball.IsActive, Is.True, "Ball should be active after first activation");

        ball.Deactivate();
        Assert.That(ball.IsActive, Is.False, "Ball should be inactive after deactivation");

        ball.Activate();
        Assert.That(ball.IsActive, Is.True, "Ball should be active after second activation");

        ball.Activate(); // Should remain active
        Assert.That(ball.IsActive, Is.True, "Ball should remain active after double activation");
    }

    [Test]
    public void Ball_SpeedChange_PreservesDirection() {
        // Arrange
        ball.ChangeDirection(new Vector2(1.0f, 1.0f));
        Vector2 initialDirection = Vector2.Normalize(ballShape.Velocity);

        // Precondition: Ball should have velocity in specific direction
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero), "Precondition: Ball should have velocity");
        Assert.That(initialDirection.X, Is.EqualTo(initialDirection.Y).Within(0.0001f), "Precondition: Ball should be moving diagonally");

        float newSpeed = 0.030f;

        // Act
        ball.ChangeSpeed(newSpeed);

        // Assert
        Vector2 newDirection = Vector2.Normalize(ballShape.Velocity);
        Assert.That(newDirection.X, Is.EqualTo(initialDirection.X).Within(0.0001f), "Direction X component should be preserved");
        Assert.That(newDirection.Y, Is.EqualTo(initialDirection.Y).Within(0.0001f), "Direction Y component should be preserved");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(newSpeed).Within(0.0001f), "Velocity magnitude should equal new speed");
    }
}