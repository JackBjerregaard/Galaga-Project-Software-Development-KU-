namespace BreakoutTests.EntityTests;

using System.Collections.Generic;
using System.Numerics;
using Breakout;
using Breakout.Entities;
using Breakout.Events;
using DIKUArcade.Graphics;
using NUnit.Framework;

public class FallingHazardEntityTests {
    private FallingHazardEntity entity;

    [SetUp]
    public void Setup() {
        BreakoutBus.ResetBus();
        var image = new NoImage();
        entity = new FallingHazardEntity(new Vector2(0.5f, 0.8f), new Vector2(0.1f, 0.1f), image, "TestHazard");
    }

    [Test]
    public void Move_UpdatesYPositionDownward() {
        float beforeY = entity.Shape.Position.Y;
        entity.Move();
        float afterY = entity.Shape.Position.Y;

        Assert.That(afterY, Is.LessThan(beforeY), "Entity should move downward");
    }

    [Test]
    public void OnCollect_RaisesHazardCollectedEvent() {
        var received = new List<HazardCollectedEvent>();
        BreakoutBus.GetBus().Subscribe<HazardCollectedEvent>((e) => received.Add(e));

        entity.OnCollect();
        BreakoutBus.GetBus().ProcessEvents();

        Assert.That(received.Count, Is.EqualTo(1));
        Assert.That(received[0].Type, Is.EqualTo("TestHazard"));
    }
}
