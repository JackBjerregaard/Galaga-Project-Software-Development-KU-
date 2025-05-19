namespace Breakout.GameComponents.PowerUps;

using Breakout.Entities;
using Breakout.Timers;
using DIKUArcade.Entities;

public class PlayerSpeedEffect : TimedPowerUps {
    private float scalar;
    private float originalSpeed;

    public PlayerSpeedEffect(float duration, float scalar): base(duration) {
        this.scalar = scalar;
    }
    public override void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        originalSpeed = player.SpeedScalar;
        player.SpeedScalar = scalar;
    }
    public override void Deactivate(Player player, EntityContainer<Ball> balls) {
        player.SpeedScalar = originalSpeed; 
    }
}