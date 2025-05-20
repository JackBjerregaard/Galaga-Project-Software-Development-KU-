namespace Breakout.GameComponents.PowerUps;

using Breakout.Entities;
using Breakout.Timers;
using DIKUArcade.Entities;
using System;

public class PlayerSpeedEffect : TimedPowerUps {
    private const float DEFAULT_SPEED_SCALAR = 1.0f; 

    private float scalar;
    private float originalSpeedScalar;
    private bool isActive = false;

    private float elapsedTime = 0.0f;

    public PlayerSpeedEffect(float duration, float scalar) : base(duration) {
        this.scalar = scalar;
        Console.WriteLine($"[PlayerSpeedEffect] Created with duration: {duration} seconds, scalar: {scalar}x");
    }

    public override void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        elapsedTime = 0.0f;
        
        originalSpeedScalar = player.SpeedScalar;
        
        player.SpeedScalar = originalSpeedScalar * scalar;
        isActive = true;

        Console.WriteLine($"[PlayerSpeedEffect] ACTIVATED! SpeedScalar changed from {originalSpeedScalar} to {player.SpeedScalar} for {Duration} seconds");
    }

    public void Update(float deltaTime, Player player, EntityContainer<Ball> balls) {
        if (!isActive)
            return;

        elapsedTime += deltaTime;
        
        if (elapsedTime >= Duration) {
            Deactivate(player, balls);
        }
    }

    public override void Deactivate(Player player, EntityContainer<Ball> balls) {
        if (isActive) {
            player.SpeedScalar = originalSpeedScalar;
            isActive = false;

            Console.WriteLine($"[PlayerSpeedEffect] DEACTIVATED. SpeedScalar reset to original value: {originalSpeedScalar}");
        }
    }
}