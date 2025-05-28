namespace Breakout.Entities.Ball;

using System.Numerics;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class Ball : Entity {
    private const float BALL_SPEED = 0.015f;
/*     private const float PADDLE_Y_OFFSET = 0.018f;
    private const float LAUNCH_HORIZONTAL_RANGE = 0.4f;
    private const float LAUNCH_HORIZONTAL_CENTRE = 0.2f;
    private const float LAUNCH_VERTICAL_FACTOR = 0.8f;
 */
    private float currentSpeed = BALL_SPEED;
    public float Speed {
        get {
            return currentSpeed;
        }
        set {
            currentSpeed = value;
            if (isActive && velocity != Vector2.Zero) {
                Vector2 oldVelocity = velocity;
                velocity = Vector2.Normalize(velocity) * currentSpeed;
                UpdateVelocity();
            }
        }
    }

    private bool isActive;
    private Vector2 velocity;
    private Vector2 startPosition;

    public bool IsActive {
        get {
            return isActive;
        }
    }

    public void Activate() {
        isActive = true;
    }
    public void Deactivate() {
        isActive = false;
    }

    public Ball(DynamicShape shape, IBaseImage image) : base(shape, image) {
        Deactivate();
        this.velocity = new Vector2(0.0f, 0.0f);
        this.startPosition = shape.Position;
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

    private void UpdateVelocity() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Velocity = velocity;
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
}

