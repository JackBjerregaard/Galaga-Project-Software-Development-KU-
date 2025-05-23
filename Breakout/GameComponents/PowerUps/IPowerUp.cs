namespace Breakout.GameComponents.PowerUps;

using Breakout.Entities;
using Breakout.GameComponents;
using Breakout.Timers;
using DIKUArcade.Entities;

public interface IPowerUp {
    void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null);
}