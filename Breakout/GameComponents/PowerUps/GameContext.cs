namespace Breakout.GameComponents.PowerUps;

using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.Timers;
using DIKUArcade.Entities;

public class GameContext {
    public Player Player {
        get;
    }
    public EntityContainer<Ball> Balls {
        get;
    }
    public LevelTimer? Timer {
        get;
    }

    public GameContext(Player player, EntityContainer<Ball> balls, LevelTimer? timer) {
        if (player == null)
            throw new ArgumentNullException(nameof(player));
        if (balls == null)
            throw new ArgumentNullException(nameof(balls));

        Player = player;
        Balls = balls;
        Timer = timer;
    }
}