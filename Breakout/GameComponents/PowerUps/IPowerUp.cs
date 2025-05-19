namespace Breakout.GameComponents.PowerUps;

using Entities;
using DIKUArcade.Entities;
using Breakout.Timers;

public interface IPowerUp {
    void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null);
    void Deactivate(Player player, EntityContainer<Ball> balls);
    bool IsInstant {
        get;
    }
    float Duration {
        get;
    }
}