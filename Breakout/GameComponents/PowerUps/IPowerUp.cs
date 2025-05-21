namespace Breakout.GameComponents.PowerUps;

using DIKUArcade.Entities;
using Breakout.Entities;
using Breakout.Timers;
using Breakout.GameComponents;

public interface IPowerUp {
    void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null);
    }
    // This is an instant effect, so these properties reflect that