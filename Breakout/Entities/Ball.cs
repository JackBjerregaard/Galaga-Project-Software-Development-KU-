namespace Breakout.Entities;

using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Physics;
using Breakout.Blocks;

public class Ball : Entity {
    private const float BALL_SPEED = 0.03f;
    private bool isActive;
    private Vector2 velocity;
    private Vector2 startPosition;

    public Ball(DynamicShape shape, IBaseImage image) : base(shape, image) {
        isActive = false;
        this.velocity = new Vector2(0.0f, 0.0f);
        this.startPosition = shape.Position;
    }

    public void Move() {
        if (!isActive)
            return;
        if (Shape is DynamicShape dynamicshape) {
            dynamicshape.Position += velocity;
            HandleBoundaries(dynamicshape);
        }

    }

    public void HandleBoundaries(DynamicShape shape) {
        if (shape is DynamicShape dynamicShape) {
            if (dynamicShape.Position.X <= 0.0f || dynamicShape.Position.X - dynamicShape.Extent.X >= 1.0f) {
                velocity.X = -velocity.X;
            }

            if (dynamicShape.Position.Y + dynamicShape.Extent.Y >= 1.0f) {
                velocity.Y = -velocity.Y;
            }
            if (dynamicShape.Position.Y + dynamicShape.Extent.Y <= 0.0f) {
                isActive = false;
                ResetPosition(); //* Ambiguity: Instead of deleting the ball as in the requirements R.1 the ball is reset -> can lead us to implement losing lives instead of just deleting the entity
            }
        }
    }
    public void ResetPosition() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Position = startPosition;
            isActive = false;
            velocity = new Vector2(0.0f, 0.0f);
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

                ballshape.Position = new Vector2(
                    ballshape.Position.X,
                    player.Shape.Position.Y + player.Shape.Extent.Y + 0.001f
                );
            }
        }
    }
}





