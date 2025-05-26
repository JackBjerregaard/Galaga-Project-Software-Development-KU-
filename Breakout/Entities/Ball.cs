namespace Breakout.Entities;

using System.Numerics;
using Breakout.Blocks;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Physics;

public class Ball : Entity {
    private const float BALL_SPEED = 0.015f;
    private const float PADDLE_Y_OFFSET = 0.018f;
    private const float COLLISION_POSITION_OFFSET = 0.001f;
    private const float PADDLE_TILT = 0.3f;
    private const float LAUNCH_HORIZONTAL_RANGE = 0.4f;
    private const float LAUNCH_HORIZONTAL_CENTRE = 0.2f;
    private const float LAUNCH_VERTICAL_FACTOR = 0.8f;
    private const float SCREEN_LEFT_BOUNDARY = 0.0f;
    private const float SCREEN_RIGHT_BOUNDARY = 1.0f;
    private const float SCREEN_TOP_BOUNDARY = 1.0f;
    private const float SCREEN_BOTTOM_BOUNDARY = 0.0f;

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

    public Ball(DynamicShape shape, IBaseImage image) : base(shape, image) {
        isActive = false;
        this.velocity = new Vector2(0.0f, 0.0f);
        this.startPosition = shape.Position;
    }

    public void Move() {
        if (!isActive)
            return;
        if (Shape is DynamicShape dynamicshape) {
            UpdateVelocity();
            dynamicshape.Position += velocity;
            HandleBoundaries(dynamicshape);
        }
    }
    public void FollowPaddle(Player player) {
        if (!isActive && player != null && Shape is DynamicShape ballshape) {
            float playerCentre = Utilities.ShapeUtils.GetCentreX(player.Shape);
            float ballX = playerCentre - Utilities.ShapeUtils.getHalfWidth(ballshape);
            float ballY = player.Shape.Position.Y + player.Shape.Extent.Y + PADDLE_Y_OFFSET;
            ballshape.Position = new Vector2(ballX, ballY);
        }
    }

    public void HandleBoundaries(DynamicShape shape) {
        if (shape is DynamicShape dynamicShape) {
            if (dynamicShape.Position.X <= SCREEN_LEFT_BOUNDARY) {
                velocity.X = Math.Abs(velocity.X);
                dynamicShape.Position = new Vector2(SCREEN_LEFT_BOUNDARY + COLLISION_POSITION_OFFSET, dynamicShape.Position.Y);
                UpdateVelocity();
            } else if (dynamicShape.Position.X + dynamicShape.Extent.X >= SCREEN_RIGHT_BOUNDARY) {
                velocity.X = -Math.Abs(velocity.X);
                dynamicShape.Position = new Vector2(SCREEN_RIGHT_BOUNDARY - dynamicShape.Extent.X - COLLISION_POSITION_OFFSET, dynamicShape.Position.Y);
                UpdateVelocity();
            }

            if (dynamicShape.Position.Y + dynamicShape.Extent.Y >= SCREEN_TOP_BOUNDARY) {
                velocity.Y = -Math.Abs(velocity.Y);
                dynamicShape.Position = new Vector2(
                    dynamicShape.Position.X,
                    SCREEN_TOP_BOUNDARY - dynamicShape.Extent.Y - COLLISION_POSITION_OFFSET
                );
                UpdateVelocity();
            }
            if (dynamicShape.Position.Y <= SCREEN_BOTTOM_BOUNDARY) {
                isActive = false;
                ResetPosition(); // Ambiguity: Instead of deleting the ball as in the requirements R.1 the ball is reset -> can lead us to implement losing lives instead of just deleting the entity, also makes it easier to debug
            }
        }
    }
    public void ResetPosition() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Position = startPosition;
            isActive = false;
            SetVelocity(new Vector2(0.0f, 0.0f));
        }
    }

    public void PlayerCollision(Player player) {
        if (!isActive || player == null)
            return;
        if (Shape is DynamicShape ballshape) {
            CollisionData data = CollisionDetection.Aabb(ballshape, player.Shape);
            if (data.Collision) {
                Vector2 normal = new Vector2(0.0f, 1.0f);

                float playerWidth = player.Shape.Extent.X;
                float playerCentre = Utilities.ShapeUtils.GetCentreX(player.Shape);
                float ballCentre = Utilities.ShapeUtils.GetCentreX(ballshape);

                float hitPosition = (ballCentre - playerCentre) / (playerWidth / 2);
                float tilt = hitPosition * PADDLE_TILT;
                normal = new Vector2(tilt, 1.0f);
                normal = Vector2.Normalize(normal);

                Vector2 reflection = CalculateReflection(velocity, normal);
                if (reflection.Y < 0) {
                    reflection.Y = -reflection.Y;
                }

                reflection = Vector2.Normalize(reflection) * currentSpeed;
                SetVelocity(reflection);

                ballshape.Position = new Vector2(
                    ballshape.Position.X,
                    player.Shape.Position.Y + player.Shape.Extent.Y + 0.001f
                );
            }
        }
    }


    public void BlockCollision(EntityContainer<Block> blocks, PlayerRewards.PointsManager? pointsManager = null) {
        if (!isActive)
            return;

        if (Shape is DynamicShape ballShape) {
            blocks.Iterate(block => {
                if (block == null || block.IsDeleted())
                    return;

                CollisionData data = CollisionDetection.Aabb(ballShape, block.Shape);

                if (data.Collision) {
                    Vector2 normal = GetCollisionNormal(data.CollisionDir);
                    Vector2 reflection = CalculateReflection(velocity, normal);
                    SetVelocity(reflection);

                    Vector2 ballCentre = Utilities.ShapeUtils.GetCentreVector(ballShape);
                    Vector2 blockCentre = Utilities.ShapeUtils.GetCentreVector(block.Shape);

                    if (normal.X != 0) {
                        float overlap = Utilities.ShapeUtils.GetOverlapX(ballShape, block.Shape);
                        ballShape.Position = new Vector2(
                            ballShape.Position.X + (overlap + 0.001f) * normal.X,
                            ballShape.Position.Y
                        );
                    } else {
                        float overlap = Utilities.ShapeUtils.GetOverlapY(ballShape, block.Shape);
                        ballShape.Position = new Vector2(
                            ballShape.Position.X,
                            ballShape.Position.Y + (overlap + 0.001f) * normal.Y
                        );
                    }
                    if (pointsManager != null) {
                        block.Hit();
                    }
                }
            });
        }
    }

    private Vector2 GetCollisionNormal(CollisionDirection direction) {
        return direction switch {
            CollisionDirection.CollisionDirUp => new Vector2(0.0f, 1.0f),
            CollisionDirection.CollisionDirDown => new Vector2(0.0f, -1.0f),
            CollisionDirection.CollisionDirLeft => new Vector2(-1.0f, 0.0f),
            CollisionDirection.CollisionDirRight => new Vector2(1.0f, 0.0f),
            _ => new Vector2(0.0f, -1.0f)
        };
    }
    public void Launch() {
        if (!isActive) {
            isActive = true;

            Random random = new Random();
            float horizontalFactor = (float) (random.NextDouble() * LAUNCH_HORIZONTAL_RANGE - LAUNCH_HORIZONTAL_CENTRE);
            float verticalFactor = LAUNCH_VERTICAL_FACTOR;

            Vector2 direction = new Vector2(horizontalFactor, verticalFactor);
            direction = Vector2.Normalize(direction);

            velocity = direction * BALL_SPEED;
            if (Shape is DynamicShape dynamicShape) {
                dynamicShape.Velocity = velocity;
            }
        }
    }
    private void UpdateVelocity() {
        if (Shape is DynamicShape dynamicShape) {
            dynamicShape.Velocity = velocity;
        }
    }

    public void SetVelocity(Vector2 newVelocity) { //should probably not be public 
        velocity = newVelocity;
        UpdateVelocity();
    }
    private Vector2 CalculateReflection(Vector2 incomingVelocity, Vector2 normal) {
        float dotProduct = incomingVelocity.X * normal.X + incomingVelocity.Y * normal.Y;
        Vector2 reflection = incomingVelocity - 2 * dotProduct * normal;
        return Vector2.Normalize(reflection) * currentSpeed;
    }
}
