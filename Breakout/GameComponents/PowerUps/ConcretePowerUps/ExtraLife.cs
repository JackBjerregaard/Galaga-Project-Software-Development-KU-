namespace Breakout.GameComponents.PowerUps.ConcretePowerUps;

using System;
using Breakout.Entities;
using Breakout.Events;
using Breakout.Events.PowerUpEvents;
using Breakout.Timers;
using DIKUArcade.Entities;
using Handlers;

public class IncrementLivesEffect : IPowerUp {
    private const int MAX_LIVES = 10;
    private int livesToAdd;

    public IncrementLivesEffect(int livesToAdd = 1) {
        this.livesToAdd = livesToAdd;
    }

    public bool IsInstant => true;
    public float Duration => 0f;

    public void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null) {
        Console.WriteLine($"[IncrementLivesEffect] Creating event with livesToAdd={livesToAdd}");
        var addLivesEvent = new AddLivesEvent(livesToAdd, MAX_LIVES);
        BreakoutBus.GetBus().RegisterEvent(addLivesEvent);
        Console.WriteLine($"[IncrementLivesEffect] Event registered: Adding {livesToAdd} lives (max: {MAX_LIVES})");
    }
    public void Deactivate() {
    }
}