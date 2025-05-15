namespace Breakout.GameComponents.Hazards;

using Breakout.Entities;
using DIKUArcade.Timers;

public interface IHazardEffect {
    void Apply(Player player, GameTimer timer);
}