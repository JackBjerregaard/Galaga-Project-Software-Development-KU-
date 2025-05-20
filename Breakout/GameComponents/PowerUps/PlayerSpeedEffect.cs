namespace Breakout.GameComponents.PowerUps;

using Breakout.Entities;
using Breakout.Timers;
using DIKUArcade.Entities;
using System;

public class PlayerSpeedEffect : TimedPowerUps {
    private const float DEFAULT_SPEED_SCALAR = 1.0f;  // Default multiplier, not the base movement speed

    private float scalar;
    private float originalSpeed;
    private bool isActive = false;

    // Use the same float-based timer as InfiniteBallsEffect
    private float elapsedTime = 0.0f;

    public PlayerSpeedEffect(float duration, float scalar) : base(duration) {
        this.scalar = scalar;
        Console.WriteLine($"[PlayerSpeedEffect] Created with duration: {duration} seconds, scalar: {scalar}x");
    }

    public override void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        elapsedTime = 0.0f;

        player.SpeedScalar = scalar;
        isActive = true;

        Console.WriteLine($"[PlayerSpeedEffect] ACTIVATED! Speed changed from {originalSpeed}x to {scalar}x for {Duration} seconds");
    }

    // Add an Update method like InfiniteBallsEffect has
    public void Update(float deltaTime, Player player, EntityContainer<Ball> balls) {
        if (!isActive)
            return;

        elapsedTime += deltaTime;

        // Optional: log progress occasionally
        if (Math.Floor(elapsedTime) != Math.Floor(elapsedTime - deltaTime)) {
            Console.WriteLine($"[PlayerSpeedEffect] Active for {elapsedTime:F1}/{Duration:F1} seconds");
        }
    }

    public override void Deactivate(Player player, EntityContainer<Ball> balls) {
        if (isActive) {
            const float DEFAULT_PLAYER_SPEED = 0.015f;
            player.SpeedScalar = DEFAULT_PLAYER_SPEED;
            isActive = false;

            Console.WriteLine($"[PlayerSpeedEffect] DEACTIVATED. Speed reset to hardcoded value: {DEFAULT_PLAYER_SPEED}");
        }
    }
}
