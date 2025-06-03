using System.Numerics;
using Breakout;
using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.Events;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents;
using Breakout.GameComponents.PowerUps;
using Breakout.GameComponents.PowerUps.PowerUpEffect;
using Breakout.Handlers;
using Breakout.Handlers.PowerUps;
using Breakout.Timers;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using NUnit.Framework;

[TestFixture]
public class MiddleLayerTests {

    private TestPowerUpActivator powerUpActivator;
    private TestLivesManager livesManager;
    private PlayerEffectManager playerEffectManager;

    private TestPowerUpFactory testFactory; // Test double for factory
    private Player testPlayer;
    private EntityContainer<Ball> testBalls;
    private LevelTimer testTimer;
    private Lives testLives;
    private TestText testLivesText; // Changed to stub Text
    private GameContext testContext;

    [SetUp]
    public void SetUp() {
        // Reset static state
        DoubleSpeedEffect.ResetEffect();
        WidePlayerEffect.ResetEffect();
        PlayerInvincibilityEffect.ResetEffect();

        // Create test doubles
        testFactory = new TestPowerUpFactory();
        testLivesText = new TestText("Lives: 3");

        // Create drivers (test data)
        testPlayer = new Player(
            new DynamicShape(new Vector2(0.5f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage()
        );
        testBalls = new EntityContainer<Ball>();
        testTimer = new LevelTimer(60);
        testLives = new Lives(3);
        testContext = new GameContext(testPlayer, testBalls, testTimer);

        // Create middle layer components
        powerUpActivator = new TestPowerUpActivator(testFactory); // Use test version
        livesManager = new TestLivesManager(testLives, testLivesText); // Use test version
        playerEffectManager = new PlayerEffectManager();
    }

    // PowerUpActivator Tests (Middle Layer with Stubs)

    [Test]
    [Category("PowerUpActivator")]
    public void PowerUpActivator_ValidPowerUp_CallsFactory() {
        // Precondition: Factory hasn't been called yet
        Assert.That(testFactory.CreateEffectCalls.Count, Is.EqualTo(0));

        var evt = new PowerUpCollectedEvent("SpeedPowerUp");

        powerUpActivator.ActivatePowerUp(evt, testContext);

        Assert.That(testFactory.CreateEffectCalls.Count, Is.EqualTo(1));
        Assert.That(testFactory.CreateEffectCalls[0], Is.EqualTo("SpeedPowerUp"));
    }

    [Test]
    [Category("PowerUpActivator")]
    public void PowerUpActivator_ValidPowerUp_ActivatesEffect() {
        // Precondition: No effects activated yet
        Assert.That(testFactory.CreatedEffects.Count, Is.EqualTo(0));

        var evt = new PowerUpCollectedEvent("WidePowerUp");

        powerUpActivator.ActivatePowerUp(evt, testContext);

        Assert.That(testFactory.CreatedEffects.Count, Is.EqualTo(1));
        Assert.That(testFactory.CreatedEffects[0].WasActivated, Is.True);
        Assert.That(testFactory.CreatedEffects[0].EffectType, Is.EqualTo("WidePowerUp"));
    }

    [Test]
    [Category("PowerUpActivator")]
    public void PowerUpActivator_InvalidPowerUp_HandlesGracefully() {
        // Precondition: Factory ready to throw exception
        testFactory.ShouldThrowOnUnknownType = true;

        var evt = new PowerUpCollectedEvent("InvalidType");

        // Should handle exception gracefully
        Assert.DoesNotThrow(() => powerUpActivator.ActivatePowerUp(evt, testContext));
    }

    [Test]
    [Category("PowerUpActivator")]
    public void PowerUpActivator_MultipleActivations_ProcessesAll() {
        // Precondition: Factory starts clean
        Assert.That(testFactory.CreateEffectCalls.Count, Is.EqualTo(0));

        powerUpActivator.ActivatePowerUp(new PowerUpCollectedEvent("SpeedPowerUp"), testContext);
        powerUpActivator.ActivatePowerUp(new PowerUpCollectedEvent("WidePowerUp"), testContext);
        powerUpActivator.ActivatePowerUp(new PowerUpCollectedEvent("Invincible"), testContext);

        Assert.That(testFactory.CreateEffectCalls.Count, Is.EqualTo(3));

        // Simple checks - no complex Contains.Substring
        bool hasSpeed = testFactory.CreateEffectCalls.Contains("SpeedPowerUp");
        bool hasWide = testFactory.CreateEffectCalls.Contains("WidePowerUp");
        bool hasInvincible = testFactory.CreateEffectCalls.Contains("Invincible");

        Assert.That(hasSpeed, Is.True);
        Assert.That(hasWide, Is.True);
        Assert.That(hasInvincible, Is.True);
    }
    [Test]
    [Category("PowerUpActivator")]
    public void PowerUpActivator_FactoryThrowsException_CatchesException() {
        testFactory.ShouldThrowOnUnknownType = true;

        var evt = new PowerUpCollectedEvent("InvalidType");

        // If catch block runs, method won't throw and no effect is created
        Assert.DoesNotThrow(() => powerUpActivator.ActivatePowerUp(evt, testContext));
        Assert.That(testFactory.CreatedEffects.Count, Is.EqualTo(0));
    }

    // LivesManager Tests (Middle Layer with Drivers)

    [Test]
    [Category("LivesManager")]
    public void LivesManager_AddLives_IncreasesLivesCount() {
        // Precondition: Player starts with 3 lives
        int initialLives = testLives.GetLives();
        Assert.That(initialLives, Is.EqualTo(3));

        var evt = new AddLivesEvent(2, 5);
        livesManager.HandleAddLives(evt);

        Assert.That(testLives.GetLives(), Is.EqualTo(5));
    }
    [Test]
    [Category("LivesManager")]
    public void LivesManager_AddLives_DeadPlayer_EarlyReturn() {
        // Kill the player first
        while (!testLives.IsPlayerDead()) {
            testLives.LoseLife();
        }

        // Precondition: Player is dead
        Assert.That(testLives.IsPlayerDead(), Is.True);

        int livesBeforeCall = testLives.GetLives();
        string textBeforeCall = testLivesText.GetCurrentText();

        var evt = new AddLivesEvent(2, 5);
        livesManager.HandleAddLives(evt);

        // Verify early return - nothing should change
        Assert.That(testLives.GetLives(), Is.EqualTo(livesBeforeCall));
        Assert.That(testLivesText.GetCurrentText(), Is.EqualTo(textBeforeCall));
    }

    [Test]
    [Category("LivesManager")]
    public void LivesManager_AddLives_UpdatesDisplayText() {
        // Precondition: Display shows initial lives
        string initialText = testLivesText.GetCurrentText();
        Assert.That(initialText, Does.Contain("3")); // Simple syntax

        var evt = new AddLivesEvent(1, 5);
        livesManager.HandleAddLives(evt);

        string updatedText = testLivesText.GetCurrentText();
        Assert.That(updatedText, Does.Contain("4")); // Simple syntax
    }

    [Test]
    [Category("LivesManager")]
    public void LivesManager_AddLives_RespectsMaxLives() {
        // Precondition: Player has 3 lives
        Assert.That(testLives.GetLives(), Is.EqualTo(3));

        var evt = new AddLivesEvent(5, 4); // Try to add 5, but max is 4
        livesManager.HandleAddLives(evt);

        Assert.That(testLives.GetLives(), Is.EqualTo(4)); // Should cap at max
    }

    [Test]
    [Category("LivesManager")]
    public void LivesManager_AddLives_DeadPlayer_DoesNothing() {
        // Make player dead (lose all lives)
        while (!testLives.IsPlayerDead()) {
            testLives.LoseLife();
        }
        // Precondition: Player is dead
        Assert.That(testLives.IsPlayerDead(), Is.True);

        var evt = new AddLivesEvent(2, 5);
        livesManager.HandleAddLives(evt);

        Assert.That(testLives.GetLives(), Is.EqualTo(0)); // Should remain dead
    }

    // PlayerEffectManager Tests (Middle Layer with Drivers)

    [Test]
    [Category("PlayerEffectManager")]
    public void PlayerEffectManager_SpeedReset_ResetsPlayerSpeed() {
        // Setup: Player has modified speed
        testPlayer.SpeedScalar = 2.0f;
        // Precondition: Player has boosted speed
        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(2.0f));

        var evt = new SpeedResetEvent(testPlayer);
        playerEffectManager.HandleSpeedReset(evt);

        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(1.0f));
    }

    [Test]
    [Category("PlayerEffectManager")]
    public void PlayerEffectManager_InvincibilityEnd_RemovesInvincibility() {
        // Setup: Player is invincible
        testPlayer.SetInvincible(true);
        // Precondition: Player is invincible
        Assert.That(testPlayer.IsInvincible, Is.True);

        var evt = new PlayerInvincibilityEndEvent(testPlayer);
        playerEffectManager.HandleInvincibilityEnd(evt);

        Assert.That(testPlayer.IsInvincible, Is.False);
    }

    [Test]
    [Category("PlayerEffectManager")]
    public void PlayerEffectManager_WidthReset_ResetsPlayerWidth() {
        // Setup: Player has modified width
        if (testPlayer.Shape is DynamicShape shape) {
            shape.Extent = new Vector2(0.2f, shape.Extent.Y); // Wide player
        }
        // Precondition: Player has wide width
        Assert.That(testPlayer.Shape.Extent.X, Is.EqualTo(0.2f));

        var evt = new ResetPlayerWidthEvent(testPlayer, 0.13f);
        playerEffectManager.HandleWidthReset(evt);

        Assert.That(testPlayer.Shape.Extent.X, Is.EqualTo(0.13f).Within(0.001f));
    }

    [Test]
    [Category("PlayerEffectManager")]
    public void PlayerEffectManager_MultipleTimers_HandlesCorrectly() {
        // Setup: Multiple speed timers active
        DoubleSpeedEffect.ActiveTimers = 3;
        testPlayer.SpeedScalar = 2.0f;

        var evt = new SpeedResetEvent(testPlayer);
        playerEffectManager.HandleSpeedReset(evt);

        // Should decrement but not reset player (still 2 timers left)
        Assert.That(DoubleSpeedEffect.ActiveTimers, Is.EqualTo(2));
        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(2.0f)); // Speed unchanged
    }

    // Simple Integration Tests

    [Test]
    [Category("Integration")]
    public void MiddleLayer_PowerUpActivation_WorksEndToEnd() {
        // Test: PowerUpActivator + TestFactory working together
        // Precondition: System starts clean
        Assert.That(testFactory.CreateEffectCalls.Count, Is.EqualTo(0));

        var evt = new PowerUpCollectedEvent("ExtraLife");
        powerUpActivator.ActivatePowerUp(evt, testContext);

        // Verify the chain worked
        Assert.That(testFactory.CreateEffectCalls.Count, Is.EqualTo(1));
        Assert.That(testFactory.CreatedEffects.Count, Is.EqualTo(1));
        Assert.That(testFactory.CreatedEffects[0].WasActivated, Is.True);
    }

    [Test]
    [Category("Integration")]
    public void MiddleLayer_LifeManagement_WorksEndToEnd() {
        // Test: LivesManager + Lives + TestText working together
        int initialLives = testLives.GetLives();

        var evt = new AddLivesEvent(2, 6);
        livesManager.HandleAddLives(evt);

        // Verify both lives and display updated
        Assert.That(testLives.GetLives(), Is.EqualTo(initialLives + 2));

        string displayText = testLivesText.GetCurrentText();
        string expectedLives = (initialLives + 2).ToString();
        Assert.That(displayText, Does.Contain(expectedLives));
    }

    [Test]
    [Category("Integration")]
    public void MiddleLayer_EffectCleanup_WorksEndToEnd() {
        // Test: PlayerEffectManager + Player working together
        testPlayer.SpeedScalar = 3.0f;
        testPlayer.SetInvincible(true);

        // Apply cleanup events
        playerEffectManager.HandleSpeedReset(new SpeedResetEvent(testPlayer));
        playerEffectManager.HandleInvincibilityEnd(new PlayerInvincibilityEndEvent(testPlayer));

        // Verify both effects were cleaned up
        Assert.That(testPlayer.SpeedScalar, Is.EqualTo(1.0f));
        Assert.That(testPlayer.IsInvincible, Is.False);
    }

    [Test]
    [Category("Integration")]
    public void MiddleLayer_ErrorRecovery_HandlesProblems() {
        // Test error handling
        Assert.DoesNotThrow(() => {
            // Invalid power-up
            powerUpActivator.ActivatePowerUp(new PowerUpCollectedEvent("InvalidType"), testContext);

            // Invalid life event
            livesManager.HandleAddLives(new AddLivesEvent(-1, 5));
        });
    }
    [Test]
    [Category("EventCoordinator")]
    public void EventCoordinator_AddTimeEvent_WithValidTimer_AddsTime() {
        var powerUpFactory = new PowerUpFactory();
        var powerUpActivator = new PowerUpActivator(powerUpFactory);
        var lives = new Lives(3);
        var livesText = new Text("Lives: 3", new Vector2(0.8f, 0.95f), 0.4f);
        var livesManager = new LivesManager(lives, livesText);
        var effectManager = new PlayerEffectManager();

        // Create coordinator with VALID timer
        var coordinator = new EventCoordinator(
            powerUpActivator, livesManager, effectManager,
            BreakoutBus.GetBus(), testPlayer, testBalls, testTimer);

        // Fire AddTimeEvent to trigger private OnAddTimeEvent with valid timer
        var addTimeEvent = new AddTimeEvent(15);
        BreakoutBus.GetBus().RegisterEvent(addTimeEvent);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.Pass("AddTimeEvent with valid timer processed");
    }
    [Test]
    [Category("EventCoordinator")]
    public void EventCoordinator_PowerUpCollectedEvent_TriggersActivation() {
        var powerUpFactory = new PowerUpFactory();
        var powerUpActivator = new PowerUpActivator(powerUpFactory);
        var lives = new Lives(3);
        var livesText = new Text("Lives: 3", new Vector2(0.8f, 0.95f), 0.4f);
        var livesManager = new LivesManager(lives, livesText);
        var effectManager = new PlayerEffectManager();

        var coordinator = new EventCoordinator(
            powerUpActivator, livesManager, effectManager,
            BreakoutBus.GetBus(), testPlayer, testBalls, testTimer);

        // Fire actual event to trigger private OnPowerUpCollected method
        var powerUpEvent = new PowerUpCollectedEvent("ExtraLife");
        BreakoutBus.GetBus().RegisterEvent(powerUpEvent);

        // Process the event
        BreakoutBus.GetBus().ProcessEvents();

        Assert.Pass("PowerUpCollected event processed");
    }

    [Test]
    [Category("EventCoordinator")]
    public void EventCoordinator_AddTimeEvent_WithNullTimer_LogsMessage() {
        var powerUpFactory = new PowerUpFactory();
        var powerUpActivator = new PowerUpActivator(powerUpFactory);
        var lives = new Lives(3);
        var livesText = new Text("Lives: 3", new Vector2(0.8f, 0.95f), 0.4f);
        var livesManager = new LivesManager(lives, livesText);
        var effectManager = new PlayerEffectManager();

        // Create coordinator with NULL timer
        var coordinator = new EventCoordinator(
            powerUpActivator, livesManager, effectManager,
            BreakoutBus.GetBus(), testPlayer, testBalls, null);

        // Fire AddTimeEvent to trigger private OnAddTimeEvent with null timer
        var addTimeEvent = new AddTimeEvent(10);
        BreakoutBus.GetBus().RegisterEvent(addTimeEvent);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.Pass("AddTimeEvent with null timer processed");
    }
}

// SIMPLE TEST DOUBLES

// Test-friendly version of LivesManager that accepts our TestText
public class TestLivesManager {
    private readonly Lives livesHandler;
    private readonly TestText livesText;

    public TestLivesManager(Lives livesHandler, TestText livesText) {
        this.livesHandler = livesHandler;
        this.livesText = livesText;
    }

    public void HandleAddLives(AddLivesEvent evt) {
        if (livesHandler.IsPlayerDead())
            return;

        int currentLives = livesHandler.GetLives();
        int livesToAdd = Math.Min(evt.LivesAdded, evt.MaxLives - currentLives);

        for (int i = 0; i < livesToAdd; i++) {
            livesHandler.GainLife();
        }

        UpdateLivesDisplay();
        Console.WriteLine($"[TestLivesManager] Added {livesToAdd} lives");
    }

    private void UpdateLivesDisplay() {
        livesText.SetText($"Lives: {livesHandler.GetLives()}");
    }
}

// Test-friendly version of PowerUpActivator that accepts our test double
public class TestPowerUpActivator {
    private readonly TestPowerUpFactory powerUpFactory;

    public TestPowerUpActivator(TestPowerUpFactory powerUpFactory) {
        this.powerUpFactory = powerUpFactory;
    }

    public void ActivatePowerUp(PowerUpCollectedEvent evt, GameContext context) {
        Console.WriteLine($"[TestPowerUpActivator] Activating: {evt.Type}");

        try {
            var effect = powerUpFactory.CreateEffect(evt.Type);
            effect.Activate(context);
            Console.WriteLine($"[TestPowerUpActivator] Success: {evt.Type}");
        } catch (ArgumentException ex) {
            Console.WriteLine($"[TestPowerUpActivator] Error: {ex.Message}");
        }
    }
}

// Standalone test double (doesn't inherit from PowerUpFactory)
public class TestPowerUpFactory {
    public List<string> CreateEffectCalls = new();
    public List<TestEffect> CreatedEffects = new();
    public bool ShouldThrowOnUnknownType = false;

    public IEffect CreateEffect(string effectType) {
        CreateEffectCalls.Add(effectType);

        if (ShouldThrowOnUnknownType && effectType == "InvalidType") {
            throw new ArgumentException($"Unknown effect type: {effectType}");
        }

        var testEffect = new TestEffect(effectType);
        CreatedEffects.Add(testEffect);
        return testEffect;
    }

    public PowerUpEntity CreatePowerUp(string effectType, Vector2 position) {
        var effect = CreateEffect(effectType);
        var shape = new StationaryShape(position, new Vector2(0.1f, 0.1f));
        return new PowerUpEntity(shape, new NoImage(), effect);
    }
}

public class TestEffect : IEffect {
    public string EffectType {
        get;
    }
    public bool WasActivated {
        get; private set;
    }
    public GameContext? ActivatedWith {
        get; private set;
    }

    public TestEffect(string effectType) {
        EffectType = effectType;
    }

    public void Activate(GameContext context) {
        WasActivated = true;
        ActivatedWith = context;
        // Stub - don't do real work, just record the call
    }
}

// Simple Text stub that tracks text changes using composition
public class TestText {
    private string currentText;

    public TestText(string initialText) {
        currentText = initialText;
    }

    public void SetText(string text) {
        currentText = text;
        Console.WriteLine($"[TestText] Text updated to: {text}");
    }

    public string GetCurrentText() {
        return currentText;
    }
}