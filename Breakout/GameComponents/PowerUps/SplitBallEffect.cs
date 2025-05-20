namespace Breakout.GameComponents.PowerUps;

using System;
using System.Collections.Generic;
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
        
        foreach (var existingBall in activeBalls) {
            Vector2 existingPosition = Vector2.Zero;
            if (existingBall.Shape is DynamicShape existingShape) {
                existingPosition = existingShape.Position;
            }
            
            Ball newBall = BallFactory.CreateBall();
            
            if (newBall.Shape is DynamicShape newShape && existingPosition != Vector2.Zero) {
                newShape.Position = existingPosition;
            }
            
            balls.AddEntity(newBall);
            
            newBall.Launch();
        }
        
    }
}