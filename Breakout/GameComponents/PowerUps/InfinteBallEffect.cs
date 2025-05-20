namespace Breakout.GameComponents.PowerUps;

using System;
using Breakout.Entities;
using Breakout.Timers;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using System.Numerics;

public class InfiniteBallsEffect : TimedPowerUps {
    private float cooldown = 0.5f;
    private float timer = 0.0f;
    private bool isActive = false;
    
    public InfiniteBallsEffect(float duration) : base(duration) {
    }

    public override void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        isActive = true;
    }
    
    public override void Deactivate(Player player, EntityContainer<Ball> balls) {
        isActive = false;
        timer = 0.0f;
    }
    
    public void Update(float deltaTime, Player player, EntityContainer<Ball> balls) {
        if (!isActive) return;
        
        timer += deltaTime;
        
        if (timer >= cooldown) {
            var newBall = BallFactory.CreateBall();
            
            if (newBall.Shape is DynamicShape newShape) {
                float ballWidth = newShape.Extent.X;
                float ballX = player.GetPosition().X+ player.Shape.Extent.X/ 2 - ballWidth / 2;
                float ballY = player.GetPosition().Y + 0.03f; 
                
                newShape.Position = new Vector2(ballX, ballY);
            }
            
            balls.AddEntity(newBall);
            newBall.Launch();
            timer = 0.0f;
            
        }
    }
}