namespace Breakout.Entities;

using System;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

public class Player : Entity {

    private const float MOVEMENT_SPEED = 0.015f;
    private float speedScalar = 1.0f;

    /* public float SpeedScalar {
        get {
            return speedScalar;
        }
        set {
            speedScalar = value;
            UpdateVelocity(); 
        }
    } */
    private float moveLeft = 0.0f;
    private float moveRight = 0.0f;
    private float speedMultiplier = 1.0f;

    private bool isInvincible = false; 

    public Player(DynamicShape shape, IBaseImage image) : base(shape, image) {
        //base entity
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

    public void SetSpeedMultiplier(float multiplier) {
        speedMultiplier = multiplier;
        UpdateVelocity();
    }
    public void UpdateVelocity() {
        if (Shape is DynamicShape dynamicShape) {
            float baseVelocity = moveLeft + moveRight;
            float effectiveMultiplier = speedMultiplier * speedScalar;
            dynamicShape.Velocity = new Vector2(baseVelocity * effectiveMultiplier, dynamicShape.Velocity.Y);
        }//TODO: uses both methods currently, needs consolidation 
    }
    public void ResetSpeedMultiplier() {
        SetSpeedMultiplier(1.0f);
/*             dynamicShape.Velocity.X = (moveLeft + moveRight) * speedScalar; */
    }
    

    public float GetSpeedMultiplier() {
        return speedMultiplier;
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

