namespace Breakout.GameComponents.PowerUps.PowerUpEffect;

using System;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps;

public class IncrementLivesEffect : IEffect {
    private bool isApplied = false;

    public void Activate(GameContext context) {
        if (isApplied)
            return;
        isApplied = true;

        var addLivesEvent = new AddLivesEvent(1, 10);
        BreakoutBus.GetBus().RegisterEvent(addLivesEvent);
    }


}