namespace Breakout.Entities;

using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

public class Player : Entity {

    private const float MOVEMENT_SPEED = 0.015f;
    private float speedMultiplier = 1.0f;
    private float moveLeft = 0.0f;
    private float moveRight = 0.0f;
    public float SpeedScalar {
        get => speedMultiplier;
        set {
            speedMultiplier = value;
            UpdateVelocity();
        }
    }

    private bool isInvincible = false;
    const float NORMAL_WIDTH = 0.13f;
    public Player(DynamicShape shape, IBaseImage image) : base(shape, image) {
    }

    public void Move() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Move();

            var position = dynamicShape.Position;
            position.X = Math.Clamp(position.X, 0.0f, 1.0f - dynamicShape.Extent.X);
            dynamicShape.Position = position;
        }
    }

    public void SetMoveLeft(bool val) {
        moveLeft = val ? -MOVEMENT_SPEED : 0.0f;
        UpdateVelocity();
    }

    public void SetMoveRight(bool val) {
        moveRight = val ? MOVEMENT_SPEED : 0.0f;
        UpdateVelocity();
    }

    private void UpdateVelocity() {
        if (Shape is DynamicShape dynamicShape) {
            float baseVelocity = moveLeft + moveRight;
            dynamicShape.Velocity = new Vector2(baseVelocity * speedMultiplier, dynamicShape.Velocity.Y);
        }
    }

    public void ResetSpeedMultiplier() {
        SpeedScalar = 1.0f;
    }

    public Vector2 GetPosition() {
        return Shape.Position;
    }

    public void SetInvincible(bool invincible) {
        isInvincible = invincible;
        Console.WriteLine($"[Player] Invincibility set to: {invincible}");
    }

    public bool IsInvincible() {
        return isInvincible;
    }
    public void ResetPosition() {
        if (Shape is DynamicShape dynamicShape) {
            float playerWidth = dynamicShape.Extent.X;
            float centerX = Utilities.ShapeUtils.GetCentreX(Shape);
            float bottomY = 0.1f;
            dynamicShape.Position = new Vector2(centerX, bottomY);
        }
    }
    public void ResetWidth() {
        if (Shape is DynamicShape dynamicShape) {
            float currentCenterX = Utilities.ShapeUtils.GetCentreX(dynamicShape);
            float newX = currentCenterX - NORMAL_WIDTH / 2f;
            newX = Math.Clamp(newX, 0.0f, 1.0f - NORMAL_WIDTH);
            dynamicShape.Extent = new Vector2(NORMAL_WIDTH, dynamicShape.Extent.Y);
            dynamicShape.Position = new Vector2(newX, dynamicShape.Position.Y);
        }
    }

    public void KeyHandler(KeyboardAction action, KeyboardKey key) {
        if (action == KeyboardAction.KeyPress) {
            switch (key) {
                case KeyboardKey.Left:
                    SetMoveLeft(true);
                    break;
                case KeyboardKey.Right:
                    SetMoveRight(true);
                    break;
            }
        } else if (action == KeyboardAction.KeyRelease) {
            switch (key) {
                case KeyboardKey.Left:
                    SetMoveLeft(false);
                    break;
                case KeyboardKey.Right:
                    SetMoveRight(false);
                    break;
            }
        }
    }
}