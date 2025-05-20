namespace Breakout.Blocks;

using Breakout.Handlers;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using Breakout.Events;


public enum BlockType {
    Normal,
    Hardened,
    Unbreakable,
    PowerUp
}

public class Block : Entity {
    public int Health {
        get; protected set;
    }
    public int Value {
        get;
    }
    public virtual BlockType Type => BlockType.Normal;

    public Block(Shape shape, IBaseImage image, int health, int value) : base(shape, image) {
        Health = health;
        Value = value;
    }

    public virtual void Hit() {
        Random rng = new Random();
        if (Health > 0) {
            Health--;
            if (Health <= 0) {
                BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(Value));

                int chance = rng.Next(100);
                if (chance < 30) {
                    string[] hazardTypes = { "LoseLife", "Slowness", "ReduceTime", };
                    string chosenHazard = hazardTypes[rng.Next(hazardTypes.Length)];

                    BreakoutBus.GetBus().RegisterEvent(new HazardSpawnEvent(Shape.Position, chosenHazard));
                }
                DeleteEntity();
            }
        }
    }
}