namespace Breakout.Entities.Ball;

using System.Numerics;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class BallManager {
    private IBall ball;
    private const float PADDLE_Y_OFFSET = 0.018f;
    private const float MAX_HORIZONTAL_ANGLE = 0.4f;
    private const float HORIZONTAL_OFFSET = 0.2f;
    private const float VERTICAL_COMPONENT = 0.8f;
    private const float LAUNCH_SPEED = 0.015f;

    public BallManager(IBall ball) {
        this.ball = ball;
    }

    public void LaunchRandomly() {
        if (!ball.IsActive) {
            ball.Activate();

            Random random = new Random();
            float horizontalFactor = (float) (random.NextDouble() * MAX_HORIZONTAL_ANGLE - HORIZONTAL_OFFSET);
            Vector2 direction = new Vector2(horizontalFactor, VERTICAL_COMPONENT);
            direction = Vector2.Normalize(direction) * LAUNCH_SPEED;

            ball.ChangeDirection(direction);
        }
    }
    public void FollowPaddle(Player player) {
        if (ball.IsActive || player?.Shape == null || ball.Shape is not DynamicShape ballshape)
            return;

        float playerCentre = ShapeUtils.GetCentreX(player.Shape);
        float ballX = playerCentre - ShapeUtils.getHalfWidth(ballshape);
        float ballY = player.Shape.Position.Y + player.Shape.Extent.Y + PADDLE_Y_OFFSET;
        ballshape.Position = new Vector2(ballX, ballY);
    }

}