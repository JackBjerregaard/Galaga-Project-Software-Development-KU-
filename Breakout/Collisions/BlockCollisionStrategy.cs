namespace Breakout.Collisions;

using System.Numerics;
using Breakout.Blocks;
using Breakout.Entities.Ball;
using Breakout.PlayerRewards;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Physics;


public class BlockCollisionStrategy : ICollisionStrategy {
    public bool CanHandle(Ball ball, object? other) {
        return other is EntityContainer<Block>;
    }

    public void Handle(Ball ball, object? other, object? context = null) {
        if (other is not EntityContainer<Block> blocks)
            return;

        var pointsManager = context as PointsManager;

        if (!ball.IsActive)
            return;

        if (ball.Shape is DynamicShape ballShape) {
            blocks.Iterate(block => {
                if (block == null || block.IsDeleted())
                    return;

                CollisionData data = CollisionDetection.Aabb(ballShape, block.Shape);

                if (data.Collision) {
                    Vector2 normal = CollisionUtils.GetCollisionNormal(data.CollisionDir);
                    Vector2 reflection = CollisionUtils.CalculateReflection(ballShape.Velocity, normal, ball.Speed);
                    ball.ChangeDirection(reflection);

                    CollisionUtils.AdjustBallPosition(ballShape, normal, block.Shape);

                    if (pointsManager != null) {
                        block.Hit();
                    }
                }
            });
        }
    }
}