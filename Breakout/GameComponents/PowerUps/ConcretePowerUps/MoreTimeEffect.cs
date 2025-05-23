namespace Breakout.GameComponents.PowerUps.ConcretePowerUps;

using Breakout.Entities;
using DIKUArcade.Entities;
using Breakout.Timers;
using Breakout.Events;
using System;
using Breakout.Events.PowerUpEvents;

public class MoreTimeEffect : IPowerUp {
    private int secondsToAdd;
    private bool isApplied = false;

    public MoreTimeEffect(int secondsToAdd = 10) {
        this.secondsToAdd = secondsToAdd;
    }

    public bool IsInstant => true;
    public float Duration => 0f;

    public void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        if (isApplied)
            return;
        isApplied = true;

        Console.WriteLine($"[MoreTimeEffect] Creating event with secondsToAdd={secondsToAdd}");
        var addTimeEvent = new AddTimeEvent(secondsToAdd);
        BreakoutBus.GetBus().RegisterEvent(addTimeEvent);
        Console.WriteLine($"[MoreTimeEffect] Event registered: Adding {secondsToAdd} seconds to timer");
    }

    public void Deactivate() {
    }
}