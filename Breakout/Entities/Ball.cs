namespace Breakout.Entities;

using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using Breakout.Blocks;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Physics;


public class Ball : Entity {
    private const float BALL_SPEED = 0.015f; //0.015f default speed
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

    public Ball(DynamicShape shape, IBaseImage image) : base(shape, image) {
        isActive = false;
        this.velocity = new Vector2(0.0f, 0.0f);
        this.startPosition = shape.Position;
    }

    public void Move() {
        if (!isActive)
            return;
        if (Shape is DynamicShape dynamicshape) {

            dynamicshape.Velocity = velocity;

            dynamicshape.Position += velocity;
            HandleBoundaries(dynamicshape);
        }
    }
    public void FollowPaddle(Player player) {
        if (!isActive && player != null && Shape is DynamicShape ballshape) {
            float paddleCentre = player.Shape.Position.X + player.Shape.Extent.X / 2;
            float ballX = paddleCentre - ballshape.Extent.X / 2;

            float ballY = player.Shape.Position.Y + player.Shape.Extent.Y + 0.018f;

            ballshape.Position = new Vector2(ballX, ballY);
        }
    }

    public void HandleBoundaries(DynamicShape shape) {
        if (shape is DynamicShape dynamicShape) {
            if (dynamicShape.Position.X <= 0.0f) {
                velocity.X = Math.Abs(velocity.X);
                dynamicShape.Position = new Vector2(0.001f, dynamicShape.Position.Y);
                dynamicShape.Velocity = velocity;
            }
            else if (dynamicShape.Position.X + dynamicShape.Extent.X >= 1.0f) {
                velocity.X = -Math.Abs(velocity.X);
                dynamicShape.Position = new Vector2(1.0f - dynamicShape.Extent.X - 0.001f, dynamicShape.Position.Y);
                dynamicShape.Velocity = velocity;
            }

            if (dynamicShape.Position.Y + dynamicShape.Extent.Y >= 1.0f) {
                velocity.Y = -Math.Abs(velocity.Y);
                dynamicShape.Position = new Vector2(
                    dynamicShape.Position.X,
                    1.0f - dynamicShape.Extent.Y - 0.001f
                );
                dynamicShape.Velocity = velocity;
            }

            if (dynamicShape.Position.Y <= 0.0f) {
                
                isActive = false;
                ResetPosition(); // Ambiguity: Instead of deleting the ball as in the requirements R.1 the ball is reset -> can lead us to implement losing lives instead of just deleting the entity, also makes it easier to debug
            }
        }
    }
    public void ResetPosition() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Position = startPosition;
            isActive = false;
            velocity = new Vector2(0.0f, 0.0f);
            dynamicShape.Velocity = velocity;
        }
    }

    public void PlayerCollision(Player player) {
        if (!isActive || player == null)
            return;
        if (Shape is DynamicShape ballshape) { //*note that the collisiondetection method only requires first parameter to be dynamicshape and the second param. can be any type of shape, thus no need to cast player shape. 
            CollisionData data = CollisionDetection.Aabb(ballshape, player.Shape);

            if (data.Collision) {
                Vector2 normal = new Vector2(0.0f, 1.0f);//* basically which way is the surface pointing to ? -> where do we want the ball to go  

                float playerWidth = player.Shape.Extent.X;
                float playerCentre = player.Shape.Position.X + player.Shape.Extent.X / 2;
                float ballCentre = ballshape.Position.X + ballshape.Extent.X / 2;

                float hitPos = (ballCentre - playerCentre) / (playerWidth / 2);
                float tilt = hitPos * 0.3f;
                normal = new Vector2(tilt, 1.0f);
                normal = Vector2.Normalize(normal);

                //dotproudct reflection formula r = v - 2(v·n)
                float dotProduct = velocity.X * normal.X + velocity.Y * normal.Y;
                Vector2 reflection = velocity - 2 * dotProduct * normal;

                if (reflection.Y < 0) {
                    reflection.Y = -reflection.Y;
                }

                reflection = Vector2.Normalize(reflection) * BALL_SPEED;
                velocity = reflection;
                ballshape.Velocity = velocity;

                ballshape.Position = new Vector2(
                    ballshape.Position.X,
                    player.Shape.Position.Y + player.Shape.Extent.Y + 0.001f
                );
            }
        }
    }

    public void Launch() {
        if (!isActive) {
            isActive = true;

            Random random = new Random();
            float horizontalFactor = (float) (random.NextDouble() * 0.4 - 0.2);
            float verticalFactor = 0.8f;

            Vector2 direction = new Vector2(horizontalFactor, verticalFactor);
            direction = Vector2.Normalize(direction);

            velocity = direction * BALL_SPEED;
            if (Shape is DynamicShape dynamicShape) {
                dynamicShape.Velocity = velocity;
            }
        }
    }

    public void BlockCollision(EntityContainer<Block> blocks, PlayerRewards.PointsManager? pointsManager = null) {
        if (!isActive)
            return;

        if (Shape is DynamicShape ballShape) {
/*             bool collision = false; */
            blocks.Iterate(block => {
                if (/* collision */ /* || */ block == null || block.IsDeleted())
                    return;

                CollisionData data = CollisionDetection.Aabb(ballShape, block.Shape);
                if (data.Collision) {
                    Vector2 normal;

                    switch (data.CollisionDir) {
                        case CollisionDirection.CollisionDirUp:
                            normal = new Vector2(0.0f, 1.0f);
                            break;
                        case CollisionDirection.CollisionDirDown:
                            normal = new Vector2(0.0f, -1.0f);
                            break;
                        case CollisionDirection.CollisionDirLeft:
                            normal = new Vector2(-1.0f, 0.0f);
                            break;
                        case CollisionDirection.CollisionDirRight:
                            normal = new Vector2(1.0f, 0.0f);
                            break;
                        default:
                            normal = new Vector2(0.0f, -1.0f);
                            break;
                    }

                    float dOtProduct = velocity.X * normal.X + velocity.Y * normal.Y;
                    Vector2 reflection = velocity - 2 * dOtProduct * normal;
                    reflection = Vector2.Normalize(reflection) * BALL_SPEED;
                    velocity = reflection;
                    ballShape.Velocity = velocity;

                    Vector2 balllCentre = new Vector2(
                        ballShape.Position.X + ballShape.Extent.X / 2,
                        ballShape.Position.Y + ballShape.Extent.Y / 2);
                    Vector2 blockCentre = new Vector2(
                        block.Shape.Position.X + block.Shape.Extent.X / 2,
                        block.Shape.Position.Y + block.Shape.Extent.Y / 2);

                    if (normal.X != 0) {
                        float overlap = ballShape.Extent.X / 2 + block.Shape.Extent.X / 2 -
                                        Math.Abs(balllCentre.X - blockCentre.X);
                        ballShape.Position = new Vector2(
                            ballShape.Position.X + (overlap + 0.001f) * normal.X,
                            ballShape.Position.Y
                        );
                    } else {
                        float overlap = ballShape.Extent.Y / 2 + block.Shape.Extent.Y / 2 -
                                        Math.Abs(balllCentre.Y - blockCentre.Y);
                        ballShape.Position = new Vector2(
                            ballShape.Position.X,
                            ballShape.Position.Y + (overlap + 0.001f) * normal.Y
                        );
                    }
                    if (pointsManager != null) {
                        block.Hit(pointsManager);
                    }
/*                     collision = true; */
                }
            });
        }
    }

    public void SetVelocity(Vector2 newVelocity) {
        velocity = newVelocity;
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Velocity = velocity;
        }
    }

    //TODO: Extract collision stuff to improve ochesion, implement state pattern for ball, hide exposed details for vel and position handling,

}

