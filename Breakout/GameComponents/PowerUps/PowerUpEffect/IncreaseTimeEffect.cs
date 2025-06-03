namespace Breakout.GameComponents.PowerUps.PowerUpEffect;

using System;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps;

public class IncreaseTimeEffect : IEffect {
    private int secondsToAdd;
    private bool isApplied = false;

    public IncreaseTimeEffect(int secondsToAdd = 10) {
        this.secondsToAdd = secondsToAdd;
    }

    public void Activate(GameContext context) {
        if (isApplied)
            return;
        isApplied = true;

        Console.WriteLine($"[MoreTimeEffect] Creating event with secondsToAdd={secondsToAdd}");
        var addTimeEvent = new AddTimeEvent(secondsToAdd);
        BreakoutBus.GetBus().RegisterEvent(addTimeEvent);
        Console.WriteLine($"[MoreTimeEffect] Event registered: Adding {secondsToAdd} seconds to timer");
    }


}