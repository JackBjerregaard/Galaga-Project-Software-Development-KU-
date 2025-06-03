namespace BreakoutTests.EntityTests.BallTests.BottomUpIntegrationTests;

using System;
using System.Collections.Generic;
using System.Numerics;
using Breakout;
using Breakout.Blocks;
using Breakout.Collisions;
using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

[TestFixture]
[Category("Layer I - Ball System Integration Tests")]
public class BallSystemTests {
    private Ball ball;
    private DynamicShape ballShape;
    private BallManager ballManager;
    private CollisionSystem collisionSystem;
    private EntityContainer<Block> blocks;
    private Player player;
    private PointsManager pointsManager;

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

        blocks = new EntityContainer<Block>();
        player = new Player(
            new DynamicShape(new Vector2(0.45f, 0.05f), new Vector2(0.1f, 0.02f)),
            new NoImage()
        );
        pointsManager = new PointsManager();
    }

    [TearDown]
    public void TearDown() {
        blocks.ClearContainer();
    }

    [Test]
    public void Ball_BlockCollision_DestroysBlockAndAwardsPoints() {
        // Arrange
        var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
        var block = new Block(blockShape, new NoImage(), health: 1, value: 100);
        blocks.AddEntity(block);

        // Precondition: System should be in initial state
        Assert.That(block.Health, Is.EqualTo(1), "Precondition: Block should have full health");
        Assert.That(block.IsDeleted(), Is.False, "Precondition: Block should not be deleted");
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0), "Precondition: Points should be zero");
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");
        Assert.That(blocks.CountEntities(), Is.EqualTo(1), "Precondition: Block container should have one block");

        ball.Activate();
        // FIXED: Position ball OUTSIDE block bounds, moving TOWARD it
        ballShape.Position = new Vector2(0.46f, 0.52f); // Outside block (left side)
        ball.ChangeDirection(new Vector2(0.015f, 0.0f)); // Moving right toward block

        // Precondition: Ball should be active and positioned for collision
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity, Is.Not.EqualTo(Vector2.Zero), "Precondition: Ball should have velocity");
        Assert.That(ballShape.Position.X, Is.LessThan(0.5f), "Precondition: Ball should be left of block");

        // Act
        collisionSystem.HandleCollision(ball, blocks, pointsManager);
        BreakoutBus.GetBus().ProcessEvents(); // Process events after collision
        BreakoutBus.GetBus().ProcessEvents(); // Process events after collision

        // CRITICAL: Process the events that were registered during collision
        BreakoutBus.GetBus().ProcessEvents();

        // Assert
        Assert.That(block.Health, Is.EqualTo(0), "Block should be destroyed after collision");
        Assert.That(block.IsDeleted(), Is.True, "Block should be marked as deleted");
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(100), "Points should be awarded for destroying block");
    }

    [Test]
    public void Ball_MultiHealthBlockCollision_ReducesHealthBeforeDestroy() {
        // Arrange
        var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
        var block = new Block(blockShape, new NoImage(), health: 2, value: 100);
        blocks.AddEntity(block);

        // Precondition: Block should have multiple health points
        Assert.That(block.Health, Is.EqualTo(2), "Precondition: Block should have 2 health points");
        Assert.That(block.IsDeleted(), Is.False, "Precondition: Block should not be deleted");
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0), "Precondition: Points should be zero");

        ball.Activate();
        // FIXED: Position ball OUTSIDE block bounds
        ballShape.Position = new Vector2(0.46f, 0.52f);
        ball.ChangeDirection(new Vector2(0.015f, 0.0f));

        // Act - First collision
        collisionSystem.HandleCollision(ball, blocks, pointsManager);
        BreakoutBus.GetBus().ProcessEvents(); // Process events after first collision

        // Assert - After first hit
        Assert.That(block.Health, Is.EqualTo(1), "Block health should be reduced to 1 after first hit");
        Assert.That(block.IsDeleted(), Is.False, "Block should not be deleted after first hit");

        // Setup for second collision - position ball outside again
        ballShape.Position = new Vector2(0.46f, 0.52f);
        ball.ChangeDirection(new Vector2(0.015f, 0.0f));

        // Act - Second collision
        collisionSystem.HandleCollision(ball, blocks, pointsManager);
        BreakoutBus.GetBus().ProcessEvents(); // Process events after second collision

        // Assert - After second hit
        Assert.That(block.Health, Is.EqualTo(0), "Block health should be zero after second hit");
        Assert.That(block.IsDeleted(), Is.True, "Block should be deleted after second hit");
    }

    [Test]
    public void Ball_BlockCollision_ReflectsHorizontally() {
        // Arrange
        var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
        var block = new Block(blockShape, new NoImage(), health: 2, value: 100);
        blocks.AddEntity(block);

        // Precondition: Ball should be inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        ball.Activate();
        // FIXED: Position ball to hit block from the left side (outside bounds)
        ballShape.Position = new Vector2(0.46f, 0.52f);
        ball.ChangeDirection(new Vector2(0.015f, 0.0f));

        // Precondition: Ball should be moving right toward block
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity.X, Is.GreaterThan(0), "Precondition: Ball should be moving right");

        // Act
        collisionSystem.HandleCollision(ball, blocks);

        // Assert
        Assert.That(ballShape.Velocity.X, Is.LessThan(0), "Ball X velocity should be reflected to negative (leftward)");
    }

    [Test]
    public void Ball_BlockCollision_ReflectsVertically() {
        // Arrange
        var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
        var block = new Block(blockShape, new NoImage(), health: 2, value: 100);
        blocks.AddEntity(block);

        // Precondition: Ball should be inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        ball.Activate();
        // FIXED: Position ball to hit block from below (outside bounds)
        ballShape.Position = new Vector2(0.52f, 0.46f);
        ball.ChangeDirection(new Vector2(0.0f, 0.015f));

        // Precondition: Ball should be moving up toward block
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0), "Precondition: Ball should be moving upward");

        // Act
        collisionSystem.HandleCollision(ball, blocks);

        // Assert
        Assert.That(ballShape.Velocity.Y, Is.LessThan(0), "Ball Y velocity should be reflected to negative (downward)");
    }

    [Test]
    public void Ball_PaddleCollision_ChangesAngleBasedOnHitPosition() {
        // Arrange
        // Precondition: Ball should be inactive, player should be positioned
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");
        Assert.That(player.Shape.Position, Is.EqualTo(new Vector2(0.45f, 0.05f)), "Precondition: Player should be at expected position");

        ball.Activate();

        // Test left side hit
        ballShape.Position = new Vector2(0.46f, 0.075f);
        ball.ChangeDirection(new Vector2(0.0f, -0.015f));

        // Precondition: Ball should be moving downward toward left side of paddle
        Assert.That(ballShape.Velocity.Y, Is.LessThan(0), "Precondition: Ball should be moving downward");
        Assert.That(ballShape.Position.X, Is.LessThan(0.5f), "Precondition: Ball should be on left side of paddle");

        // Act
        collisionSystem.HandleCollision(ball, player);
        Vector2 leftVelocity = ballShape.Velocity;

        // Test center hit
        ballShape.Position = new Vector2(0.5f, 0.075f);
        ball.ChangeDirection(new Vector2(0.0f, -0.015f));
        collisionSystem.HandleCollision(ball, player);
        Vector2 centerVelocity = ballShape.Velocity;

        // Test right side hit
        ballShape.Position = new Vector2(0.54f, 0.075f);
        ball.ChangeDirection(new Vector2(0.0f, -0.015f));
        collisionSystem.HandleCollision(ball, player);
        Vector2 rightVelocity = ballShape.Velocity;

        // Assert - Different angles based on hit position
        Assert.That(leftVelocity.X, Is.LessThan(0), "Left hit should deflect ball leftward");
        Assert.That(rightVelocity.X, Is.GreaterThan(0), "Right hit should deflect ball rightward");
        Assert.That(Math.Abs(centerVelocity.X), Is.LessThan(Math.Abs(leftVelocity.X)), "Center hit should have less horizontal deflection than left");
        Assert.That(Math.Abs(centerVelocity.X), Is.LessThan(Math.Abs(rightVelocity.X)), "Center hit should have less horizontal deflection than right");

        // All should go upward after paddle hit
        Assert.That(leftVelocity.Y, Is.GreaterThan(0), "Ball should go upward after left paddle hit");
        Assert.That(centerVelocity.Y, Is.GreaterThan(0), "Ball should go upward after center paddle hit");
        Assert.That(rightVelocity.Y, Is.GreaterThan(0), "Ball should go upward after right paddle hit");
    }

    [Test]
    public void Ball_CompleteGameFlow_LaunchMoveCollideReset() {
        // Arrange
        // Precondition: Game should be in initial state
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Precondition: Ball should have zero velocity");
        Assert.That(player.Shape.Position, Is.EqualTo(new Vector2(0.45f, 0.05f)), "Precondition: Player should be at initial position");

        // Act & Assert - Step 1: Ball follows paddle when inactive
        ballManager.FollowPaddle(player);
        float expectedX = player.Shape.Position.X + player.Shape.Extent.X / 2 - ballShape.Extent.X / 2;
        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX).Within(0.0001f), "Ball should follow paddle position");

        // Act & Assert - Step 2: Launch ball
        ballManager.LaunchRandomly();
        Assert.That(ball.IsActive, Is.True, "Ball should be active after launch");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.015f).Within(0.0001f), "Ball should have launch speed");

        // Act & Assert - Step 3: Ball moves when active
        Vector2 positionBeforeMove = ballShape.Position;
        ball.Move();
        Assert.That(ballShape.Position, Is.Not.EqualTo(positionBeforeMove), "Ball position should change when moving");

        // Act & Assert - Step 4: Ball hits bottom boundary and resets
        ballShape.Position = new Vector2(0.5f, -0.05f);
        collisionSystem.HandleCollision(ball, null);
        Assert.That(ball.IsActive, Is.False, "Ball should be deactivated after bottom boundary hit");
        Assert.That(ballShape.Velocity, Is.EqualTo(Vector2.Zero), "Ball velocity should be reset to zero");
    }

    [Test]
    public void Ball_AllCollisionTypes_MaintainConstantSpeed() {
        // Arrange
        // Precondition: Ball should be inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        ballManager.LaunchRandomly();
        float initialSpeed = ballShape.Velocity.Length();

        // Precondition: Ball should be active with launch speed
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active after launch");
        Assert.That(initialSpeed, Is.EqualTo(0.015f).Within(0.0001f), "Precondition: Ball should have launch speed");

        // Test 1: Boundary collision maintains speed
        ballShape.Position = new Vector2(-0.001f, 0.5f);
        collisionSystem.HandleCollision(ball, null);
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(initialSpeed).Within(0.0001f), "Speed should be maintained after boundary collision");

        // Test 2: Block collision maintains speed
        var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
        var block = new Block(blockShape, new NoImage(), health: 2, value: 100);
        blocks.AddEntity(block);

        // FIXED: Position ball outside block bounds
        ballShape.Position = new Vector2(0.52f, 0.46f);
        ball.ChangeDirection(new Vector2(0.0f, 0.015f));
        collisionSystem.HandleCollision(ball, blocks, pointsManager);
        BreakoutBus.GetBus().ProcessEvents(); // Process events after block collision
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(initialSpeed).Within(0.0001f), "Speed should be maintained after block collision");

        // Test 3: Paddle collision maintains speed
        ball.ChangeDirection(new Vector2(0.0f, -0.015f));
        ballShape.Position = new Vector2(0.5f, 0.075f);
        collisionSystem.HandleCollision(ball, player);
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(initialSpeed).Within(0.0001f), "Speed should be maintained after paddle collision");
    }

    [Test]
    public void Ball_MultipleBlocksCollision_HandlesCorrectly() {
        // Arrange
        var block1Shape = new StationaryShape(new Vector2(0.4f, 0.5f), new Vector2(0.1f, 0.05f));
        var block1 = new Block(block1Shape, new NoImage(), health: 1, value: 50);
        var block2Shape = new StationaryShape(new Vector2(0.6f, 0.5f), new Vector2(0.1f, 0.05f));
        var block2 = new Block(block2Shape, new NoImage(), health: 1, value: 75);
        blocks.AddEntity(block1);
        blocks.AddEntity(block2);

        // Precondition: Both blocks should be present and healthy
        Assert.That(blocks.CountEntities(), Is.EqualTo(2), "Precondition: Block container should have two blocks");
        Assert.That(block1.Health, Is.EqualTo(1), "Precondition: Block1 should have full health");
        Assert.That(block2.Health, Is.EqualTo(1), "Precondition: Block2 should have full health");
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(0), "Precondition: Points should be zero");

        ball.Activate();
        // FIXED: Position ball to hit first block only (outside bounds)
        ballShape.Position = new Vector2(0.36f, 0.52f); // Left of first block
        ball.ChangeDirection(new Vector2(0.015f, 0.0f));

        // Precondition: Ball should be positioned to hit left block
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(ballShape.Position.X, Is.LessThan(0.4f), "Precondition: Ball should be positioned left of first block");

        // Act
        collisionSystem.HandleCollision(ball, blocks, pointsManager);
        BreakoutBus.GetBus().ProcessEvents(); // Process events after collision

        // Assert
        Assert.That(block1.IsDeleted(), Is.True, "Block1 should be deleted after collision");
        Assert.That(block2.IsDeleted(), Is.False, "Block2 should remain intact");
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(50), "Points should reflect only first block's value");
    }

    [Test]
    public void Ball_PaddleAndBoundary_CombinedCollisions() {
        // Arrange
        // Precondition: Ball should be inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        ballManager.LaunchRandomly();
        float initialSpeed = ballShape.Velocity.Length();

        // Precondition: Ball should be active with launch speed
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(initialSpeed, Is.EqualTo(0.015f).Within(0.0001f), "Precondition: Ball should have launch speed");

        // Act & Assert - Step 1: Paddle collision
        ballShape.Position = new Vector2(0.5f, 0.075f);
        ball.ChangeDirection(new Vector2(0.005f, -0.015f));

        // Precondition: Ball should be moving downward toward paddle
        Assert.That(ballShape.Velocity.Y, Is.LessThan(0), "Precondition: Ball should be moving downward");

        collisionSystem.HandleCollision(ball, player);
        Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0), "Ball should be moving upward after paddle hit");

        // Act & Assert - Step 2: Boundary collision
        ballShape.Position = new Vector2(-0.001f, 0.5f);
        collisionSystem.HandleCollision(ball, null);
        Assert.That(ballShape.Velocity.X, Is.GreaterThan(0), "Ball should be moving rightward after boundary hit");

        // Assert - Speed maintained through both collisions
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(initialSpeed).Within(0.0001f), "Speed should be maintained through combined collisions");
    }

    [Test]
    public void Ball_GameSession_MultipleResets() {
        // Arrange
        Vector2 originalPosition = ballShape.Position;

        // Precondition: Ball should be at original position and inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");
        Assert.That(ballShape.Position, Is.EqualTo(originalPosition), "Precondition: Ball should be at original position");

        // Act & Assert - Multiple game cycles
        for (int i = 0; i < 3; i++) {
            // Launch ball
            ballManager.LaunchRandomly();
            Assert.That(ball.IsActive, Is.True, $"Ball should be active after launch {i}");

            // Reset ball by hitting bottom boundary
            ballShape.Position = new Vector2(0.5f, -0.05f);
            collisionSystem.HandleCollision(ball, null);
            Assert.That(ball.IsActive, Is.False, $"Ball should be inactive after reset {i}");
            Assert.That(ballShape.Position, Is.EqualTo(originalPosition), $"Ball should return to original position after reset {i}");
        }
    }

    [Test]
    public void Ball_PaddleMovement_BallFollowsCorrectly() {
        // Arrange
        // Precondition: Ball should be inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        // Act & Assert - Test 1: Left position
        player.Shape.Position = new Vector2(0.2f, 0.05f);
        ballManager.FollowPaddle(player);
        float expectedX1 = 0.2f + 0.1f / 2 - 0.03f / 2;
        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX1).Within(0.0001f), "Ball should follow player to left position");

        // Act & Assert - Test 2: Right position
        player.Shape.Position = new Vector2(0.7f, 0.05f);
        ballManager.FollowPaddle(player);
        float expectedX2 = 0.7f + 0.1f / 2 - 0.03f / 2;
        Assert.That(ballShape.Position.X, Is.EqualTo(expectedX2).Within(0.0001f), "Ball should follow player to right position");

        // Assert - Ball position should change with player movement
        Assert.That(expectedX1, Is.Not.EqualTo(expectedX2), "Ball should move when player moves");
    }

    [Test]
    public void Ball_EdgeCaseCollisions_HandleCorrectly() {
        // Arrange
        // Precondition: Ball should be inactive
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        ball.Activate();
        ballShape.Position = new Vector2(0.001f, 0.001f);
        ball.ChangeDirection(new Vector2(-0.01f, -0.01f));
        Vector2 velocityBeforeCorner = ballShape.Velocity;

        // Precondition: Ball should be moving toward corner
        Assert.That(ball.IsActive, Is.True, "Precondition: Ball should be active");
        Assert.That(velocityBeforeCorner.X, Is.LessThan(0), "Precondition: Ball should be moving left");
        Assert.That(velocityBeforeCorner.Y, Is.LessThan(0), "Precondition: Ball should be moving down");
        Assert.That(ballShape.Position.X, Is.LessThan(0.01f), "Precondition: Ball should be near left edge");
        Assert.That(ballShape.Position.Y, Is.LessThan(0.01f), "Precondition: Ball should be near bottom edge");

        // Act
        collisionSystem.HandleCollision(ball, null);

        // Assert - Speed should be maintained even in corner collision
        Assert.That(Math.Abs(ballShape.Velocity.X), Is.EqualTo(Math.Abs(velocityBeforeCorner.X)).Within(0.0001f), "X velocity magnitude should be preserved");
        Assert.That(Math.Abs(ballShape.Velocity.Y), Is.EqualTo(Math.Abs(velocityBeforeCorner.Y)).Within(0.0001f), "Y velocity magnitude should be preserved");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(velocityBeforeCorner.Length()).Within(0.0001f), "Overall speed should be maintained");
    }

    [Test]
    public void Ball_HighSpeedCollision_HandlesCorrectly() {
        // Arrange
        var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
        var block = new Block(blockShape, new NoImage(), health: 1, value: 100);
        blocks.AddEntity(block);

        // Precondition: Block should be present
        Assert.That(block.Health, Is.EqualTo(1), "Precondition: Block should have full health");
        Assert.That(ball.IsActive, Is.False, "Precondition: Ball should be inactive");

        ball.Activate();
        ball.ChangeSpeed(0.030f); // Double speed
        // FIXED: Position ball OUTSIDE block bounds
        ballShape.Position = new Vector2(0.46f, 0.52f);
        ball.ChangeDirection(new Vector2(0.030f, 0.0f));

        // Precondition: Ball should have high speed
        Assert.That(ball.Speed, Is.EqualTo(0.030f), "Precondition: Ball should have high speed");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.030f).Within(0.0001f), "Precondition: Ball velocity should match high speed");

        // Act
        collisionSystem.HandleCollision(ball, blocks, pointsManager);
        BreakoutBus.GetBus().ProcessEvents(); // Process events after collision

        // Assert
        Assert.That(block.IsDeleted(), Is.True, "Block should be destroyed even at high speed");
        Assert.That(pointsManager.TotalPoints, Is.EqualTo(100), "Points should be awarded even at high speed");
        Assert.That(ballShape.Velocity.Length(), Is.EqualTo(0.030f).Within(0.0001f), "High speed should be maintained after collision");
    }
}