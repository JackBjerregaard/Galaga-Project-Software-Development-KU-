namespace Breakout.GameComponents;

using Breakout.Entities;
using DIKUArcade.Entities;
using DIKUArcade.Timers;

public interface IGameEffect {
    void Apply(Player player, EntityContainer<Ball> balls, GameTimer? timer = null);
    void Deactivate(Player player, EntityContainer<Ball> balls);
    bool isInstant {
        get;
    }
    float duration {
        get;
    }
}