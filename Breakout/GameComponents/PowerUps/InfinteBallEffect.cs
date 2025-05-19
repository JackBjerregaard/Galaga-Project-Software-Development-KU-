namespace Breakout.GameComponents.PowerUps;

using Breakout.Entities;
using Breakout.Timers;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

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
            var ball = BallFactory.CreateBall();
            
            balls.AddEntity(ball);
            
            ball.Activate();
            ball.Launch();
            
            timer = 0.0f;
            
        }
    }
}