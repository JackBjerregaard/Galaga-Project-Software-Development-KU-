namespace Breakout.Entities.Ball;

using System.Numerics;
using Breakout.Blocks;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Physics;

public class CollisionManager {
    private const float COLLISION_POSITION_OFFSET = 0.001f;
    private const float PADDLE_TILT = 0.3f;
    private const float SCREEN_LEFT_BOUNDARY = 0.0f;
    private const float SCREEN_RIGHT_BOUNDARY = 1.0f;
    private const float SCREEN_TOP_BOUNDARY = 1.0f;
    private const float SCREEN_BOTTOM_BOUNDARY = 0.0f;
    private const float POSITION_OFFSET = 0.001f;

    public void HandleBoundaries(Ball ball) {
        if (ball.Shape is not DynamicShape shape)
            return;

        if (shape.Position.X <= SCREEN_LEFT_BOUNDARY) {
            Vector2 velocity = shape.Velocity;
            velocity.X = Math.Abs(velocity.X);
            shape.Position = new Vector2(SCREEN_LEFT_BOUNDARY + COLLISION_POSITION_OFFSET, shape.Position.Y);
            ball.ChangeDirection(velocity);
        } else if (shape.Position.X + shape.Extent.X >= SCREEN_RIGHT_BOUNDARY) {
            Vector2 velocity = shape.Velocity;
            velocity.X = -Math.Abs(velocity.X);
            shape.Position = new Vector2(SCREEN_RIGHT_BOUNDARY - shape.Extent.X - COLLISION_POSITION_OFFSET, shape.Position.Y);
            ball.ChangeDirection(velocity);
        }

        if (shape.Position.Y + shape.Extent.Y >= SCREEN_TOP_BOUNDARY) {
            Vector2 velocity = shape.Velocity;
            velocity.Y = -Math.Abs(velocity.Y);
            shape.Position = new Vector2(
                shape.Position.X,
                SCREEN_TOP_BOUNDARY - shape.Extent.Y - COLLISION_POSITION_OFFSET
            );
            ball.ChangeDirection(velocity);
        }
        if (shape.Position.Y <= SCREEN_BOTTOM_BOUNDARY) {
            ball.Deactivate();
            ball.Reset();
        }
    }

    public void HandlePlayerCollision(Ball ball, Player player) {
        if (!ball.IsActive || player == null)
            return;

        if (ball.Shape is DynamicShape ballshape) {
            CollisionData data = CollisionDetection.Aabb(ballshape, player.Shape);
            if (data.Collision) {
                float playerWidth = player.Shape.Extent.X;
                float playerCentre = ShapeUtils.GetCentreX(player.Shape);
                float ballCentre = ShapeUtils.GetCentreX(ballshape);

                float hitPosition = (ballCentre - playerCentre) / (playerWidth / 2);
                float tilt = hitPosition * PADDLE_TILT;
                Vector2 normal = new Vector2(tilt, 1.0f);
                normal = Vector2.Normalize(normal);

                Vector2 reflection = CalculateReflection(ballshape.Velocity, normal, ball.Speed);
                if (reflection.Y < 0) {
                    reflection.Y = -reflection.Y;
                }
                ball.ChangeDirection(reflection);

                ballshape.Position = new Vector2(
                    ballshape.Position.X,
                    player.Shape.Position.Y + player.Shape.Extent.Y + 0.001f
                );
            }
        }
    }

    public void HandleBlockCollision(Ball ball, EntityContainer<Block> blocks, PlayerRewards.PointsManager? pointsManager = null) {
        if (!ball.IsActive)
            return;

        if (ball.Shape is DynamicShape ballShape) {
            blocks.Iterate(block => {
                if (block == null || block.IsDeleted())
                    return;

                CollisionData data = CollisionDetection.Aabb(ballShape, block.Shape);

                if (data.Collision) {
                    Vector2 normal = GetCollisionNormal(data.CollisionDir);
                    Vector2 reflection = CalculateReflection(ballShape.Velocity, normal, ball.Speed);
                    ball.ChangeDirection(reflection);

                    AdjustBallPosition(ballShape, normal, block.Shape);

                    if (pointsManager != null) {
                        block.Hit();
                    }
                }
            });
        }
    }

    private void AdjustBallPosition(DynamicShape ballShape, Vector2 normal, Shape otherShape) {
        if (normal.X != 0) {
            float overlap = ShapeUtils.GetOverlapX(ballShape, otherShape);
            ballShape.Position = new Vector2(
                ballShape.Position.X + (overlap + POSITION_OFFSET) * normal.X,
                ballShape.Position.Y
            );
        } else {
            float overlap = ShapeUtils.GetOverlapY(ballShape, otherShape);
            ballShape.Position = new Vector2(
                ballShape.Position.X,
                ballShape.Position.Y + (overlap + POSITION_OFFSET) * normal.Y
            );
        }
    }

    private Vector2 GetCollisionNormal(CollisionDirection direction) {
        return direction switch {
            CollisionDirection.CollisionDirUp => new Vector2(0.0f, 1.0f),
            CollisionDirection.CollisionDirDown => new Vector2(0.0f, -1.0f),
            CollisionDirection.CollisionDirLeft => new Vector2(-1.0f, 0.0f),
            CollisionDirection.CollisionDirRight => new Vector2(1.0f, 0.0f),
            _ => new Vector2(0.0f, -1.0f)
        };
    }

    private Vector2 CalculateReflection(Vector2 incomingVelocity, Vector2 normal, float speed) {
        float dotProduct = incomingVelocity.X * normal.X + incomingVelocity.Y * normal.Y;
        Vector2 reflection = incomingVelocity - 2 * dotProduct * normal;
        return Vector2.Normalize(reflection) * speed;
    }
}
