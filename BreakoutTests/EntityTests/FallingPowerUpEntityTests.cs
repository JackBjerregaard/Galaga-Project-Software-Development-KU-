namespace BreakoutTests.EntityTests;

using System.Numerics;
using Breakout.Entities;
using Breakout.Events;
using Breakout;
using DIKUArcade.Graphics;
using NUnit.Framework;
using System.Collections.Generic;


public class FallingPowerUpEntityTests {
    private FallingPowerUpEntity entity;

    [SetUp]
    public void Setup() {
        BreakoutBus.ResetBus();
        var image = new NoImage();
        entity = new FallingPowerUpEntity(new Vector2(0.5f, 0.8f), new Vector2(0.1f, 0.1f), image, "TestPower");
    }

    [Test]
    public void Move_UpdatesYPositionDownward() {
        float beforeY = entity.Shape.Position.Y;
        entity.Move();
        float afterY = entity.Shape.Position.Y;

        Assert.That(afterY, Is.LessThan(beforeY), "Entity should move downward");
    }

    [Test]
    public void OnCollect_RaisesPowerUpCollectedEvent() {
        var received = new List<PowerUpCollectedEvent>();
        BreakoutBus.GetBus().Subscribe<PowerUpCollectedEvent>((e) => received.Add(e));

        entity.OnCollect();
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(received.Count, Is.EqualTo(1));
        Assert.That(received[0].Type, Is.EqualTo("TestPower"));
    }
}