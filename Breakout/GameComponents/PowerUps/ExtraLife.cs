namespace Breakout.GameComponents.PowerUps;

using Breakout.Entities;
using DIKUArcade.Entities;
using Breakout.Timers;
using Handlers;

public class ExtraLife : InstantPowerUpEffect {
    private const int MAX_LIVES = 10;

    public override void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        var livesHandler = PowerUpHandler.LivesHandler;

        if (livesHandler != null) {
            if (livesHandler.GetLives() < MAX_LIVES) {
                livesHandler.GainLife();
            }
        }
    
    }
}