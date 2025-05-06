namespace Breakout.Blocks;

using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class Block : Entity {
    public int Health {
        get; protected set;
    }
    public int Value {
        get;
    }

    public Block(Shape shape, IBaseImage image, int health, int value) : base(shape, image) {
        Health = health;
        Value = value;
    }

    public virtual void Hit(PointsManager pointsManager) {
        if (Health > 0) {
            Health--;
            if (Health <= 0) {
                if (pointsManager != null) {
                    pointsManager.AddPoints(Value);
                }
                DeleteEntity();
            }
        }
    }
}