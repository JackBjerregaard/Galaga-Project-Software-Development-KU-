namespace Breakout.Entities;

using System.Numerics;
using Breakout.Events;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class FallingHazardEntity : FallingEntity {
    public string Type {
        get;
    }
    private bool collected = false;

    public FallingHazardEntity(Vector2 position, Vector2 extent, IBaseImage image, string type)
        : base(new DynamicShape(position, extent), image) {
        Type = type;
    }

    public override void OnCollect() {
        if (Collected)
            return;

        MarkCollected();

        BreakoutBus.GetBus().RegisterEvent(new HazardCollectedEvent(Type));
    }
}