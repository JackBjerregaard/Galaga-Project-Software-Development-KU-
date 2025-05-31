namespace Breakout.Entities.Ball;

using System.Numerics;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class Ball : Entity, IBall {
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
            dynamicshape.Move();
        }
    }

    public void Reset() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Position = startPosition;
            dynamicShape.ChangeVelocity(Vector2.Zero);
            Deactivate();
        }
    }
    public void AdjustPosition(Vector2 newPosition) {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Position = newPosition;
        }
    }
    public void ChangeDirection(Vector2 newDirection) {
        if (newDirection != Vector2.Zero && Shape is DynamicShape dynamicShape) {
            Vector2 newVelocity = Vector2.Normalize(newDirection) * Speed;
            dynamicShape.ChangeVelocity(newVelocity);
        }
    }

    public void ChangeSpeed(float newSpeed) {
        Speed = newSpeed;
        if (IsActive && Shape is DynamicShape dynamicShape && dynamicShape.Velocity != Vector2.Zero) {
            Vector2 newVelocity = Vector2.Normalize(dynamicShape.Velocity) * Speed;
            dynamicShape.ChangeVelocity(newVelocity);
        }
    }
}

