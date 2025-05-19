namespace Breakout.GameComponents.PowerUps;

using System.Collections.Generic;
using Breakout.Entities;
using Breakout.Timers;
using DIKUArcade.Entities;

public class DoubleSpeedEffect : TimedPowerUps {
    private float scalar;
    private float originalSpeed; 
    
    public DoubleSpeedEffect(float duration, float scalar) : base(duration) {
        this.scalar = scalar;
    }
    
    public override void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        bool foundBall = false;
        
        balls.Iterate(ball => {
            if (!foundBall) {
                originalSpeed = ball.Speed;
                foundBall = true;
            }
            
            ball.Speed *= scalar;
        });
        
        if (!foundBall) {
            originalSpeed = 0.015f; 
        }
        
        Console.WriteLine($"[DoubleSpeedEffect] Applied: Original speed: {originalSpeed}, New speed: {originalSpeed * scalar}");
    }
    
    public override void Deactivate(Player player, EntityContainer<Ball> balls) {
        balls.Iterate(ball => {
            ball.Speed = originalSpeed;
        });
        
        Console.WriteLine("[DoubleSpeedEffect] Deactivated: Speed restored");
    }
}