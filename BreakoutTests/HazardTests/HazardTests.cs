namespace BreakoutTests.HazardTests;

using System.Numerics;
using Breakout;
using Breakout.Entities;
using Breakout.Events.HazardEvents;
using Breakout.GameComponents.Hazards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;
using Breakout.Handlers;
using Breakout.Timers;
using Breakout.Events;

/// <summary>
/// Contains unit tests for verifying the behavior and integration of hazard effects within our Breakout game.
/// 
/// This test suite covers:
/// - The application of various hazard effects (e.g., SlownessEffect, ReduceTimeEffect, LoseLifeEffect) on players.
/// - Correct event registration and timing of hazard-related events.
/// - Validation of input parameters and error handling.
/// - The creation of hazards via the HazardFactory, including correct effect assignment and positioning.
/// - Interaction between hazard entities, effects, and the event bus.
/// 
/// These tests ensure that hazards modify player state as expected, events are dispatched and processed correctly,
/// and that factory methods handle valid and invalid inputs appropriately.
/// </summary>

[TestFixture]
public class HazardEffectsTests {
    private Player player;
    private LevelTimer gameTimer;

    [SetUp]
    public void SetUp() {
        BreakoutBus.ResetBus();

        player = new Player(
            new DynamicShape(new Vector2(0.435f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage());

        gameTimer = new LevelTimer(60);
    }

    [Test]
    // This test verifies that applying SlownessEffect reduces the player's velocity X by slowFactor
    public void SlownessEffect_ReducePlayerVelocityX_BySlowFactor() {
        player.Shape.AsDynamicShape().Velocity = new Vector2(10f, 0f);
        var slowEffect = new SlownessEffect(0.5f, 1f); // 50% slow
        slowEffect.Apply(player, gameTimer);

        Assert.That(player.SpeedScalar, Is.EqualTo(0.5f).Within(0.0001f));
    }

    [Test]
    // This test verifies that SlownessEffect registers a SlownessEvent to restore the original velocity later
    public void SlownessEffect_RegisterSlownessEvent() {
        SlownessEvent? resetEvent = null;
        BreakoutBus.GetBus().Subscribe<SlownessEvent>(evt => resetEvent = evt);

        var initialVelocity = 10f;
        player.Shape.AsDynamicShape().Velocity = new Vector2(initialVelocity, 0f);

        var slowEffect = new SlownessEffect(0.5f, 1f);
        slowEffect.Apply(player, gameTimer);

        Assert.That(player.SpeedScalar, Is.EqualTo(0.5f).Within(0.001f));

        System.Threading.Thread.Sleep(1000);    // Makes the test sleep for 1 sec before continuing
                                                // Did this since it is a timed event and ProcessEvent work immediately

        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(resetEvent, Is.Not.Null);
        Assert.That(resetEvent!.OriginalVelocity, Is.EqualTo(initialVelocity));
    }

    [Test]
    // This test verifies if SlownessEvent has the correct duration of event
    public void SlownessEffect_EventWithCorrectDuration() {
        float duration = 1.5f;
        SlownessEvent? resetEvent = null;
        BreakoutBus.GetBus().Subscribe<SlownessEvent>(evt => {
            resetEvent = evt;
            evt.Player.SpeedScalar = 1.0f;
        });

        player.Shape.AsDynamicShape().Velocity = new Vector2(10f, 0f);
        var slowEffect = new SlownessEffect(0.5f, duration);
        slowEffect.Apply(player, gameTimer);

        Assert.That(player.SpeedScalar, Is.EqualTo(0.5f).Within(0.001f));

        System.Threading.Thread.Sleep((int) (duration * 1000 + 100));

        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(resetEvent, Is.Not.Null);
        Assert.That(player.SpeedScalar, Is.EqualTo(1f).Within(0.001f));
    }

    [Test]
    // This test verfies that when player isn't moving, applying the SlownessEffect won't change velocity
    public void SlownessEffect_ShouldHandleZeroVelocity() {
        player.Shape.AsDynamicShape().Velocity = new Vector2(0f, 0f);
        Assert.That(player.Shape.AsDynamicShape().Velocity.X, Is.EqualTo(0f));

        var slowEffect = new SlownessEffect(0.5f, 1f);
        slowEffect.Apply(player, gameTimer);

        System.Threading.Thread.Sleep(1000);    // Makes the test sleep for 1 sec before continuing
                                                // Did this since it is a timed event and ProcessEvent work immediately

        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(player.Shape.AsDynamicShape().Velocity.X, Is.EqualTo(0f));
    }
    [Test]
    // This test verifies that SlownessEffect.Apply() throws ArgumentNullException when player is null
    public void Apply_NullPlayer_ThrowsArgumentNullException() {
        var slownessEffect = new SlownessEffect(0.5f, 1f);

        Assert.Throws<ArgumentNullException>(() => slownessEffect.Apply(null!, gameTimer));
    }
    [Test]
    // This test verifies thatSlownessEffect.Apply() throws ArgumentNullException when timer is null
    public void Apply_NullTimer_ThrowsArgumentNullException() {
        var slownessEffect = new SlownessEffect(0.5f, 1f);

        Assert.Throws<ArgumentNullException>(() => slownessEffect.Apply(player, null!));
    }

    [Test]
    // This test verifies that applying ReduceTimeEffect triggers a ReduceTimeEvent with the correct time value
    public void ReduceTimeEffect_RegisterReduceTimeEvent() {
        int eventCount = 0;
        ReduceTimeEvent? reduceEvent = null;
        BreakoutBus.GetBus().Subscribe<ReduceTimeEvent>(evt => {
            reduceEvent = evt;
            eventCount++;
        });

        var reduceEffect = new ReduceTimeEffect(10);
        reduceEffect.Apply(player, gameTimer);
        reduceEffect.Apply(player, gameTimer);  // Should be ignored (since second call)

        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(reduceEvent, Is.Not.Null);
        Assert.That(reduceEvent!.SecondsToReduce, Is.EqualTo(10));
        Assert.That(eventCount, Is.EqualTo(1));
    }

    [Test]
    // This test verifies that ReduceTimeEffect does not allow negative reductions and
    // that zero or positive numbers work as expected
    public void ReduceTimeEffect_ShouldNotAllowNegativeReduction() {
        int[] testValues = { -5, 0, 10 };

        foreach (var val in testValues) {
            ReduceTimeEvent? reduceEvent = null;
            BreakoutBus.GetBus().Subscribe<ReduceTimeEvent>(evt => reduceEvent = evt);

            var reduceEffect = new ReduceTimeEffect(val);
            reduceEffect.Apply(player, gameTimer);
            BreakoutBus.GetBus().ProcessEvents();

            Assert.That(reduceEvent, Is.Not.Null);

            int expectedReduction = val < 0 ? 0 : val;
            Assert.That(reduceEvent!.SecondsToReduce, Is.EqualTo(expectedReduction));
        }
    }

    [Test]
    // This test verifies that LoseLifeEvent correctly stores the number of lives lost when it's created
    public void LoseLifeEvent_StoresCorrectLivesLost() {
        int livesLost = 3;
        var loseLifeEvent = new LoseLifeEvent(livesLost);

        Assert.That(loseLifeEvent.LivesLost, Is.EqualTo(livesLost));
    }
    [Test]
    // This test verifies that LoseLifeEffect with default constructor causes the player to lose 1 life
    public void LoseLifeEffect_RegisterLoseLifeEvent_LosingOneLife() {
        LoseLifeEvent? loseLifeEvent = null;
        BreakoutBus.GetBus().Subscribe<LoseLifeEvent>(evt => loseLifeEvent = evt);

        var loseLifeEffect = new LoseLifeEffect();
        loseLifeEffect.Apply(player, gameTimer);

        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(loseLifeEvent, Is.Not.Null);
        Assert.That(loseLifeEvent!.LivesLost, Is.EqualTo(1));
    }

    [Test]
    // This test verifies that LoseLifeEffect with a another value
    // causes the player to lose the specified number of lives.
    public void LoseLifeEffect_RegisterLoseLifeEvent_WithCustomLivesLost() {
        LoseLifeEvent? loseLifeEvent = null;
        BreakoutBus.GetBus().Subscribe<LoseLifeEvent>(evt => loseLifeEvent = evt);

        var loseLifeEffect = new LoseLifeEffect(3);
        loseLifeEffect.Apply(player, gameTimer);

        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(loseLifeEvent, Is.Not.Null);
        Assert.That(loseLifeEvent!.LivesLost, Is.EqualTo(3));
    }

    [Test]
    // This test verifies that LoseLifeEffect throws an exception for negative livesToLose values
    public void LoseLifeEffect_ShouldThrow_ForNegativeLives() {
        int negativeLives = -1;

        var ex = Assert.Throws<ArgumentException>(() => new LoseLifeEffect(negativeLives));
        Assert.That(ex.Message, Is.EqualTo("livesToLose cannot be negative"));
    }
    [Test]
    // This test verifies that HazardFactory creates valid entity for Slowness
    public void HazardFactory_CreatesValidSlownessHazard() {
        IHazardFactory factory = new HazardFactory();
        var hazard = factory.CreateHazard("Slowness", new Vector2(0.3f, 0.3f));

        Assert.That(hazard, Is.Not.Null);
        Assert.That(hazard.Effect, Is.TypeOf<SlownessEffect>());
        Assert.That(hazard.Shape.Position.X, Is.EqualTo(0.3f).Within(0.001));
        Assert.That(hazard.Shape.Position.Y, Is.EqualTo(0.3f).Within(0.001));
    }

    [Test]
    // This test verifies that HazardFactory creates valid entity for ReduceTime
    public void HazardFactory_CreatesValidReduceTimeHazard() {
        IHazardFactory factory = new HazardFactory();
        var hazard = factory.CreateHazard("ReduceTime", new Vector2(0.3f, 0.3f));

        Assert.That(hazard, Is.Not.Null);
        Assert.That(hazard.Effect, Is.TypeOf<ReduceTimeEffect>());
        Assert.That(hazard.Shape.Position.X, Is.EqualTo(0.3f).Within(0.001));
        Assert.That(hazard.Shape.Position.Y, Is.EqualTo(0.3f).Within(0.001));
    }

    [Test]
    // This test verifies that HazardFactory creates valid entity for LoseLife
    public void HazardFactory_CreatesValidLoseLifeHazard() {
        IHazardFactory factory = new HazardFactory();
        var hazard = factory.CreateHazard("LoseLife", new Vector2(0.3f, 0.3f));

        Assert.That(hazard, Is.Not.Null);
        Assert.That(hazard.Effect, Is.TypeOf<LoseLifeEffect>());
        Assert.That(hazard.Shape.Position.X, Is.EqualTo(0.3f).Within(0.001));
        Assert.That(hazard.Shape.Position.Y, Is.EqualTo(0.3f).Within(0.001));
    }

    [Test]
    // This test verifies that a hazard created from the factory correctly applies ReduceTimeEvent
    public void HazardEntity_TriggersReduceTimeEvent_WhenApplied() {
        IHazardFactory factory = new HazardFactory();
        var hazard = factory.CreateHazard("ReduceTime", new Vector2(0.5f, 0.5f));

        ReduceTimeEvent? eventCaptured = null;
        BreakoutBus.GetBus().Subscribe<ReduceTimeEvent>(evt => eventCaptured = evt);

        hazard.Effect.Apply(player, gameTimer);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(eventCaptured, Is.Not.Null);
        Assert.That(eventCaptured!.SecondsToReduce, Is.EqualTo(10));
    }

    [Test]
    // This test verifies that factory throws an expection on invalid input
    public void HazardFactory_ThrowsExceptionOnUnknownType() {
        IHazardFactory factory = new HazardFactory();

        var ex = Assert.Throws<ArgumentException>(() =>
            factory.CreateHazard("InvalidType", new Vector2(0, 0)));

        Assert.That(ex.Message, Is.EqualTo("Unknown hazard effect type"));
    }

    [Test]
    // This test verifies that HazardEntity has a valid image
    public void HazardFactory_CreatesHazardWithImage() {
        IHazardFactory factory = new HazardFactory();
        var hazard = factory.CreateHazard("Slowness", new Vector2(0.2f, 0.2f));

        Assert.That(hazard.Image, Is.Not.Null);
    }
    [Test]
    // This test verifies that effect.Apply does not depend on HazardEntity
    public void EffectApply_WorksIndependentlyOfHazardEntity() {
        player.Shape.AsDynamicShape().Velocity = new Vector2(6f, 0f);
        var effect = new SlownessEffect(0.5f, 1f);

        effect.Apply(player, gameTimer);

        Assert.That(player.SpeedScalar, Is.EqualTo(0.5f).Within(0.001f));
    }

    [Test]
    // This test verifies that HandleHazardCollected creates a hazard via the factory 
    // and applies its effect to the player.
    public void HandleHazardCollected_CreatesHazardAndAppliesEffect() {
        HazardHandler.Player = player;  // Use a test player instance
        HazardHandler.Timer = gameTimer;  // Use a test timer instance

        var evt = new HazardCollectedEvent("Slowness");

        HazardHandler.HandleHazardCollected(evt);

        Assert.That(player.SpeedScalar, Is.EqualTo(0.5f).Within(0.01f));  // Assuming SlownessEffect halves speed
    }
}