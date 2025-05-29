namespace Breakout.Entities.Ball;

using System.Numerics;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class Ball : Entity,IBall {
    private const float BALL_SPEED = 0.015f;
    public float Speed {
        get; private set;
    } = BALL_SPEED;
    public bool IsActive {
        get; private set;
    }
    private Vector2 velocity;
    private Vector2 startPosition;
    public Ball(DynamicShape shape, IBaseImage image) : base(shape, image) {
        startPosition = shape.Position;
        Deactivate();
        this.velocity = Vector2.Zero; 
    }
    public void Activate() {
        IsActive = true;
    }
    public void Deactivate() {
        IsActive = false;
    }
    public void Move() {
        if (!IsActive)
            return;
        if (Shape is DynamicShape dynamicshape) {
            dynamicshape.Position += velocity;
            UpdateVelocity();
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
    public void AdjustPosition(Vector2 newPosition) {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Position = newPosition;
        }
    }

    public void ChangeDirection(Vector2 newDirection) {
        if (newDirection != Vector2.Zero) {
            SetVelocity(Vector2.Normalize(newDirection) * Speed);
        }
    }
    public void ChangeSpeed(float newSpeed) {
        Speed = newSpeed;
        if (IsActive && velocity != Vector2.Zero) {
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

