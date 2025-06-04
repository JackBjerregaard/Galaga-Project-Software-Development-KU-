namespace BreakoutTests.EntityTests.BallTests.BottomUpIntegrationTests;

using System;
using System.Collections.Generic;
using System.Numerics;
using Breakout.Collisions;
using Breakout.Entities;
using Breakout.Entities.Ball;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

[TestFixture]
[Category("Layer II - Ball Integration Tests")]
public class BallIntegrationTests {
    private Ball ball;
    private DynamicShape ballShape;
    private BallManager ballManager;
    private CollisionSystem collisionSystem;
    private Player testPlayer;

    [SetUp]
    public void SetUp() {
        ballShape = new DynamicShape(new Vector2(0.5f, 0.1f), new Vector2(0.03f, 0.03f));
        ball = new Ball(ballShape, new NoImage());
        ballManager = new BallManager(ball);

        collisionSystem = new CollisionSystem(new List<ICollisionStrategy> {
            new BoundaryCollisionStrategy(),
            new BlockCollisionStrategy(),
            new PlayerCollisionStrategy()
        });

        testPlayer = new Player(
            new DynamicShape(new Vector2(0.45f, 0.05f), new Vector2(0.1f, 0.02f)),
            new NoImage()
        );
    }

    [Test]
    public void BallManager_LaunchRandomly_ActivatesBallAndSetsVelocity() {
        Assert.That(ball.IsActive, Is.False);
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));
        Assert.That(ball.Speed, Is.EqualTo(0.015f));

        ballManager.LaunchRandomly();

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f));
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
        Assert.That(Math.Abs(ballShape.Velocity.Y), Is.GreaterThan(Math.Abs(ballShape.Velocity.X)));
    }

    [Test]
    public void BallManager_LaunchRandomly_DoesNotRelaunchActiveBall() {
        Assert.That(ball.IsActive, Is.False);

        ball.Activate();
        Vector2 customDirection = Vector2.Normalize(new Vector2(1.0f, 0.5f));
        ball.ChangeDirection(customDirection);

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f));
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero));

        ballManager.LaunchRandomly();

        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f));
        Assert.That(ball.IsActive, Is.True);
    }

    [Test]
    public void BallManager_FollowPaddle_PositionsBallCorrectly() {
        Assert.That(ball.IsActive, Is.False);
        Vector2 originalPosition = ballShape.Position;
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition));

        Assert.That(testPlayer.Shape.Position, Is.EqualTo(new Vector2(0.45f, 0.05f)));
        Assert.That(testPlayer.Shape.Extent, Is.EqualTo(new Vector2(0.1f, 0.02f)));

        ballManager.FollowPaddle(testPlayer);

        float expectedX = testPlayer.Shape.Position.X + testPlayer.Shape.Extent.X / 2 - ballShape.Extent.X / 2;
        float expectedY = testPlayer.Shape.Position.Y + testPlayer.Shape.Extent.Y + 0.018f;

        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX).Within(0.0001f));
        Assert.That(ballShape.Position.Y, Is.EqualTo(expectedY).Within(0.0001f));
        Assert.That(ballShape.Position, Is.Not.EqualTo(originalPosition));
    }

    [Test]
    public void BallManager_FollowPaddle_DoesNotMoveActiveBall() {
        Assert.That(ball.IsActive, Is.False);

        ball.Activate();
        Vector2 fixedPosition = new Vector2(0.8f, 0.8f);
        ball.AdjustPosition(fixedPosition);

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Position, Is.EqualTo(fixedPosition));

        ballManager.FollowPaddle(testPlayer);

        Assert.That(ballShape.Position, Is.EqualTo(fixedPosition));
        Assert.That(ball.IsActive, Is.True);
    }

    [Test]
    public void BallManager_FollowPaddle_WithNullPlayer_DoesNotCrash() {
        Assert.That(ball.IsActive, Is.False);
        Vector2 originalPosition = ballShape.Position;
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition));

        ballManager.FollowPaddle(null!);

        Assert.That(ballShape.Position, Is.EqualTo(originalPosition));
        Assert.That(ball.IsActive, Is.False);
    }

    [Test]
    public void Ball_LeftBoundaryCollision_ReflectsHorizontally() {
        Assert.That(ball.IsActive, Is.False);
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(-1.0f, 0.5f)));
        ballShape.Position = new Vector2(-0.001f, 0.5f);

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity.X, Is.LessThan(0));
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
        Assert.That(ballShape.Position.X, Is.LessThan(0));

        collisionSystem.HandleCollision(ball, null);

        Assert.That(ballShape.Velocity.X, Is.GreaterThan(0));
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
    }

    [Test]
    public void Ball_RightBoundaryCollision_ReflectsHorizontally() {
        Assert.That(ball.IsActive, Is.False);

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(1.0f, 0.5f)));
        ballShape.Position = new Vector2(0.98f, 0.5f);

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity.X, Is.GreaterThan(0));
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
        Assert.That(ballShape.Position.X, Is.GreaterThan(0.9f));

        collisionSystem.HandleCollision(ball, null);

        Assert.That(ballShape.Velocity.X, Is.LessThan(0));
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
    }

    [Test]
    public void Ball_TopBoundaryCollision_ReflectsVertically() {
        Assert.That(ball.IsActive, Is.False);

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(0.5f, 1.0f)));
        ballShape.Position = new Vector2(0.5f, 0.98f);
        Vector2 initialVelocity = ballShape.Velocity;

        Assert.That(ball.IsActive, Is.True);
        Assert.That(initialVelocity.X, Is.GreaterThan(0));
        Assert.That(initialVelocity.Y, Is.GreaterThan(0));
        Assert.That(ballShape.Position.Y, Is.GreaterThan(0.9f));

        collisionSystem.HandleCollision(ball, null);

        Assert.That(ballShape.Velocity.X, Is.EqualTo(initialVelocity.X).Within(0.0001f));
        Assert.That(ballShape.Velocity.Y, Is.EqualTo(-initialVelocity.Y).Within(0.0001f));
    }

    [Test]
    public void Ball_BottomBoundaryCollision_ResetsAndDeactivates() {
        Assert.That(ball.IsActive, Is.False);
        Vector2 originalPosition = ballShape.Position;
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition));

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(0.5f, -1.0f)));
        ballShape.Position = new Vector2(0.5f, -0.05f);

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero));
        Assert.That(ballShape.Velocity.Y, Is.LessThan(0));
        Assert.That(ballShape.Position.Y, Is.LessThan(0));
        Assert.That(ballShape.Position, Is.Not.EqualTo(originalPosition));

        collisionSystem.HandleCollision(ball, null);

        Assert.That(ball.IsActive, Is.False);
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero));
    }

    [Test]
    public void Ball_BoundaryCollision_MaintainsSpeed() {
        Assert.That(ball.IsActive, Is.False);

        ball.Activate();
        Vector2 normalizedDirection = Vector2.Normalize(new Vector2(-1.0f, 1.2f));
        ball.ChangeDirection(normalizedDirection);
        float initialSpeed = ballShape.Velocity.Length();
        ballShape.Position = new Vector2(-0.001f, 0.5f);

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(initialSpeed).Within(0.0001f));
        Assert.That(initialSpeed, Is.GreaterThan(0));
        Assert.That(ballShape.Position.X, Is.LessThan(0));

        collisionSystem.HandleCollision(ball, null);

        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(initialSpeed).Within(0.0001f));
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero));
    }

    [Test]
    public void Ball_BoundaryCollision_OnlyReflectsRelevantComponent() {
        Assert.That(ball.IsActive, Is.False);

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(-1.0f, 0.5f)));
        ballShape.Position = new Vector2(-0.001f, 0.5f);
        float originalYVelocity = ballShape.Velocity.Y;

        Assert.That(ball.IsActive, Is.True);
        Assert.That(ballShape.Velocity.X, Is.LessThan(0));
        Assert.That(originalYVelocity, Is.GreaterThan(0));
        Assert.That(ballShape.Position.X, Is.LessThan(0));

        collisionSystem.HandleCollision(ball, null);

        Assert.That(ballShape.Velocity.X, Is.GreaterThan(0));
        Assert.That(ballShape.Velocity.Y, Is.EqualTo(originalYVelocity).Within(0.0001f));
    }

    [Test]
    public void Ball_MultipleRandomLaunches_ProduceDifferentDirections() {
        Assert.That(ball.IsActive, Is.False);

        List<Vector2> velocities = new List<Vector2>();

        for (int i = 0; i < 5; i++) {
            ball.Reset();
            Assert.That(ball.IsActive, Is.False);

            ballManager.LaunchRandomly();
            velocities.Add(ballShape.Velocity);
            Assert.That(ball.IsActive, Is.True);
        }

        bool foundDifferentX = false;
        for (int i = 1; i < velocities.Count; i++) {
            if (Math.Abs(velocities[i].X - velocities[0].X) > 0.001f) {
                foundDifferentX = true;
                break;
            }
        }

        Assert.That(foundDifferentX, Is.True);

        foreach (Vector2 velocity in velocities) {
            Assert.That(velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f));
            Assert.That(velocity.Y, Is.GreaterThan(0));
        }
    }

    [Test]
    public void BallManager_PaddleMovement_BallFollowsCorrectly() {
        Assert.That(ball.IsActive, Is.False);

        testPlayer.Shape.Position = new Vector2(0.2f, 0.05f);

        Assert.That(testPlayer.Shape.Position.X, Is.EqualTo(0.2f));

        ballManager.FollowPaddle(testPlayer);
        float expectedX1 = 0.2f + 0.1f / 2 - 0.03f / 2;

        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX1).Within(0.0001f));

        testPlayer.Shape.Position = new Vector2(0.7f, 0.05f);

        Assert.That(testPlayer.Shape.Position.X, Is.EqualTo(0.7f));

        ballManager.FollowPaddle(testPlayer);
        float expectedX2 = 0.7f + 0.1f / 2 - 0.03f / 2;

        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX2).Within(0.0001f));
        Assert.That(expectedX1, Is.Not.EqualTo(expectedX2));
    }
}