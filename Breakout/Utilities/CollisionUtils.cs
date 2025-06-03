namespace Breakout.Utilities;

using System.Numerics;
using Breakout.Entities.Ball;
using DIKUArcade.Entities;
using DIKUArcade.Physics;


public static class CollisionUtils {
    private const float POSITION_OFFSET = 0.001f;

    public static void AdjustBallPosition(IBall ball, Vector2 normal, Shape otherShape) {
        if (ball.Shape is not DynamicShape ballShape)
            return;

        if (normal.X != 0) {
            float overlap = ShapeUtils.GetOverlapX(ballShape, otherShape);
            ball.AdjustPosition(new Vector2(
                ballShape.Position.X + (overlap + POSITION_OFFSET) * normal.X,
                ballShape.Position.Y
            ));
        } else {
            float overlap = ShapeUtils.GetOverlapY(ballShape, otherShape);
            ball.AdjustPosition(new Vector2(
                ballShape.Position.X,
                ballShape.Position.Y + (overlap + POSITION_OFFSET) * normal.Y
            ));
        }
    }

    public static Vector2 GetCollisionNormal(CollisionDirection direction) {
        return direction switch {
            CollisionDirection.CollisionDirUp => new Vector2(0.0f, 1.0f),
            CollisionDirection.CollisionDirDown => new Vector2(0.0f, -1.0f),
            CollisionDirection.CollisionDirLeft => new Vector2(-1.0f, 0.0f),
            CollisionDirection.CollisionDirRight => new Vector2(1.0f, 0.0f),
            _ => new Vector2(0.0f, -1.0f)
        };
    }

    public static Vector2 CalculateReflection(Vector2 incomingVelocity, Vector2 normal, float speed) {
        float dotProduct = incomingVelocity.X * normal.X + incomingVelocity.Y * normal.Y;
        Vector2 reflection = incomingVelocity - 2 * dotProduct * normal;
        return Vector2.Normalize(reflection) * speed;
    }
}