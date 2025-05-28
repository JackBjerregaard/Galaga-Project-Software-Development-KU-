namespace Breakout.Entities.Ball;

using System.Numerics;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class Ball : Entity {
    private const float BALL_SPEED = 0.015f;
    private float currentSpeed = BALL_SPEED;
    public float Speed {
        get => currentSpeed;
        private set => currentSpeed = value;
    }   public bool IsActive {
        get
            => isActive;
    }
    private bool isActive;
    private Vector2 velocity;
    private Vector2 startPosition;
    public Ball(DynamicShape shape, IBaseImage image) : base(shape, image) {
        Deactivate();
        this.velocity = new Vector2(0.0f, 0.0f);
        this.startPosition = shape.Position;
    }
    public void Activate() {
        isActive = true;
    }
    public void Deactivate() {
        isActive = false;
    }
    public void Move() {
        if (!isActive)
            return;
        if (Shape is DynamicShape dynamicshape) {
            UpdateVelocity();
            dynamicshape.Position += velocity;
        }
    }

    public void Reset() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Position = startPosition;
            Deactivate();
            SetVelocity(Vector2.Zero);
        }
    }
    private void SetVelocity(Vector2 newVelocity) {
        velocity = newVelocity;
        UpdateVelocity();
    }

    public void ChangeDirection(Vector2 newDirection) {
        if (newDirection != Vector2.Zero) {
            SetVelocity(Vector2.Normalize(newDirection) * currentSpeed);
        }
    }
    public void ChangeSpeed(float newSpeed) {
        Speed = newSpeed;
        if (isActive && velocity != Vector2.Zero) {
            velocity = Vector2.Normalize(velocity) * Speed;
            UpdateVelocity();
        }
    }

    private void UpdateVelocity() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Velocity = velocity;
        }
    }

}

