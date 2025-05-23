namespace Breakout.Entities;

using System.Numerics;
using Breakout.Events;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class FallingPowerUpEntity : FallingEntity {
    public string Type {
        get;
    }

    public FallingPowerUpEntity(Vector2 position, Vector2 extent, IBaseImage image, string type)
        : base(new DynamicShape(position, extent), image) {
        Type = type;
    }

    public override void OnCollect() {
        BreakoutBus.GetBus().RegisterEvent(new PowerUpCollectedEvent(Type));
    }
}