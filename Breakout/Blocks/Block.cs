namespace Breakout.Blocks;

using System.Security.Cryptography.X509Certificates;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class Block : Entity {
    public int Health {
        get; private set;
    }
    public int Value {
        get;
    }

    public Block(Shape shape, IBaseImage image, int health, int value) : base(shape, image) {
        Health = health;
        Value = value;
    }

    public void Hit() {
        if (Health > 0) {
            Health--;
            if (Health == 0) {
                DeleteEntity();
            }
        }
    }
}