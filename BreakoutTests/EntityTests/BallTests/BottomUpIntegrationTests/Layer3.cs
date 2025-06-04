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
        Assert.That(ball.IsActive, Is.False);
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));

        ball.Activate();

        Assert.That(ball.IsActive, Is.True);
    }

    [Test]
    public void Ball_Deactivate_SetsIsActiveFalse() {
        ball.Activate();
        Assert.That(ball.IsActive, Is.True);

        ball.Deactivate();

        Assert.That(ball.IsActive, Is.False);
    }

    [Test]
    public void Ball_Move_WhenActive_MovesPosition() {
        Assert.That(ball.IsActive, Is.False);
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));

        ball.Activate();
        ballShape.ChangeVelocity(new Vector2(0.01f, 0.01f));
        Vector2 startPosition = ballShape.Position;

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero));

        ball.Move();

        Assert.That(ballShape.Position, Is.Not.EqualTo(startPosition));
    }

    [Test]
    public void Ball_Move_WhenInactive_DoesNotMove() {
        Assert.That(ball.IsActive, Is.False);

        ballShape.ChangeVelocity(new Vector2(0.01f, 0.01f));
        Vector2 startPosition = ballShape.Position;

        Assert.That(ball.IsActive, Is.False);
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero));

        ball.Move();

        Assert.That(ballShape.Position, Is.EqualTo(startPosition));
    }

    [Test]
    public void Ball_Reset_RestoresInitialStateAndDeactivates() {
        Vector2 originalPosition = ballShape.Position;

        Assert.That(ball.IsActive, Is.False);
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition));

        ball.Activate();
        ballShape.Position = new Vector2(0.8f, 0.8f);
        ballShape.ChangeVelocity(new Vector2(0.01f, 0.01f));

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Position, Is.Not.EqualTo(originalPosition));
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero));

        ball.Reset();

        Assert.That(ballShape.Position, Is.EqualTo(originalPosition));
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));
        Assert.That(ball.IsActive, Is.False);
    }

    [Test]
    public void Ball_ChangeDirection_UpdatesVelocityWithCorrectSpeed() {
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));
        Assert.That(ball.Speed, Is.EqualTo(0.015f));

        Vector2 newDirection = new Vector2(1.0f, 1.0f);
        float expectedSpeed = 0.015f;

        ball.ChangeDirection(newDirection);

        Vector2 expectedVelocity = Vector2.Normalize(newDirection) * expectedSpeed;
        Assert.That(ballShape.Velocity.X, Is.EqualTo(expectedVelocity.X).Within(0.0001f));
        Assert.That(ballShape.Velocity.Y, Is.EqualTo(expectedVelocity.Y).Within(0.0001f));
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(expectedSpeed).Within(0.0001f));
    }

    [Test]
    public void Ball_ChangeDirection_WithZeroVector_DoesNothing() {
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));

        ball.ChangeDirection(Vector2.Zero);

        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));
    }

    [Test]
    public void Ball_ChangeSpeed_UpdatesSpeedProperty() {
        Assert.That(ball.Speed, Is.EqualTo(0.015f));
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));

        ball.Activate();
        ball.ChangeDirection(new Vector2(1.0f, 0.0f));

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f));

        float newSpeed = 0.025f;

        ball.ChangeSpeed(newSpeed);

        Assert.That(ball.Speed, Is.EqualTo(newSpeed));
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(newSpeed).Within(0.0001f));
    }

    [Test]
    public void Ball_ChangeSpeed_WhenInactive_UpdatesSpeedOnly() {
        Assert.That(ball.IsActive, Is.False);
        Assert.That(ball.Speed, Is.EqualTo(0.015f));
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));

        float newSpeed = 0.025f;

        ball.ChangeSpeed(newSpeed);

        Assert.That(ball.Speed, Is.EqualTo(newSpeed));
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));
    }

    [Test]
    public void Ball_AdjustPosition_UpdatesPosition() {
        Vector2 originalPosition = ballShape.Position;
        Vector2 newPosition = new Vector2(0.7f, 0.3f);

        Assert.That(ballShape.Position, Is.EqualTo(originalPosition));
        Assert.That(newPosition, Is.Not.EqualTo(originalPosition));

        ball.AdjustPosition(newPosition);

        Assert.That(ballShape.Position, Is.EqualTo(newPosition));
        Assert.That(ballShape.Position, Is.Not.EqualTo(originalPosition));
    }

    [Test]
    public void Ball_InitialState_IsCorrect() {
        Assert.That(ball.IsActive, Is.False);
        Assert.That(ball.Speed, Is.EqualTo(0.015f));
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));
        Assert.That(ballShape.Position, Is.EqualTo(new Vector2(0.5f, 0.1f)));
        Assert.That(ballShape.Extent, Is.EqualTo(new Vector2(0.03f, 0.03f)));
    }

    [Test]
    public void Ball_MultipleActivateDeactivate_StateChangesCorrectly() {
        Assert.That(ball.IsActive, Is.False);

        ball.Activate();
        Assert.That(ball.IsActive, Is.True);

        ball.Deactivate();
        Assert.That(ball.IsActive, Is.False);

        ball.Activate();
        Assert.That(ball.IsActive, Is.True);

        ball.Activate();
        Assert.That(ball.IsActive, Is.True);
    }

    [Test]
    public void Ball_SpeedChange_PreservesDirection() {
        ball.ChangeDirection(new Vector2(1.0f, 1.0f));
        Vector2 initialDirection = Vector2.Normalize(ballShape.Velocity);

        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero));
        Assert.That(initialDirection.X, Is.EqualTo(initialDirection.Y).Within(0.0001f));

        float newSpeed = 0.030f;

        ball.ChangeSpeed(newSpeed);

        Vector2 newDirection = Vector2.Normalize(ballShape.Velocity);
        Assert.That(newDirection.X, Is.EqualTo(initialDirection.X).Within(0.0001f));
        Assert.That(newDirection.Y, Is.EqualTo(initialDirection.Y).Within(0.0001f));
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(newSpeed).Within(0.0001f));
    }
}