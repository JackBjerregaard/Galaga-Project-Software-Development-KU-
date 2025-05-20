namespace Breakout.Handlers;

using System.Diagnostics.Tracing;
using System.Security.Cryptography.X509Certificates;
using Breakout.Entities;
using Breakout.Events;
using Breakout.GameComponents;
using Breakout.GameComponents.PowerUps;
using Breakout.Timers;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Timers;

public static class PowerUpHandler {
    public static Player? Player {
        get;
        set;
    }
    public static EntityContainer<Ball>? balls {
        get;
        set;
    }
    public static LevelTimer? Timer {
        get;
        set;
    }
    public static Lives? LivesHandler {
        get;
        set;
    }
    private static Dictionary<string, TimedPowerUps> activeEffects = new();

    public static void HandlePowerUpCollected(PowerUpCollectedEvent evt) {
        Console.WriteLine($"[PowerUpHandler] Power-up collected: {evt.Type}");

        if (Player == null || balls == null) {
            return;
        }
        IPowerUp effect = CreatePowerUp(evt.Type);
        effect.applyPowerUp(Player, balls, Timer);
        if (!effect.IsInstant && effect is TimedPowerUps timedEffect) {

            if (activeEffects.ContainsKey(evt.Type)) {
                activeEffects[evt.Type].Deactivate(Player, balls);
                activeEffects.Remove(evt.Type);
            }
            activeEffects[evt.Type] = timedEffect;

            BreakoutBus.GetBus().RegisterTimedEvent(
                new PowerUpDeactivateEvent(evt.Type),
                TimePeriod.NewSeconds(timedEffect.Duration)
            );
        }
    }
    public static void ProcessPowerUpDeactivate(PowerUpDeactivateEvent evt) {
        string effectType = evt.PowerUpType;

        if (activeEffects.ContainsKey(effectType) && Player != null && balls != null) {
            activeEffects[effectType].Deactivate(Player, balls);
            activeEffects.Remove(effectType);
            Console.WriteLine($"[PowerUpHandler] Power-up {effectType} is now off");
        }
    }
private static IPowerUp CreatePowerUp(string type) {
    switch (type) {
        case "LifePickUp":
            return new ExtraLife(); //works fine, just ui not being updated properly until ball exits screen 
        case "SpeedPickup":
            return new PlayerSpeedEffect(10.0f, 5.5f); //implement gametimer 
        case "HalfSpeedPowerUp":
            return new DoubleSpeedEffect(8.0f, 2.0f);//no work need to implement gametimer  
        case "SplitPowerUp":
            return new SplitBallEffect();//works  
        case "ExtraBallPowerUp":
            return new InfiniteBallsEffect(7.0f);//works  need to implement gametimer  
        default:
            return new ExtraLife();
    }
}
    public static void Update(float deltaTime) {
    if (Player == null || balls == null)
        return;

    foreach (var effect in activeEffects.Values) {
        if (effect is InfiniteBallsEffect infiniteBallsEffect) {
            infiniteBallsEffect.Update(deltaTime, Player, balls);
        }

        if (effect is PlayerSpeedEffect playerSpeedEffect) {
            playerSpeedEffect.Update(deltaTime, Player, balls);
        }
    }
}
}