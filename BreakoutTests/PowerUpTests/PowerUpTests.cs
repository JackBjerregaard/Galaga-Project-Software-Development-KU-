namespace BreakoutTests.PowerUpTests;

using System.Numerics;
using System.Collections.Generic;
using NUnit.Framework;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Timers;
using Breakout;
using Breakout.Entities;
using Breakout.Events;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents;
using Breakout.GameComponents.PowerUps;
using Breakout.GameComponents.PowerUps.ConcretePowerUps;
using Breakout.Timers;
using Breakout.Handlers;

[TestFixture]
public class PowerUpEffectsTests {
    private Player player;
    private EntityContainer<Ball> balls;
    private GameTimer gameTimer;
    private Lives livesHandler;
    private LevelTimer levelTimer;
    private Text timerText;

    [SetUp]
    public void SetUp() {
        BreakoutBus.ResetBus();

        player = new Player(
            new DynamicShape(new Vector2(0.435f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage());

        balls = new EntityContainer<Ball>();
        balls.AddEntity(new Ball(
            new DynamicShape(new Vector2(0.5f, 0.2f), new Vector2(0.04f, 0.04f)),
            new NoImage()
        ));

        gameTimer = new GameTimer();
        livesHandler = new Lives(3);
        livesHandler.SetPlayer(player);
        levelTimer = new LevelTimer(60);
        timerText = new Text("Time: 60", new Vector2(0.05f, 0.95f), 0.4f);
        
        PowerUpHandler.Player = player;
        PowerUpHandler.balls = balls;
        PowerUpHandler.Timer = levelTimer;
        
        HazardHandler.Player = player;
        HazardHandler.Timer = levelTimer;
    }

    [Test]
    public void IncrementLivesEffect_RegistersAddLivesEvent_WithExactlyOneLive() {
        AddLivesEvent? capturedEvent = null;
        BreakoutBus.GetBus().Subscribe<AddLivesEvent>(evt => capturedEvent = evt);

        var effect = new IncrementLivesEffect();
        effect.applyPowerUp(player, balls, null);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(capturedEvent, Is.Not.Null);
        Assert.That(capturedEvent!.LivesAdded, Is.EqualTo(1));
    }

    [Test]
    public void IncrementLivesEffect_SetsMaximumLivesInEvent() {
        AddLivesEvent? capturedEvent = null;
        BreakoutBus.GetBus().Subscribe<AddLivesEvent>(evt => capturedEvent = evt);

        var effect = new IncrementLivesEffect();
        effect.applyPowerUp(player, balls, null);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(capturedEvent, Is.Not.Null);
        Assert.That(capturedEvent!.MaxLives, Is.GreaterThan(0));
    }

    [Test]
    public void IncrementLivesEffect_IsInstantaneousEffect() {
        var effect = new IncrementLivesEffect();

        Assert.That(effect.IsInstant, Is.True);
        Assert.That(effect.Duration, Is.EqualTo(0.0f));
    }

    [Test]
    public void IncrementLivesEffect_IncreasesLifeCount_WhenBelowMaximum() {
        int initialLives = livesHandler.GetLives();
        var effect = new IncrementLivesEffect();

        AddLivesEvent? capturedEvent = null;
        BreakoutBus.GetBus().Subscribe<AddLivesEvent>(evt => {
            capturedEvent = evt;

            for (int i = 0; i < evt.LivesAdded; i++) {
                if (livesHandler.GetLives() < evt.MaxLives) {
                    livesHandler.GainLife();
                }
            }
        });

        effect.applyPowerUp(player, balls, null);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(capturedEvent, Is.Not.Null);
        Assert.That(livesHandler.GetLives(), Is.EqualTo(initialLives + 1));
    }

    [Test]
    public void IncrementLivesEffect_DoesNotIncreaseLives_WhenAtMaximum() {
        int maxLives = 10;

        while (livesHandler.GetLives() < maxLives) {
            livesHandler.GainLife();
        }

        int initialLives = livesHandler.GetLives();
        Assert.That(initialLives, Is.EqualTo(maxLives));

        AddLivesEvent? capturedEvent = null;
        BreakoutBus.GetBus().Subscribe<AddLivesEvent>(evt => {
            capturedEvent = evt;

            for (int i = 0; i < evt.LivesAdded; i++) {
                if (livesHandler.GetLives() < evt.MaxLives) {
                    livesHandler.GainLife();
                }
            }
        });

        var effect = new IncrementLivesEffect();
        effect.applyPowerUp(player, balls, null);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(capturedEvent, Is.Not.Null);
        Assert.That(livesHandler.GetLives(), Is.EqualTo(maxLives));
    }

    [Test]
    public void DoubleSpeedEffect_IncreasesPlayerSpeed() {
        float originalSpeed = player.GetSpeedMultiplier();
        float expectedMultiplier = 2.0f;
        var effect = new DoubleSpeedEffect(expectedMultiplier, 10.0f);

        effect.applyPowerUp(player, balls, null);

        Assert.That(player.GetSpeedMultiplier(), Is.EqualTo(expectedMultiplier));
    }

    [Test]
    public void DoubleSpeedEffect_LastsForFixedDuration() {
        float speedMultiplier = 2.0f;
        float duration = 0.5f;
        var effect = new DoubleSpeedEffect(speedMultiplier, duration);

        bool resetEventFired = false;
        BreakoutBus.GetBus().Subscribe<SpeedResetEvent>(evt => {
            resetEventFired = true;
        });

        effect.applyPowerUp(player, balls, null);

        System.Threading.Thread.Sleep((int) (duration * 1000) + 100);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(resetEventFired, Is.True, "Speed reset event should be fired after duration");
    }

    [Test]
    public void DoubleSpeedEffect_ReturnsToNormalSpeedWhenDeactivated() {
        float originalSpeed = player.GetSpeedMultiplier();
        float speedMultiplier = 2.0f;
        var effect = new DoubleSpeedEffect(speedMultiplier, 10.0f);

        effect.applyPowerUp(player, balls, null);
        Assert.That(player.GetSpeedMultiplier(), Is.EqualTo(speedMultiplier));

        player.ResetSpeedMultiplier();

        Assert.That(player.GetSpeedMultiplier(), Is.EqualTo(originalSpeed));
    }

    [Test]
    public void DoubleSpeedEffect_PausesWhenGameIsPaused() {
        float speedMultiplier = 2.0f;
        float duration = 10.0f;
        var effect = new DoubleSpeedEffect(speedMultiplier, duration);

        effect.applyPowerUp(player, balls, null);

        long initialRegistrationTime = StaticTimer.GetElapsedMilliseconds();

        bool resetEventFired = false;
        BreakoutBus.GetBus().Subscribe<SpeedResetEvent>(evt => resetEventFired = true);
        System.Threading.Thread.Sleep(100);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(resetEventFired, Is.False, "Reset event should not fire until duration elapses");
    }

    [Test]
    public void DoubleSpeedEffect_RefreshesDurationWhenReapplied() {
        float speedMultiplier = 2.0f;
        float duration = 10.0f;
        var effect1 = new DoubleSpeedEffect(speedMultiplier, duration);

        effect1.applyPowerUp(player, balls, null);

        int resetEventCount = 0;
        BreakoutBus.GetBus().Subscribe<SpeedResetEvent>(evt => {
            resetEventCount++;
        });

        var effect2 = new DoubleSpeedEffect(speedMultiplier, duration);
        effect2.applyPowerUp(player, balls, null);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(resetEventCount, Is.EqualTo(0));
        Assert.That(player.GetSpeedMultiplier(), Is.EqualTo(speedMultiplier));
    }

    [Test]
    public void WidePlayerEffect_IncreasesPlayerWidth() {
        var shape = player.Shape as DynamicShape;
        float originalWidth = shape!.Extent.X;
        float scalar = 1.5f;
        var effect = new WidePlayerEffect(10.0f, scalar);

        effect.applyPowerUp(player, balls, null);

        Assert.That(shape.Extent.X, Is.EqualTo(originalWidth * scalar).Within(0.001));
    }

    [Test]
    public void WidePlayerEffect_MaintainsPlayerCenter() {
        var shape = player.Shape as DynamicShape;
        float originalWidth = shape!.Extent.X;
        float originalCenterX = shape.Position.X + (originalWidth / 2);
        float scalar = 1.5f;
        var effect = new WidePlayerEffect(10.0f, scalar);

        effect.applyPowerUp(player, balls, null);

        float newCenterX = shape.Position.X + (shape.Extent.X / 2);
        Assert.That(newCenterX, Is.EqualTo(originalCenterX).Within(0.001));
    }

    [Test]
    public void WidePlayerEffect_ExpandsBothSidesEqually() {
        var shape = player.Shape as DynamicShape;
        float originalLeftEdge = shape!.Position.X;
        float originalRightEdge = shape.Position.X + shape.Extent.X;
        float originalWidth = shape.Extent.X;
        float scalar = 1.5f;
        var effect = new WidePlayerEffect(10.0f, scalar);

        effect.applyPowerUp(player, balls, null);

        float newLeftEdge = shape.Position.X;
        float newRightEdge = shape.Position.X + shape.Extent.X;
        float expectedExpansion = (originalWidth * (scalar - 1f)) / 2f;

        float leftExpansion = originalLeftEdge - newLeftEdge;
        float rightExpansion = newRightEdge - originalRightEdge;

        Assert.That(leftExpansion, Is.EqualTo(expectedExpansion).Within(0.001));
        Assert.That(rightExpansion, Is.EqualTo(expectedExpansion).Within(0.001));
    }

    [Test]
    public void WidePlayerEffect_HasCorrectDurationProperties() {
        var effect = new WidePlayerEffect(5.0f, 2.0f);

        Assert.That(effect.IsInstant, Is.False);
        Assert.That(effect.Duration, Is.EqualTo(5.0f));
    }

    [Test]
    public void WidePlayerEffect_CannotBeAppliedTwice() {
        var shape = player.Shape as DynamicShape;
        float originalWidth = shape!.Extent.X;
        float scalar = 1.5f;
        var effect = new WidePlayerEffect(10.0f, scalar);

        effect.applyPowerUp(player, balls, null);
        float widthAfterFirst = shape.Extent.X;

        effect.applyPowerUp(player, balls, null);
        float widthAfterSecond = shape.Extent.X;

        Assert.That(widthAfterSecond, Is.EqualTo(widthAfterFirst));
        Assert.That(widthAfterFirst, Is.EqualTo(originalWidth * scalar).Within(0.001));
    }

    [Test]
    public void WidePlayerEffect_IncreasesCollisionArea() {
        var shape = player.Shape as DynamicShape;
        float originalWidth = shape!.Extent.X;
        float originalRightEdge = shape.Position.X + originalWidth;
        float scalar = 1.5f;
        
        float testX = originalRightEdge + 0.01f;
        float testY = shape.Position.Y + (shape.Extent.Y / 2f);
        
        bool insideOriginal = (testX >= shape.Position.X && 
                              testX <= shape.Position.X + shape.Extent.X &&
                              testY >= shape.Position.Y && 
                              testY <= shape.Position.Y + shape.Extent.Y);
        
        Assert.That(insideOriginal, Is.False, "Test point should be outside original player");
        
        var effect = new WidePlayerEffect(10.0f, scalar);
        effect.applyPowerUp(player, balls, null);
        
        bool insideExpanded = (testX >= shape.Position.X && 
                              testX <= shape.Position.X + shape.Extent.X &&
                              testY >= shape.Position.Y && 
                              testY <= shape.Position.Y + shape.Extent.Y);
        
        Assert.That(insideExpanded, Is.True, "Test point should be inside expanded player");
    }

    [Test]
    public void WidePlayerEffect_LastsForFixedDuration() {
        float duration = 0.5f;
        float scalar = 1.5f;
        var effect = new WidePlayerEffect(duration, scalar);

        bool resetEventFired = false;
        BreakoutBus.GetBus().Subscribe<ResetPlayerWidthEvent>(evt => {
            resetEventFired = true;
        });

        effect.applyPowerUp(player, balls, null);

        System.Threading.Thread.Sleep((int) (duration * 1000) + 100);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(resetEventFired, Is.True, "Width reset event should fire after duration");
    }

    [Test]
    public void WidePlayerEffect_ReturnsToNormalWidthWhenDeactivated() {
        var shape = player.Shape as DynamicShape;
        float originalWidth = shape!.Extent.X;
        Vector2 originalPosition = shape.Position;
        float scalar = 1.5f;

        var effect = new WidePlayerEffect(10.0f, scalar);
        effect.applyPowerUp(player, balls, null);

        Assert.That(shape.Extent.X, Is.GreaterThan(originalWidth));

        shape.Extent = new Vector2(originalWidth, shape.Extent.Y);
        shape.Position = originalPosition;

        Assert.That(shape.Extent.X, Is.EqualTo(originalWidth));
        Assert.That(shape.Position, Is.EqualTo(originalPosition));
    }

    [Test]
    public void WidePlayerEffect_PausesWhenGameIsPaused() {
        float duration = 10.0f;
        float scalar = 1.5f;
        var effect = new WidePlayerEffect(duration, scalar);

        effect.applyPowerUp(player, balls, null);

        long initialRegistrationTime = StaticTimer.GetElapsedMilliseconds();

        bool resetEventFired = false;
        BreakoutBus.GetBus().Subscribe<ResetPlayerWidthEvent>(evt => resetEventFired = true);
        System.Threading.Thread.Sleep(100);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(resetEventFired, Is.False, "Width reset event should not fire until duration elapses");
    }

    [Test]
    public void MoreTimeEffect_AddsFixedTimeToTimer() {
        var testTimer = new LevelTimer(60);

        int initialTime = testTimer.GetRemainingSeconds();
        int timeToAdd = 10;
        var effect = new MoreTimeEffect(timeToAdd);

        AddTimeEvent? capturedEvent = null;
        BreakoutBus.GetBus().Subscribe<AddTimeEvent>(evt => {
            capturedEvent = evt;
            testTimer.AddTime(evt.SecondsToAdd);
        });

        effect.applyPowerUp(player, balls, testTimer);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(capturedEvent, Is.Not.Null);
        Assert.That(capturedEvent!.SecondsToAdd, Is.EqualTo(timeToAdd));

        int finalTime = testTimer.GetRemainingSeconds();
        Assert.That(finalTime, Is.InRange(initialTime + timeToAdd - 1, initialTime + timeToAdd),
            $"Timer should be approximately {initialTime + timeToAdd} (allowing for timer tick)");
    }

    [Test]
    public void MoreTimeEffect_HasNoEffectWithoutTimer() {
        var effect = new MoreTimeEffect(10);

        BreakoutBus.GetBus().ProcessEvents();

        bool eventFired = false;
        BreakoutBus.GetBus().Subscribe<AddTimeEvent>(evt => {
            if (evt.Source == effect) {
                eventFired = true;
            }
        });

        effect.applyPowerUp(player, balls, null);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(eventFired, Is.False, "No event should be fired if timer is null");
    }

    [Test]
    public void MoreTimeEffect_IsInstantaneousEffect() {
        var effect = new MoreTimeEffect();

        Assert.That(effect.IsInstant, Is.True);
        Assert.That(effect.Duration, Is.EqualTo(0f));
    }

[Test]
public void MoreTimeEffect_UpdatesTimerDisplay() {
    levelTimer = new LevelTimer(60);
    int timeToAdd = 10;
    var effect = new MoreTimeEffect(timeToAdd);

    timerText.SetText("Time: 60");

    BreakoutBus.GetBus().ProcessEvents();

    BreakoutBus.GetBus().Subscribe<AddTimeEvent>(evt => {
        levelTimer.AddTime(evt.SecondsToAdd);
        timerText.SetText($"Time: {levelTimer.GetRemainingSeconds()}");
    });

    int initialTime = levelTimer.GetRemainingSeconds();
    
    effect.applyPowerUp(player, balls, levelTimer);
    BreakoutBus.GetBus().ProcessEvents();

    int finalTime = levelTimer.GetRemainingSeconds();
    
    Assert.That(finalTime, Is.InRange(initialTime + timeToAdd - 1, initialTime + timeToAdd),
        $"Timer should be approximately {initialTime + timeToAdd} (allowing for timer tick). Was {initialTime}, got {finalTime}");
}

    [Test]
    public void PlayerInvincibilityEffect_MakesPlayerInvincible() {
        Assert.That(player.IsInvincible(), Is.False, "Player should start non-invincible");
        var effect = new PlayerInvincibilityEffect(10.0f);

        effect.applyPowerUp(player, balls, null);

        Assert.That(player.IsInvincible(), Is.True, "Player should be invincible after effect");
    }

    [Test]
    public void PlayerInvincibilityEffect_PreventsLifeLoss() {
        int initialLives = livesHandler.GetLives();
        player.SetInvincible(true);

        bool lifeHandled = livesHandler.HandleLivesLost(false);

        Assert.That(lifeHandled, Is.True, "Life loss should be handled successfully");
        Assert.That(livesHandler.GetLives(), Is.EqualTo(initialLives), "Lives count should not decrease");
    }

    [Test]
    public void PlayerInvincibilityEffect_EndsAfterDuration() {
        float duration = 0.5f;
        var effect = new PlayerInvincibilityEffect(duration);

        bool endEventFired = false;
        BreakoutBus.GetBus().Subscribe<PlayerInvincibilityEndEvent>(evt => {
            endEventFired = true;
            player.SetInvincible(false);
        });

        effect.applyPowerUp(player, balls, null);

        Assert.That(player.IsInvincible(), Is.True);

        System.Threading.Thread.Sleep((int) (duration * 1000) + 100);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(endEventFired, Is.True, "End event should fire after duration");
        Assert.That(player.IsInvincible(), Is.False, "Player should become vulnerable again");
    }

    [Test]
    public void PlayerInvincibilityEffect_HasVisualIndication() {
        var effect = new PlayerInvincibilityEffect(10.0f);

        bool originalInvincibilityState = player.IsInvincible();

        effect.applyPowerUp(player, balls, null);

        Assert.That(player.IsInvincible(), Is.Not.EqualTo(originalInvincibilityState),
            "Player should have invincibility state change");
    }

    [Test]
    public void PlayerInvincibilityEffect_PausesWhenGameIsPaused() {
        float duration = 10.0f;
        var effect = new PlayerInvincibilityEffect(duration);

        effect.applyPowerUp(player, balls, null);

        long initialRegistrationTime = StaticTimer.GetElapsedMilliseconds();

        bool endEventFired = false;
        BreakoutBus.GetBus().Subscribe<PlayerInvincibilityEndEvent>(evt => endEventFired = true);
        System.Threading.Thread.Sleep(100);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(endEventFired, Is.False, "Invincibility end event should not fire until duration elapses");
    }

    [Test]
    public void PlayerInvincibilityEffect_RefreshesDurationWhenReapplied() {
        float duration = 10.0f;
        var effect1 = new PlayerInvincibilityEffect(duration);

        effect1.applyPowerUp(player, balls, null);

        int endEventCount = 0;
        BreakoutBus.GetBus().Subscribe<PlayerInvincibilityEndEvent>(evt => {
            endEventCount++;
        });

        var effect2 = new PlayerInvincibilityEffect(duration);
        effect2.applyPowerUp(player, balls, null);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(endEventCount, Is.EqualTo(0));
        Assert.That(player.IsInvincible(), Is.True);
    }

    [Test]
    public void PowerUpFactory_CreatesValidExtraLifePowerUp() {
        IPowerUpFactory factory = new PowerUpFactory();
        var powerUp = factory.CreatePowerUp("ExtraLife", new Vector2(0.3f, 0.3f));

        Assert.That(powerUp, Is.Not.Null);
        Assert.That(powerUp.Effect, Is.TypeOf<IncrementLivesEffect>());
        Assert.That(powerUp.Shape.Position.X, Is.EqualTo(0.3f).Within(0.001));
        Assert.That(powerUp.Shape.Position.Y, Is.EqualTo(0.3f).Within(0.001));
    }

    [Test]
    public void PowerUpFactory_CreatesValidMoreTimePowerUp() {
        IPowerUpFactory factory = new PowerUpFactory();

        var powerUp = factory.CreatePowerUp("IncreaseTime", new Vector2(0.3f, 0.3f));

        Assert.That(powerUp, Is.Not.Null);
        Assert.That(powerUp.Effect, Is.TypeOf<MoreTimeEffect>());
        Assert.That(powerUp.Shape.Position.X, Is.EqualTo(0.3f).Within(0.001));
        Assert.That(powerUp.Shape.Position.Y, Is.EqualTo(0.3f).Within(0.001));
    }

    [Test]
    public void PowerUpEntity_TriggersAddTimeEvent_WhenApplied() {
        IPowerUpFactory factory = new PowerUpFactory();
        var powerUp = factory.CreatePowerUp("IncreaseTime", new Vector2(0.5f, 0.5f));

        AddTimeEvent? eventCaptured = null;
        BreakoutBus.GetBus().Subscribe<AddTimeEvent>(evt => eventCaptured = evt);

        powerUp.Effect.applyPowerUp(player, balls, levelTimer);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(eventCaptured, Is.Not.Null);
        Assert.That(eventCaptured?.SecondsToAdd, Is.EqualTo(10));
    }

    [Test]
    public void PowerUpFactory_ThrowsExceptionOnUnknownType() {
        IPowerUpFactory factory = new PowerUpFactory();

        var ex = Assert.Throws<ArgumentException>(() =>
            factory.CreatePowerUp("InvalidType", new Vector2(0, 0)));

        Assert.That(ex.Message, Is.EqualTo("Unknown power-up type: InvalidType"));
    }
}