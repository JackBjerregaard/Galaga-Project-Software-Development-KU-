namespace Breakout.Entities;

using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Physics;

public class PowerUpEntity : Entity {
    public string Type { get; }

    public PowerUpEntity(Vector2 position, Vector2 extent, IBaseImage image, string type)
        : base(new DynamicShape(position, extent), image) {
        Type = type;
        var dynShape = Shape as DynamicShape;
        if (dynShape != null) {
            dynShape.Velocity = new Vector2(0, -0.01f);
        }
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
}