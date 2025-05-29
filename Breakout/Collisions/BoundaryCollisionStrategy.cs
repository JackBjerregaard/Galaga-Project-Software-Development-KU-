namespace Breakout.Collisions;

using System.Numerics;
using Breakout.Entities.Ball;
using DIKUArcade.Entities;


public class BoundaryCollisionStrategy : ICollisionStrategy {
    private const float COLLISION_POSITION_OFFSET = 0.001f;
    private const float SCREEN_LEFT_BOUNDARY = 0.0f;
    private const float SCREEN_RIGHT_BOUNDARY = 1.0f;
    private const float SCREEN_TOP_BOUNDARY = 1.0f;
    private const float SCREEN_BOTTOM_BOUNDARY = 0.0f;

    public bool CanHandle(IBall ball, object? other) {
        return other == null;
    }

    public void Handle(IBall ball, object? other, object? context = null) {
        if (ball.Shape is not DynamicShape shape)
            return;

        if (shape.Position.X <= SCREEN_LEFT_BOUNDARY) {
            Vector2 velocity = shape.Velocity;
            velocity.X = Math.Abs(velocity.X);
            ball.AdjustPosition(new Vector2(SCREEN_LEFT_BOUNDARY + COLLISION_POSITION_OFFSET, shape.Position.Y));
            ball.ChangeDirection(velocity);
        } else if (shape.Position.X + shape.Extent.X >= SCREEN_RIGHT_BOUNDARY) {
            Vector2 velocity = shape.Velocity;
            velocity.X = -Math.Abs(velocity.X);
            ball.AdjustPosition(new Vector2(SCREEN_RIGHT_BOUNDARY - shape.Extent.X - COLLISION_POSITION_OFFSET, shape.Position.Y));
            ball.ChangeDirection(velocity);
        }

        if (shape.Position.Y + shape.Extent.Y >= SCREEN_TOP_BOUNDARY) {
            Vector2 velocity = shape.Velocity;
            velocity.Y = -Math.Abs(velocity.Y);
            ball.AdjustPosition(new Vector2(
                shape.Position.X,
                SCREEN_TOP_BOUNDARY - shape.Extent.Y - COLLISION_POSITION_OFFSET
            ));
            ball.ChangeDirection(velocity);
        }
        if (shape.Position.Y <= SCREEN_BOTTOM_BOUNDARY) {
            ball.Deactivate();
            ball.Reset();
        }
    }
}