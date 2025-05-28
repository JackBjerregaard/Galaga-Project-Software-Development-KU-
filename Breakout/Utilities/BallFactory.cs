namespace Breakout.Utilities;

using System.Numerics;
using Breakout.Entities.Ball;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public static class BallFactory {
    public static Ball CreateBall() {
        float ballSize = 0.03f;
        Vector2 ballposition = new Vector2(0.5f - ballSize / 2, 0.15f);
        var ballshape = new DynamicShape(ballposition, new Vector2(ballSize, ballSize));
        var ball = new Ball(ballshape, new Image("Breakout.Assets.Images.ball2.png"));
        return ball;
    }
}