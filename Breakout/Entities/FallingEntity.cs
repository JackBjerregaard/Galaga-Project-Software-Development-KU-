namespace Breakout.Entities;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Physics;
using System.Numerics;

public abstract class FallingEntity : Entity {

    public bool Collected { get; private set; } = false;
    public FallingEntity(DynamicShape shape, IBaseImage image)
        : base(shape, image) {
        shape.Velocity = new Vector2(0, -0.01f);
    }

    public void Move() {
        (Shape as DynamicShape)?.Move();
    }

    public bool CollidesWith(Player player) {
        if (Shape is DynamicShape dynShape) {
            return CollisionDetection.Aabb(dynShape, player.Shape).Collision;
        }
        return false;
    }

     public void MarkCollected() {
        Collected = true;
    }

    public abstract void OnCollect();
}