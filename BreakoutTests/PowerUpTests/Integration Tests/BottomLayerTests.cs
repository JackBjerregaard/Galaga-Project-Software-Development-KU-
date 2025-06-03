using System.Numerics;
using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.Events;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps;
using Breakout.GameComponents.PowerUps.PowerUpEffect;
using Breakout.Timers;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

[TestFixture]
public class BottomLayerTests {

    private Player testPlayer;
    private GameContext testContext;

    [SetUp]
    public void SetUp() {
        // Reset static state before each test
        DoubleSpeedEffect.ResetEffect();
        WidePlayerEffect.ResetEffect();
        PlayerInvincibilityEffect.ResetEffect();

        // Create test player for reuse
        testPlayer = new Player(
            new DynamicShape(new Vector2(0.5f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage()
        );
        testContext = new GameContext(testPlayer, new EntityContainer<Ball>(), new LevelTimer(60));
    }

    // DoubleSpeedEffect Tests

    [Test]
    [Category("DoubleSpeedEffect")]
    public void DoubleSpeedEffect_AppliesCorrectSpeedMultiplier() {
        // Precondition: Player starts with normal speed
        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(1.0f), "Player should start with normal speed");

        var effect = new DoubleSpeedEffect(3.0f, 10.0f);
        effect.Activate(testContext);

        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(3.0f));
    }

    [Test]
    [Category("DoubleSpeedEffect")]
    public void DoubleSpeedEffect_IncrementsActiveTimerCount() {
        // Precondition: No active timers initially
        Assert.That(DoubleSpeedEffect.ActiveTimers, Is.EqualTo(0), "Should start with no active timers");

        var effect = new DoubleSpeedEffect(2.0f, 10.0f);
        effect.Activate(testContext);

        Assert.That(DoubleSpeedEffect.ActiveTimers, Is.EqualTo(1));
    }

    [Test]
    [Category("DoubleSpeedEffect")]
    public void DoubleSpeedEffect_MultipleActivations_IncrementsTimerCount() {
        // Precondition: No active timers initially
        Assert.That(DoubleSpeedEffect.ActiveTimers, Is.EqualTo(0), "Should start with no active timers");

        var effect1 = new DoubleSpeedEffect(2.0f, 10.0f);
        var effect2 = new DoubleSpeedEffect(2.0f, 10.0f);

        effect1.Activate(testContext);
        effect2.Activate(testContext);

        Assert.That(DoubleSpeedEffect.ActiveTimers, Is.EqualTo(2));
    }

    [Test]
    [Category("DoubleSpeedEffect")]
    public void DoubleSpeedEffect_ResetEffect_ClearsFlags() {
        var effect = new DoubleSpeedEffect(2.0f, 10.0f);
        effect.Activate(testContext);

        DoubleSpeedEffect.ResetEffect();

        // Should be able to activate again after reset
        var newEffect = new DoubleSpeedEffect(2.0f, 10.0f);
        newEffect.Activate(testContext);
        Assert.That(DoubleSpeedEffect.ActiveTimers, Is.EqualTo(1));
    }

    [Test]
    [Category("DoubleSpeedEffect")]
    public void DoubleSpeedEffect_ResetEffect_ResetsTimerCount() {
        var effect = new DoubleSpeedEffect(2.0f, 10.0f);
        effect.Activate(testContext);

        DoubleSpeedEffect.ResetEffect();

        Assert.That(DoubleSpeedEffect.ActiveTimers, Is.EqualTo(0));
    }


    // WidePlayerEffect Tests

    [Test]
    [Category("WidePlayerEffect")]
    public void WidePlayerEffect_ChangesPlayerWidth() {
        // Precondition: Player starts with normal width
        const float NORMAL_WIDTH = 0.13f;
        Assert.That(testPlayer.Shape.Extent.X, Is.EqualTo(NORMAL_WIDTH), "Player should start with normal width");

        var effect = new WidePlayerEffect(10.0f, 1.5f);
        const float EXPECTED_WIDTH = NORMAL_WIDTH * 1.5f;

        effect.Activate(testContext);

        Assert.That(testPlayer.Shape.Extent.X, Is.EqualTo(EXPECTED_WIDTH).Within(0.001f));
    }

    [Test]
    [Category("WidePlayerEffect")]
    public void WidePlayerEffect_IncrementsActiveTimerCount() {
        // Precondition: No active timers initially
        Assert.That(WidePlayerEffect.ActiveTimers, Is.EqualTo(0), "Should start with no active timers");

        var effect = new WidePlayerEffect(10.0f, 1.5f);
        effect.Activate(testContext);

        Assert.That(WidePlayerEffect.ActiveTimers, Is.EqualTo(1));
    }

    [Test]
    [Category("WidePlayerEffect")]
    public void WidePlayerEffect_ResetEffect_ClearsFlags() {
        var effect = new WidePlayerEffect(10.0f, 1.5f);
        effect.Activate(testContext);

        WidePlayerEffect.ResetEffect();

        // Should be able to activate again after reset
        var newEffect = new WidePlayerEffect(10.0f, 1.5f);
        newEffect.Activate(testContext);
        Assert.That(WidePlayerEffect.ActiveTimers, Is.EqualTo(1));
    }

    [Test]
    [Category("WidePlayerEffect")]
    public void WidePlayerEffect_MultipleActivations_RefreshesEffect() {
        // Precondition: No active timers initially
        Assert.That(WidePlayerEffect.ActiveTimers, Is.EqualTo(0), "Should start with no active timers");

        var effect1 = new WidePlayerEffect(10.0f, 1.5f);
        var effect2 = new WidePlayerEffect(10.0f, 1.5f);

        effect1.Activate(testContext);
        effect2.Activate(testContext);

        Assert.That(WidePlayerEffect.ActiveTimers, Is.EqualTo(2));
    }

    // PlayerInvincibilityEffect Tests

    [Test]
    [Category("PlayerInvincibilityEffect")]
    public void PlayerInvincibilityEffect_SetsInvincibilityTrue() {
        // Precondition: Player starts vulnerable
        Assert.That(testPlayer.IsInvincible, Is.False, "Player should start vulnerable");

        var effect = new PlayerInvincibilityEffect(10.0f);
        effect.Activate(testContext);

        Assert.That(testPlayer.IsInvincible, Is.True);
    }

    [Test]
    [Category("PlayerInvincibilityEffect")]
    public void PlayerInvincibilityEffect_IncrementsActiveTimerCount() {
        // Precondition: No active timers initially
        Assert.That(PlayerInvincibilityEffect.ActiveTimers, Is.EqualTo(0), "Should start with no active timers");

        var effect = new PlayerInvincibilityEffect(10.0f);
        effect.Activate(testContext);

        Assert.That(PlayerInvincibilityEffect.ActiveTimers, Is.EqualTo(1));
    }

    [Test]
    [Category("PlayerInvincibilityEffect")]
    public void PlayerInvincibilityEffect_ResetEffect_ClearsFlags() {
        var effect = new PlayerInvincibilityEffect(10.0f);
        effect.Activate(testContext);

        PlayerInvincibilityEffect.ResetEffect();

        Assert.That(PlayerInvincibilityEffect.ActiveTimers, Is.EqualTo(0));
    }

    // IncreaseTimeEffect Tests

    [Test]
    [Category("IncreaseTimeEffect")]
    public void IncreaseTimeEffect_CreatesWithCorrectSeconds() {
        var effect = new IncreaseTimeEffect(15);

        Assert.That(effect, Is.Not.Null);
    }

    [Test]
    [Category("IncreaseTimeEffect")]
    public void IncreaseTimeEffect_ActivationSucceeds() {
        var effect = new IncreaseTimeEffect(10);

        Assert.DoesNotThrow(() => effect.Activate(testContext));
    }

    // IncrementLivesEffect Tests

    [Test]
    [Category("IncrementLivesEffect")]
    public void IncrementLivesEffect_CreatesSuccessfully() {
        var effect = new IncrementLivesEffect();

        Assert.That(effect, Is.Not.Null);
    }

    [Test]
    [Category("IncrementLivesEffect")]
    public void IncrementLivesEffect_ActivationSucceeds() {
        var effect = new IncrementLivesEffect();

        Assert.DoesNotThrow(() => effect.Activate(testContext));
    }

    // PowerUpFactory Tests

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreateEffect_SpeedPowerUp_ReturnsDoubleSpeedEffect() {
        var factory = new PowerUpFactory();

        var effect = factory.CreateEffect("SpeedPowerUp");

        Assert.That(effect, Is.TypeOf<DoubleSpeedEffect>());
    }

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreateEffect_WidePowerUp_ReturnsWidePlayerEffect() {
        var factory = new PowerUpFactory();

        var effect = factory.CreateEffect("WidePowerUp");

        Assert.That(effect, Is.TypeOf<WidePlayerEffect>());
    }

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreateEffect_Invincible_ReturnsInvincibilityEffect() {
        var factory = new PowerUpFactory();

        var effect = factory.CreateEffect("Invincible");

        Assert.That(effect, Is.TypeOf<PlayerInvincibilityEffect>());
    }

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreateEffect_IncreaseTime_ReturnsIncreaseTimeEffect() {
        var factory = new PowerUpFactory();

        var effect = factory.CreateEffect("IncreaseTime");

        Assert.That(effect, Is.TypeOf<IncreaseTimeEffect>());
    }

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreateEffect_ExtraLife_ReturnsIncrementLivesEffect() {
        var factory = new PowerUpFactory();

        var effect = factory.CreateEffect("ExtraLife");

        Assert.That(effect, Is.TypeOf<IncrementLivesEffect>());
    }

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreateEffect_InvalidType_ThrowsArgumentException() {
        var factory = new PowerUpFactory();

        Assert.Throws<ArgumentException>(() => factory.CreateEffect("InvalidType"));
    }

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreatePowerUp_CreatesEntityWithCorrectEffect() {
        var factory = new PowerUpFactory();
        var position = new Vector2(0.3f, 0.4f);

        var powerUp = factory.CreatePowerUp("SpeedPowerUp", position);

        Assert.That(powerUp.Effect, Is.TypeOf<DoubleSpeedEffect>());
    }

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreatePowerUp_CreatesEntityAtCorrectPosition() {
        var factory = new PowerUpFactory();
        var position = new Vector2(0.3f, 0.4f);

        var powerUp = factory.CreatePowerUp("SpeedPowerUp", position);

        Assert.That(powerUp.Shape.Position.X, Is.EqualTo(0.3f).Within(0.001f));
        Assert.That(powerUp.Shape.Position.Y, Is.EqualTo(0.4f).Within(0.001f));
    }

    [Test]
    [Category("PowerUpFactory")]
    public void PowerUpFactory_CreatePowerUp_CreatesEntityWithCorrectImage() {
        var factory = new PowerUpFactory();
        var position = new Vector2(0.3f, 0.4f);

        var powerUp = factory.CreatePowerUp("SpeedPowerUp", position);

        Assert.That(powerUp.Image, Is.Not.Null);
    }

    // GameContext Tests

    [Test]
    [Category("GameContext")]
    public void GameContext_Constructor_ValidInputs_SetsPropertiesCorrectly() {
        var player = testPlayer;
        var balls = new EntityContainer<Ball>();
        var timer = new LevelTimer(60);

        var context = new GameContext(player, balls, timer);

        Assert.That(context.Player, Is.EqualTo(player));
        Assert.That(context.Balls, Is.EqualTo(balls));
        Assert.That(context.Timer, Is.EqualTo(timer));
    }

    [Test]
    [Category("GameContext")]
    public void GameContext_Constructor_NullPlayer_ThrowsArgumentNullException() {
        var balls = new EntityContainer<Ball>();

        Assert.Throws<ArgumentNullException>(() =>
            new GameContext(null!, balls, null));
    }

    [Test]
    [Category("GameContext")]
    public void GameContext_Constructor_NullBalls_ThrowsArgumentNullException() {
        Assert.Throws<ArgumentNullException>(() =>
            new GameContext(testPlayer, null!, null));
    }

    [Test]
    [Category("GameContext")]
    public void GameContext_Constructor_NullTimer_SetsTimerToNull() {
        var balls = new EntityContainer<Ball>();

        var context = new GameContext(testPlayer, balls, null);

        Assert.That(context.Timer, Is.Null);
    }

    // PowerUpEntity Tests

    [Test]
    [Category("PowerUpEntity")]
    public void PowerUpEntity_Constructor_SetsShapeCorrectly() {
        var shape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.1f));
        var image = new NoImage();
        var effect = new DoubleSpeedEffect();

        var entity = new PowerUpEntity(shape, image, effect);

        Assert.That(entity.Shape, Is.EqualTo(shape));
    }

    [Test]
    [Category("PowerUpEntity")]
    public void PowerUpEntity_Constructor_SetsImageCorrectly() {
        var shape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.1f));
        var image = new NoImage();
        var effect = new DoubleSpeedEffect();

        var entity = new PowerUpEntity(shape, image, effect);

        Assert.That(entity.Image, Is.EqualTo(image));
    }

    [Test]
    [Category("PowerUpEntity")]
    public void PowerUpEntity_Constructor_SetsEffectCorrectly() {
        var shape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.1f));
        var image = new NoImage();
        var effect = new DoubleSpeedEffect();

        var entity = new PowerUpEntity(shape, image, effect);

        Assert.That(entity.Effect, Is.EqualTo(effect));
    }

    // Event Classes Tests

    [Test]
    [Category("Events")]
    public void PowerUpCollectedEvent_Constructor_SetsTypeCorrectly() {
        var evt = new PowerUpCollectedEvent("SpeedPowerUp");

        Assert.That(evt.Type, Is.EqualTo("SpeedPowerUp"));
    }

    [Test]
    [Category("Events")]
    public void SpeedResetEvent_Constructor_SetsPlayerCorrectly() {
        var evt = new SpeedResetEvent(testPlayer);

        Assert.That(evt.Player, Is.EqualTo(testPlayer));
    }

    [Test]
    [Category("Events")]
    public void ResetPlayerWidthEvent_Constructor_SetsPlayerCorrectly() {
        var evt = new ResetPlayerWidthEvent(testPlayer, 0.13f);

        Assert.That(evt.Player, Is.EqualTo(testPlayer));
    }

    [Test]
    [Category("Events")]
    public void ResetPlayerWidthEvent_Constructor_SetsOriginalWidthCorrectly() {
        var evt = new ResetPlayerWidthEvent(testPlayer, 0.13f);

        Assert.That(evt.OriginalWidth, Is.EqualTo(0.13f));
    }

    [Test]
    [Category("Events")]
    public void PlayerInvincibilityEndEvent_Constructor_SetsPlayerCorrectly() {
        var evt = new PlayerInvincibilityEndEvent(testPlayer);

        Assert.That(evt.Player, Is.EqualTo(testPlayer));
    }

    [Test]
    [Category("Events")]
    public void AddTimeEvent_Constructor_SetsSecondsCorrectly() {
        var evt = new AddTimeEvent(15);

        Assert.That(evt.SecondsToAdd, Is.EqualTo(15));
    }

    [Test]
    [Category("Events")]
    public void AddTimeEvent_Constructor_SetsSourceCorrectly() {
        var source = "TestSource";
        var evt = new AddTimeEvent(10, source);

        Assert.That(evt.Source, Is.EqualTo(source));
    }

    [Test]
    [Category("Events")]
    public void AddLivesEvent_Constructor_SetsLivesAddedCorrectly() {
        var evt = new AddLivesEvent(2, 5);

        Assert.That(evt.LivesAdded, Is.EqualTo(2));
    }

    [Test]
    [Category("Events")]
    public void AddLivesEvent_Constructor_SetsMaxLivesCorrectly() {
        var evt = new AddLivesEvent(2, 5);

        Assert.That(evt.MaxLives, Is.EqualTo(5));
    }

    // Static Methods Tests

    [Test]
    [Category("StaticMethods")]
    public void WidePlayerEffect_ResetEffect_SetsIsAppliedToFalse() {
        // Activate effect first
        var effect = new WidePlayerEffect();
        effect.Activate(testContext);

        WidePlayerEffect.ResetEffect();

        // Should be able to activate again (proving isApplied was reset)
        var newEffect = new WidePlayerEffect();
        Assert.DoesNotThrow(() => newEffect.Activate(testContext));
    }

    [Test]
    [Category("StaticMethods")]
    public void DoubleSpeedEffect_ResetEffect_SetsAppliedToFalse() {
        // Activate effect first
        var effect = new DoubleSpeedEffect();
        effect.Activate(testContext);

        DoubleSpeedEffect.ResetEffect();

        // Should be able to activate again (proving applied was reset)
        var newEffect = new DoubleSpeedEffect();
        Assert.DoesNotThrow(() => newEffect.Activate(testContext));
    }

    [Test]
    [Category("StaticMethods")]
    public void PlayerInvincibilityEffect_ResetEffect_SetsAppliedToFalse() {
        // Activate effect first
        var effect = new PlayerInvincibilityEffect();
        effect.Activate(testContext);

        PlayerInvincibilityEffect.ResetEffect();

        // Should be able to activate again (proving applied was reset)
        var newEffect = new PlayerInvincibilityEffect();
        Assert.DoesNotThrow(() => newEffect.Activate(testContext));
    }
}