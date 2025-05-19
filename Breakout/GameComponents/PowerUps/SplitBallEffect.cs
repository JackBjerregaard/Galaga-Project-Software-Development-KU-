namespace Breakout.GameComponents.PowerUps;

using System.Numerics;
using Breakout.Entities;
using Breakout.Timers;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class SplitBallEffect : InstantPowerUpEffect {
    public override void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        List<Ball> activeBalls = new List<Ball>();
        
        balls.Iterate(ball => {
            if (ball.IsActive) {
                activeBalls.Add(ball);
            }
        });
        
        if (activeBalls.Count == 0) {
            return;
        }
        
        int ballsCreated = 0;
        
        foreach (var originBall in activeBalls) {
            float ballSize = originBall.Shape.Extent.X; 
            
            var ballShape = new DynamicShape(
                new Vector2(originBall.Shape.Position.X, originBall.Shape.Position.Y),
                new Vector2(ballSize, ballSize)
            );
            var newBall = new Ball(ballShape, originBall.Image);
            
            balls.AddEntity(newBall);
            
            newBall.Activate();
            
            newBall.Launch();
            
            ballsCreated++;
        }
    }
}