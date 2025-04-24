namespace Breakout.Blocks;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class Block : Entity {
        public int Health { get; private set; }
        public int Value { get; }

        public bool IsDead = false;

        public Block(Shape shape, IBaseImage image, int health, int value) : base(shape, image) {
            Health = health;
            Value = value;
        }

        public void Hit() {
            if (Health > 0) {
                Health--;
            }
            else if (Health <= 0) {
                IsDead = true;
            }
        }
}