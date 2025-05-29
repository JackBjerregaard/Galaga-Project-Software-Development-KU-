namespace Breakout.Collisions;

using System.Numerics;
using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Physics;


public class PlayerCollisionStrategy : ICollisionStrategy {
    private const float PADDLE_TILT = 0.3f;

    public bool CanHandle(IBall ball, object? other) {
        return other is Player;
    }

    public void Handle(IBall ball, object? other, object? context = null) {
        if (other is not Player player)
            return;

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

                Vector2 reflection = CollisionUtils.CalculateReflection(ballshape.Velocity, normal, ball.Speed);
                if (reflection.Y < 0) {
                    reflection.Y = -reflection.Y;
                }
                ball.ChangeDirection(reflection);

                ball.AdjustPosition(new Vector2(
                    ballshape.Position.X,
                    player.Shape.Position.Y + player.Shape.Extent.Y + 0.001f
                ));
            }
        }
    }

}