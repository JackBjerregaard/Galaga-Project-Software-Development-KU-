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
        // Arrange
        // Precondition: Ball should start inactive with zero velocity
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive initially");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity initially");
        Assert.That(ball.Speed, Is.EqualTo(0.015f), "Precondition: Ball should have default speed");

        // Act
        ballManager.LaunchRandomly();

        // Assert
        Assert.That(ball.IsActive, Is.True, "Ball should be active after launch");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f), "Ball should have launch speed");
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0), "Ball should move upward after launch");
        Assert.That(Math.Abs(ballShape.Velocity.Y), Is.GreaterThan(Math.Abs(ballShape.Velocity.X)), "Ball should be mostly vertical");
    }

    [Test]
    public void BallManager_LaunchRandomly_DoesNotRelaunchActiveBall() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");

        ball.Activate();
        Vector2 customDirection = Vector2.Normalize(new Vector2(1.0f, 0.5f));
        ball.ChangeDirection(customDirection);

        // Precondition: Ball should be active with custom velocity
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active before second launch attempt");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f), "Precondition: Ball should have default speed");
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero), "Precondition: Ball should have non-zero velocity");

        // Act
        ballManager.LaunchRandomly();

        // Assert
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f), "Ball speed should remain unchanged when already active");
        Assert.That(ball.IsActive, Is.True, "Ball should remain active");
    }

    [Test]
    public void BallManager_FollowPaddle_PositionsBallCorrectly() {
        // Arrange
        // Precondition: Ball should be inactive at original position
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");
        Vector2 originalPosition = ballShape.Position;
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition), "Precondition: Ball should be at original position");

        // Precondition: Player should be at known position
        Assert.That(testPlayer.Shape.Position, Is.EqualTo(new Vector2(0.45f, 0.05f)), "Precondition: Player should be at expected position");
        Assert.That(testPlayer.Shape.Extent, Is.EqualTo(new Vector2(0.1f, 0.02f)), "Precondition: Player should have expected size");

        // Act
        ballManager.FollowPaddle(testPlayer);

        // Assert
        float expectedX = testPlayer.Shape.Position.X + testPlayer.Shape.Extent.X / 2 - ballShape.Extent.X / 2;
        float expectedY = testPlayer.Shape.Position.Y + testPlayer.Shape.Extent.Y + 0.018f;

        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX).Within(0.0001f), "Ball should be centered above paddle horizontally");
        Assert.That(ballShape.Position.Y, Is.EqualTo(expectedY).Within(0.0001f), "Ball should be positioned above paddle with offset");
        Assert.That(ballShape.Position, Is.Not.EqualTo(originalPosition), "Ball position should change from original");
    }

    [Test]
    public void BallManager_FollowPaddle_DoesNotMoveActiveBall() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");

        ball.Activate();
        Vector2 fixedPosition = new Vector2(0.8f, 0.8f);
        ball.AdjustPosition(fixedPosition);

        // Precondition: Ball should be active at fixed position
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Position, Is.EqualTo(fixedPosition), "Precondition: Ball should be at fixed position");

        // Act
        ballManager.FollowPaddle(testPlayer);

        // Assert
        Assert.That(ballShape.Position, Is.EqualTo(fixedPosition), "Ball position should remain unchanged when active");
        Assert.That(ball.IsActive, Is.True, "Ball should remain active");
    }

    [Test]
    public void BallManager_FollowPaddle_WithNullPlayer_DoesNotCrash() {
        // Arrange
        // Precondition: Ball should be inactive at original position
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");
        Vector2 originalPosition = ballShape.Position;
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition), "Precondition: Ball should be at original position");

        // Act
        ballManager.FollowPaddle(null!);

        // Assert
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition), "Ball position should remain unchanged with null player");
        Assert.That(ball.IsActive, Is.False, "Ball should remain inactive");
    }

    [Test]
    public void Ball_LeftBoundaryCollision_ReflectsHorizontally() {
        // Arrange
        // Precondition: Ball should start inactive with zero velocity
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity");

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(-1.0f, 0.5f)));
        ballShape.Position = new Vector2(-0.001f, 0.5f);

        // Precondition: Ball should be active, moving left, at left boundary
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity.X, Is.LessThan(0), "Precondition: Ball should be moving left");
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0), "Precondition: Ball should have upward Y velocity");
        Assert.That(ballShape.Position.X, Is.LessThan(0), "Precondition: Ball should be at/past left boundary");

        // Act
        collisionSystem.HandleCollision(ball, null);  // ← FIXED: Changed from "Boundary" to null

        // Assert
        Assert.That(ballShape.Velocity.X, Is.GreaterThan(0), "Ball X velocity should be reflected to positive (rightward)");
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0), "Ball Y velocity should remain positive (upward)");
    }

    [Test]
    public void Ball_RightBoundaryCollision_ReflectsHorizontally() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(1.0f, 0.5f)));
        ballShape.Position = new Vector2(0.98f, 0.5f);

        // Precondition: Ball should be active, moving right, at right boundary
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity.X, Is.GreaterThan(0), "Precondition: Ball should be moving right");
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0), "Precondition: Ball should have upward Y velocity");
        Assert.That(ballShape.Position.X, Is.GreaterThan(0.9f), "Precondition: Ball should be at right boundary");

        // Act
        collisionSystem.HandleCollision(ball, null);  // ← FIXED: Changed from "Boundary" to null

        // Assert
        Assert.That(ballShape.Velocity.X, Is.LessThan(0), "Ball X velocity should be reflected to negative (leftward)");
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0), "Ball Y velocity should remain positive (upward)");
    }

    [Test]
    public void Ball_TopBoundaryCollision_ReflectsVertically() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(0.5f, 1.0f)));
        ballShape.Position = new Vector2(0.5f, 0.98f);
        Vector2 initialVelocity = ballShape.Velocity;

        // Precondition: Ball should be active, moving up, at top boundary
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(initialVelocity.X, Is.GreaterThan(0), "Precondition: Ball should have rightward X velocity");
        Assert.That(initialVelocity.Y, Is.GreaterThan(0), "Precondition: Ball should be moving upward");
        Assert.That(ballShape.Position.Y, Is.GreaterThan(0.9f), "Precondition: Ball should be at top boundary");

        // Act
        collisionSystem.HandleCollision(ball, null);  // ← FIXED: Changed from "Boundary" to null

        // Assert
        Assert.That(ballShape.Velocity.X, Is.EqualTo(initialVelocity.X).Within(0.0001f), "Ball X velocity should remain unchanged");
        Assert.That(ballShape.Velocity.Y, Is.EqualTo(-initialVelocity.Y).Within(0.0001f), "Ball Y velocity should be reflected to negative (downward)");
    }

    [Test]
    public void Ball_BottomBoundaryCollision_ResetsAndDeactivates() {
        // Arrange
        // Precondition: Ball should start inactive at original position
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");
        Vector2 originalPosition = ballShape.Position;
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition), "Precondition: Ball should be at original position");

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(0.5f, -1.0f)));
        ballShape.Position = new Vector2(0.5f, -0.05f);

        // Precondition: Ball should be active, moving down, below screen
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero), "Precondition: Ball should have velocity");
        Assert.That(ballShape.Velocity.Y, Is.LessThan(0), "Precondition: Ball should be moving downward");
        Assert.That(ballShape.Position.Y, Is.LessThan(0), "Precondition: Ball should be below screen");
        Assert.That(ballShape.Position, Is.Not.EqualTo(originalPosition), "Precondition: Ball should not be at original position");

        // Act
        collisionSystem.HandleCollision(ball, null);  // ← FIXED: Changed from "Boundary" to null

        // Assert
        Assert.That(ball.IsActive, Is.False, "Ball should be deactivated after bottom boundary collision");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Ball velocity should be reset to zero");
    }

    [Test]
    public void Ball_BoundaryCollision_MaintainsSpeed() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");

        ball.Activate();
        Vector2 normalizedDirection = Vector2.Normalize(new Vector2(-1.0f, 1.2f));
        ball.ChangeDirection(normalizedDirection);
        float initialSpeed = ballShape.Velocity.Length();
        ballShape.Position = new Vector2(-0.001f, 0.5f);

        // Precondition: Ball should be active with known speed at boundary
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(initialSpeed).Within(0.0001f), "Precondition: Ball should have initial speed");
        Assert.That(initialSpeed, Is.GreaterThan(0), "Precondition: Ball should have non-zero speed");
        Assert.That(ballShape.Position.X, Is.LessThan(0), "Precondition: Ball should be at left boundary");

        // Act
        collisionSystem.HandleCollision(ball, null);  // ← FIXED: Changed from "Boundary" to null

        // Assert
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(initialSpeed).Within(0.0001f), "Ball speed should be maintained after boundary collision");
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero), "Ball should still have velocity after collision");
    }

    [Test]
    public void Ball_BoundaryCollision_OnlyReflectsRelevantComponent() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");

        ball.Activate();
        ball.ChangeDirection(Vector2.Normalize(new Vector2(-1.0f, 0.5f)));
        ballShape.Position = new Vector2(-0.001f, 0.5f);
        float originalYVelocity = ballShape.Velocity.Y;

        // Precondition: Ball should be active with specific velocity components at left boundary
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity.X, Is.LessThan(0), "Precondition: Ball should be moving left");
        Assert.That(originalYVelocity, Is.GreaterThan(0), "Precondition: Ball should be moving upward");
        Assert.That(ballShape.Position.X, Is.LessThan(0), "Precondition: Ball should be at left boundary");

        // Act
        collisionSystem.HandleCollision(ball, null);  // ← FIXED: Changed from "Boundary" to null

        // Assert
        Assert.That(ballShape.Velocity.X, Is.GreaterThan(0), "Ball X velocity should be reflected to positive");
        Assert.That(ballShape.Velocity.Y, Is.EqualTo(originalYVelocity).Within(0.0001f), "Ball Y velocity should remain unchanged");
    }

    [Test]
    public void Ball_MultipleRandomLaunches_ProduceDifferentDirections() {
        // Arrange
        // Precondition: Ball should start inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should start inactive");

        List<Vector2> velocities = new List<Vector2>();

        // Act & Assert
        for (int i = 0; i < 5; i++) {
            ball.Reset();
            // Precondition: Ball should be reset to inactive state
            Assert.That(ball.IsActive, Is.False, $"Precondition: Ball should be inactive before launch {i}");

            ballManager.LaunchRandomly();
            velocities.Add(ballShape.Velocity);
            // Postcondition: Ball should be active after launch
            Assert.That(ball.IsActive, Is.True, $"Ball should be active after launch {i}");
        }

        // Assert - Check for randomness
        bool foundDifferentX = false;
        for (int i = 1; i < velocities.Count; i++) {
            if (Math.Abs(velocities[i].X - velocities[0].X) > 0.001f) {
                foundDifferentX = true;
                break;
            }
        }

        Assert.That(foundDifferentX, Is.True, "Multiple launches should produce different horizontal directions");

        // All launches should maintain same speed and upward direction
        foreach (Vector2 velocity in velocities) {
            Assert.That(velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f), "All launches should have same speed");
            Assert.That(velocity.Y, Is.GreaterThan(0), "All launches should go upward");
        }
    }

    [Test]
    public void BallManager_PaddleMovement_BallFollowsCorrectly() {
        // Arrange
        // Precondition: Ball should be inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        // Move player to left position
        testPlayer.Shape.Position = new Vector2(0.2f, 0.05f);

        // Precondition: Player should be at left position
        Assert.That(testPlayer.Shape.Position.X, Is.EqualTo(0.2f), "Precondition: Player should be at left position");

        // Act
        ballManager.FollowPaddle(testPlayer);
        float expectedX1 = 0.2f + 0.1f / 2 - 0.03f / 2;

        // Assert first position
        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX1).Within(0.0001f), "Ball should follow player to left position");

        // Arrange for second position
        testPlayer.Shape.Position = new Vector2(0.7f, 0.05f);

        // Precondition: Player should be at right position
        Assert.That(testPlayer.Shape.Position.X, Is.EqualTo(0.7f), "Precondition: Player should be at right position");

        // Act
        ballManager.FollowPaddle(testPlayer);
        float expectedX2 = 0.7f + 0.1f / 2 - 0.03f / 2;

        // Assert second position
        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX2).Within(0.0001f), "Ball should follow player to right position");
        Assert.That(expectedX1, Is.Not.EqualTo(expectedX2), "Ball should move when player moves");
    }
}