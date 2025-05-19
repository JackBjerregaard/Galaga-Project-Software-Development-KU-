namespace Breakout.Entities;

using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using Breakout.Events;

public class FallingHazardEntity : FallingEntity {
    public string Type { get; }
    private bool collected = false;

    public FallingHazardEntity(Vector2 position, Vector2 extent, IBaseImage image, string type)
        : base(new DynamicShape(position, extent), image) {
        Type = type;
    }

    public override void OnCollect() {
         if (collected) return;
        collected = true;

        BreakoutBus.GetBus().RegisterEvent(new HazardCollectedEvent(Type));
    }
}