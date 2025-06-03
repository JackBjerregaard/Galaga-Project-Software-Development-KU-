namespace Breakout.Handlers.PowerUps;

using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.Events;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps;
using Breakout.Handlers;
using Breakout.Timers;
using DIKUArcade.Entities;
using DIKUArcade.Events;

public class EventCoordinator {
    private readonly PowerUpActivator powerUpActivator;
    private readonly LivesManager livesManager;
    private readonly PlayerEffectManager playerEffectManager;
    private readonly GameEventBus eventBus;
    private readonly Player player;
    private readonly EntityContainer<Ball> balls;
    private LevelTimer? timer;

    public EventCoordinator(
        PowerUpActivator powerUpActivator,
        LivesManager livesManager,
        PlayerEffectManager playerEffectManager,
        GameEventBus eventBus,
        Player player,
        EntityContainer<Ball> balls,
        LevelTimer? timer) {
        this.powerUpActivator = powerUpActivator;
        this.livesManager = livesManager;
        this.playerEffectManager = playerEffectManager;
        this.eventBus = eventBus;
        this.player = player;
        this.balls = balls;
        this.timer = timer;

        SubscribeToEvents();
    }

    private void SubscribeToEvents() {
        eventBus.Subscribe<PowerUpCollectedEvent>(OnPowerUpCollected);
        eventBus.Subscribe<AddLivesEvent>(livesManager.HandleAddLives);
        eventBus.Subscribe<SpeedResetEvent>(playerEffectManager.HandleSpeedReset);
        eventBus.Subscribe<PlayerInvincibilityEndEvent>(playerEffectManager.HandleInvincibilityEnd);
        eventBus.Subscribe<ResetPlayerWidthEvent>(playerEffectManager.HandleWidthReset);
        eventBus.Subscribe<AddTimeEvent>(OnAddTimeEvent);
    }

    public void UnsubscribeFromEvents() {
        eventBus.Unsubscribe<PowerUpCollectedEvent>(OnPowerUpCollected);
        eventBus.Unsubscribe<AddLivesEvent>(livesManager.HandleAddLives);
        eventBus.Unsubscribe<SpeedResetEvent>(playerEffectManager.HandleSpeedReset);
        eventBus.Unsubscribe<PlayerInvincibilityEndEvent>(playerEffectManager.HandleInvincibilityEnd);
        eventBus.Unsubscribe<ResetPlayerWidthEvent>(playerEffectManager.HandleWidthReset);
        eventBus.Unsubscribe<AddTimeEvent>(OnAddTimeEvent);
    }

    private void OnPowerUpCollected(PowerUpCollectedEvent evt) {
        var context = new GameContext(player, balls, timer);
        powerUpActivator.ActivatePowerUp(evt, context);
    }
    private void OnAddTimeEvent(AddTimeEvent evt) {
        if (timer != null) {
            timer.AddTime(evt.SecondsToAdd);
            Console.WriteLine($"[EventCoordinator] Added {evt.SecondsToAdd} seconds. Timer now: {timer.GetRemainingSeconds()}s");
        } else {
            Console.WriteLine("[EventCoordinator] Timer is null, cannot add time");
        }
    }

    public void UpdateTimer(LevelTimer? newTimer) {
        this.timer = newTimer;
    }
}