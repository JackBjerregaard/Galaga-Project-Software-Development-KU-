namespace BreakoutTests.GameComponentTests;

using System.Numerics;
using Breakout;
using Breakout.Entities;
using Breakout.Events;
using Breakout.GameComponents;
using Breakout.Handlers;
using Breakout.Timers;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;


public class FallingEntityManagerTests {
    private FallingEntityManager manager;
    private Player dummyPlayer;


    [SetUp]
    public void Setup() {
        BreakoutBus.ResetBus();
        manager = new FallingEntityManager();

        dummyPlayer = new Player(
            new DynamicShape(new Vector2(0.5f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage()
        );
        var dummyTimer = new LevelTimer(60);
        HazardHandler.Player = dummyPlayer;
        HazardHandler.Timer = dummyTimer;
    }
    [Test]
    public void PowerUpSpawnEvent_AddsEntity() {
        // Arrange
        var evt = new PowerUpSpawnEvent(new Vector2(0.5f, 0.8f), "SplitPowerUp");
        Assert.That(manager.CountActiveEntities(), Is.EqualTo(0));

        // Act
        BreakoutBus.GetBus().RegisterEvent(evt);
        BreakoutBus.GetBus().ProcessEvents();

        // Assert
        Assert.That(manager.CountActiveEntities(), Is.EqualTo(1));
    }
    [Test]
    public void HazardSpawnEvent_AddsEntity() {
        // Arrange
        var evt = new HazardSpawnEvent(new Vector2(0.5f, 0.8f), "LoseLife");
        Assert.That(manager.CountActiveEntities(), Is.EqualTo(0));

        // Act
        BreakoutBus.GetBus().RegisterEvent(evt);
        BreakoutBus.GetBus().ProcessEvents();

        // Assert
        Assert.That(manager.CountActiveEntities(), Is.EqualTo(1));
    }

    [Test]
    public void Update_MovesEntitiesDownward() {
        var evt = new PowerUpSpawnEvent(new Vector2(0.5f, 0.8f), "SplitPowerUp");
        BreakoutBus.GetBus().RegisterEvent(evt);
        BreakoutBus.GetBus().ProcessEvents();

        var beforeY = manager.GetFirstEntityY();
        manager.Update(dummyPlayer);
        var afterY = manager.GetFirstEntityY();

        Assert.That(afterY, Is.LessThan(beforeY));
    }

    [Test]
    public void Update_DeletesEntitiesOutOfBounds() {
        var evt = new PowerUpSpawnEvent(new Vector2(0.5f, -2.0f), "SplitPowerUp");
        BreakoutBus.GetBus().RegisterEvent(evt);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(manager.CountActiveEntities(), Is.EqualTo(1));

        manager.Update(dummyPlayer);
        Assert.That(manager.CountActiveEntities(), Is.EqualTo(0));
    }

    [Test]
    public void Update_DeletesEntitiesOnCollisionWithPlayer() {
        var entityPosition = new Vector2(0.55f, 0.14f);
        var evt = new PowerUpSpawnEvent(entityPosition, "SplitPowerUp");
        BreakoutBus.GetBus().RegisterEvent(evt);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(manager.CountActiveEntities(), Is.EqualTo(1));
        manager.Update(dummyPlayer);
        Assert.That(manager.CountActiveEntities(), Is.EqualTo(0));
    }

    [Test]
    public void Update_RegistersPowerUpCollectedEvent() {
        var collectedEvents = new List<PowerUpCollectedEvent>();

        // Subscribe to catch the event
        BreakoutBus.GetBus().Subscribe<PowerUpCollectedEvent>((evt) => {
            collectedEvents.Add(evt);
        });

        // Spawn a power-up directly above the player
        var entityPosition = new Vector2(0.55f, 0.14f);
        var evt = new PowerUpSpawnEvent(entityPosition, "LoseLife");
        BreakoutBus.GetBus().RegisterEvent(evt);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(manager.CountActiveEntities(), Is.EqualTo(1));

        manager.Update(dummyPlayer);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(collectedEvents.Count, Is.EqualTo(1));
        Assert.That(collectedEvents[0].Type, Is.EqualTo("LoseLife"));
    }

    [Test]
    public void Update_RegistersHazardCollectedEvent() {
        var collectedEvents = new List<HazardCollectedEvent>();

        // Subscribe to catch the event
        BreakoutBus.GetBus().Subscribe<HazardCollectedEvent>((evt) => {
            collectedEvents.Add(evt);
        });

        // Spawn a power-up directly above the player
        var entityPosition = new Vector2(0.55f, 0.14f);
        var evt = new HazardSpawnEvent(entityPosition, "LoseLife");
        BreakoutBus.GetBus().RegisterEvent(evt);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(manager.CountActiveEntities(), Is.EqualTo(1));

        manager.Update(dummyPlayer);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(collectedEvents.Count, Is.EqualTo(1));
        Assert.That(collectedEvents[0].Type, Is.EqualTo("LoseLife"));
    }
    [Test]
    public void Update_HandlesMultipleEntities() {
        var powerUp = new PowerUpSpawnEvent(new Vector2(0.5f, 0.14f), "SplitPowerUp");
        var hazard = new HazardSpawnEvent(new Vector2(0.5f, 0.14f), "LoseLife");

        BreakoutBus.GetBus().RegisterEvent(powerUp);
        BreakoutBus.GetBus().RegisterEvent(hazard);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(manager.CountActiveEntities(), Is.EqualTo(2));

        manager.Update(dummyPlayer);
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(manager.CountActiveEntities(), Is.EqualTo(0));
    }
    [Test]
    public void Update_DoesNotDeleteEntityWithoutCollision() {
        var evt = new PowerUpSpawnEvent(new Vector2(0.9f, 0.9f), "SplitPowerUp");
        BreakoutBus.GetBus().RegisterEvent(evt);
        BreakoutBus.GetBus().ProcessEvents();

        manager.Update(dummyPlayer);
        Assert.That(manager.CountActiveEntities(), Is.EqualTo(1));
    }
}